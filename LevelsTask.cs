using Avalonia.Metadata;
using System;
using System.Collections.Generic;

namespace func_rocket;

public class LevelsTask
{
    static readonly Physics standardPhysics = new();
    static readonly Vector rocketStart = new Vector(200, 500);
    static readonly double defaultRocketDirection = -0.5 * Math.PI;

    public static IEnumerable<Level> CreateLevels()
    {
        yield return CreateLevelZero();
        yield return CreateLevelHeavy();
        yield return CreateLevelUp();
        yield return CreateLevelWhiteHole();
        yield return CreateLevelBlackHole();
        yield return CreateLevelBlackAndWhite();
    }

    private static Vector GravityApplyConstantDown(Vector spaceSize, Vector location)
    {
        return new Vector(0, 0.9);
    }

    private static Vector GravityApplyUp(Vector spaceSize, Vector location)
    {
        return new Vector(0, -300.0 / (spaceSize.Y - location.Y + 300.0));
    }

    private static Vector GravityAll(Vector delta, double scale)
    {
        var distance = delta.Length;
        if (distance == 0) return Vector.Zero;
        var force = scale * distance / (distance * distance + 1);
        return delta.Normalize() * force;
    }

    private static Vector GravityApplyFrom(Vector target, double scale, Vector location)
    {
        var delta = location - target;
        return GravityAll(delta, scale);
    }

    private static Vector GravityApplyTo(Vector target, double scale, Vector location)
    {
        var delta = target - location;
        return GravityAll(delta, scale);
    }

    private static Level CreateLevel(string name, Vector target, Gravity gravity)
    {
        return new Level(
            name,
            new Rocket(rocketStart, Vector.Zero, defaultRocketDirection),
            target,
            gravity,
            standardPhysics
        );
    }

    private static Level CreateLevelZero()
    {
        return CreateLevel("Zero", new Vector(600, 200), (size, v) => Vector.Zero);
    }

    private static Level CreateLevelHeavy()
    {
        return CreateLevel("Heavy", new Vector(600, 200), GravityApplyConstantDown);
    }

    private static Level CreateLevelUp()
    {
        var upTarget = new Vector(700, 500);
        return CreateLevel("Up", upTarget, GravityApplyUp);
    }

    private static Level CreateLevelWhiteHole()
    {
        var whiteHoleTarget = new Vector(600, 200);
        return CreateLevel("WhiteHole", whiteHoleTarget, (size, v) => GravityApplyFrom(whiteHoleTarget, 140, v));
    }

    private static Level CreateLevelBlackHole()
    {
        var blackHoleTarget = new Vector(600, 200);
        var anomaly = (rocketStart + blackHoleTarget) / 2;
        return CreateLevel("BlackHole", blackHoleTarget, (size, v) => GravityApplyTo(anomaly, 300, v));
    }

    private static Level CreateLevelBlackAndWhite()
    {
        var blackHoleTarget = new Vector(600, 200);
        var anomaly = (rocketStart + blackHoleTarget) / 2;
        var whiteHoleTarget = new Vector(600, 200);
        return CreateLevel(
            "BlackAndWhite",
            blackHoleTarget,
            (size, v) =>
            {
                var white = GravityApplyFrom(whiteHoleTarget, 140, v);
                var black = GravityApplyTo(anomaly, 300, v);
                return 0.5 * (white + black);
            }
        );
    }
}