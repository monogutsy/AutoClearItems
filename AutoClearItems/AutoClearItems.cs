using System;
using Microsoft.Xna.Framework;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;

namespace AutoClearItems;

[ApiVersion(2, 1)]
public class AutoClearItems : TerrariaPlugin
{
    public override string Author => "MonoGutsy";
    public override string Name => "AutoClearItems";
    public override string Description => "Automatically clears old dropped items from the world at configurable intervals.";
    public override Version Version => new(1, 0, 0);

    private Config _config = null!;
    private int _tickCounter;
    private int _cleanupIntervalTicks;
    private int _remainingTicks;

    private bool _oneMinuteWarned;
    private bool _thirtySecondWarned;
    private bool _tenSecondWarned;
    private int _lastCountdownSecond;

    private const int TicksPerSecond = 60;

    public AutoClearItems(Main game) : base(game)
    {
    }

    public override void Initialize()
    {
        _config = Config.Load();

        _cleanupIntervalTicks = _config.CleanupIntervalMinutes * 60 * TicksPerSecond;
        _remainingTicks = _cleanupIntervalTicks;

        ResetWarningFlags();

        ServerApi.Hooks.GameUpdate.Register(this, OnGameUpdate);

        if (_config.LogCleanupOperations)
        {
            TShock.Log.ConsoleInfo("[AutoClearItems] Plugin initialized.");
            TShock.Log.ConsoleInfo("[AutoClearItems] Cleanup timer started.");
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ServerApi.Hooks.GameUpdate.Deregister(this, OnGameUpdate);

            if (_config.LogCleanupOperations)
            {
                TShock.Log.ConsoleInfo("[AutoClearItems] Plugin unloaded.");
            }
        }

        base.Dispose(disposing);
    }

    private void OnGameUpdate(EventArgs args)
    {
        _tickCounter++;

        if (_tickCounter < TicksPerSecond)
        {
            return;
        }

        _tickCounter = 0;
        _remainingTicks -= TicksPerSecond;

        int remainingSeconds = _remainingTicks / TicksPerSecond;

        CheckWarnings(remainingSeconds);

        if (_remainingTicks <= 0)
        {
            PerformCleanup();
            _remainingTicks = _cleanupIntervalTicks;
            ResetWarningFlags();
        }
    }

    private void CheckWarnings(int remainingSeconds)
    {
        if (!_config.BroadcastMessages)
        {
            return;
        }

        if (_config.EnableOneMinuteWarning && !_oneMinuteWarned && remainingSeconds <= 60 && remainingSeconds > 30)
        {
            _oneMinuteWarned = true;
            Broadcast("Ground items will be cleared in 1 minute.", Color.Yellow);
        }

        if (_config.EnableThirtySecondWarning && !_thirtySecondWarned && remainingSeconds <= 30 && remainingSeconds > 10)
        {
            _thirtySecondWarned = true;
            Broadcast("Ground items will be cleared in 30 seconds.", Color.Yellow);
        }

        if (_config.EnableTenSecondWarning && !_tenSecondWarned && remainingSeconds <= 10 && remainingSeconds > 5)
        {
            _tenSecondWarned = true;
            Broadcast("Ground items will be cleared in 10 seconds.", Color.Yellow);
        }

        if (_config.EnableFinalCountdown && remainingSeconds <= 5 && remainingSeconds >= 1 && remainingSeconds != _lastCountdownSecond)
        {
            _lastCountdownSecond = remainingSeconds;
            Broadcast($"Ground items will be cleared in {remainingSeconds}...", Color.OrangeRed);
        }
    }

    private void PerformCleanup()
    {
        int removedCount = 0;
        int minimumAgeTicks = _config.MinimumItemAgeSeconds * TicksPerSecond;

        for (int i = 0; i < Main.item.Length; i++)
        {
            WorldItem worldItem = Main.item[i];

            if (!worldItem.active)
            {
                continue;
            }

            if (worldItem.timeSinceItemSpawned < minimumAgeTicks)
            {
                continue;
            }

            worldItem.TurnToAir(false);
            TSPlayer.All.SendData(PacketTypes.ItemDrop, "", i);
            removedCount++;
        }

        if (_config.BroadcastMessages)
        {
            if (_config.ShowRemovedItemCount)
            {
                Broadcast($"All ground items have been cleared. Removed {removedCount} items.", Color.LimeGreen);
            }
            else
            {
                Broadcast("All ground items have been cleared.", Color.LimeGreen);
            }
        }

        if (_config.LogCleanupOperations)
        {
            TShock.Log.ConsoleInfo($"[AutoClearItems] Removed {removedCount} items.");
        }
    }

    private void ResetWarningFlags()
    {
        _oneMinuteWarned = false;
        _thirtySecondWarned = false;
        _tenSecondWarned = false;
        _lastCountdownSecond = 0;
    }

    private static void Broadcast(string message, Color color)
    {
        TSPlayer.All.SendMessage(message, color);
    }
}
