using System;

// Can sayisi ve hasar bekleme suresi. Unity'den bagimsiz oldugu icin kolay test edilir.
public sealed class PlayerLives
{
    public int MaxLives { get; private set; }
    public int CurrentLives { get; private set; }
    public double ProtectionDuration { get; private set; }
    public bool IsDead { get { return CurrentLives == 0; } }

    private double nextDamageTime;

    public PlayerLives(int maxLives, double protectionDuration)
    {
        MaxLives = Math.Max(1, maxLives);
        ProtectionDuration = Math.Max(0.1d, protectionDuration);
        Reset();
    }

    public void Reset()
    {
        CurrentLives = MaxLives;
        nextDamageTime = double.NegativeInfinity;
    }

    public bool IsProtected(double gameTime)
    {
        return !IsDead && gameTime < nextDamageTime;
    }

    // false: Oluyken veya koruma suresinde gelen temas yeni can goturmez.
    public bool TryTakeDamage(double gameTime)
    {
        if (IsDead || IsProtected(gameTime))
            return false;

        CurrentLives--;
        nextDamageTime = gameTime + ProtectionDuration;
        return true;
    }
}
