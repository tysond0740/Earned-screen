using BattleRoyale.Foundation;
using NUnit.Framework;
using UnityEngine;

public class FoundationTests
{
    [Test]
    public void Movement_ReachesSprintBlendWithinQuarterSecond()
    {
        float dt = 1f / 60f;
        float current = 0f;
        float target = 8.5f;
        for (int i = 0; i < 15; i++) // 0.25s
        {
            float blend = MovementMath.ComputeBlendFactor(dt, 0.25f);
            current = Mathf.Lerp(current, target, blend);
        }

        Assert.GreaterOrEqual(current, 5.3f);
    }

    [Test]
    public void Jump_InitialVelocity_MatchesConfiguredHeight()
    {
        float velocity = MovementMath.ComputeJumpVelocity(1.6f);
        float expected = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * 1.6f);
        Assert.That(velocity, Is.EqualTo(expected).Within(0.001f));
    }

    [Test]
    public void Health_ShieldAbsorbsBeforeHealth()
    {
        var go = new GameObject("health-test");
        var hs = go.AddComponent<HealthSystem>();
        hs.SendMessage("Awake");

        hs.ApplyDamage(30f);
        Assert.That(hs.CurrentShield, Is.EqualTo(20f));
        Assert.That(hs.CurrentHealth, Is.EqualTo(100f));

        hs.ApplyDamage(40f);
        Assert.That(hs.CurrentShield, Is.EqualTo(0f));
        Assert.That(hs.CurrentHealth, Is.EqualTo(80f));

        Object.DestroyImmediate(go);
    }
}
