using System;

namespace func_rocket;

public class ControlTask
{
    public static Turn ControlRocket(Rocket rocket, Vector target)
    {
        var gravityCompensation = new Vector(0, -0.5);

        var toTarget = target - rocket.Location;

        var normalizedTargetDirection = NormalizeAngle(Math.Atan2(toTarget.Y, toTarget.X));
        var normalizedRocketDirection = NormalizeAngle(rocket.Direction);
        var normalizedVelocityDirection = NormalizeAngle(Math.Atan2(rocket.Velocity.Y, rocket.Velocity.X));

        var rocketToTargetAngle = NormalizeAngle(normalizedTargetDirection - normalizedRocketDirection);
        var velocityToTargetAngle = NormalizeAngle(normalizedTargetDirection - normalizedVelocityDirection);
        var distanceToTarget = toTarget.Length;

        Vector desiredDirectionVector;

        if ((Math.Abs(rocketToTargetAngle) < 0.3) && (Math.Abs(velocityToTargetAngle) < 0.3))
        {
            var averageDirection = NormalizeAngle(
                (normalizedRocketDirection + normalizedVelocityDirection) / 2
            );

            desiredDirectionVector = new Vector(Math.Cos(averageDirection), Math.Sin(averageDirection));
            desiredDirectionVector = desiredDirectionVector * toTarget.Length + gravityCompensation;
        }
        else if (Math.Abs(rocketToTargetAngle) > Math.Abs(velocityToTargetAngle))
        {
            desiredDirectionVector = toTarget + gravityCompensation;
        }
        else
        {
            var predictedPosition = rocket.Location + rocket.Velocity;
            desiredDirectionVector = target - predictedPosition + gravityCompensation;
        }

        if (distanceToTarget < 2.0)
        {
            var brakingVector = new Vector(-rocket.Velocity.X * 0.3, -rocket.Velocity.Y * 0.3);
            desiredDirectionVector = toTarget + gravityCompensation + brakingVector;
        }

        var angleDifference = NormalizeAngle(Math.Atan2(desiredDirectionVector.Y, desiredDirectionVector.X) - rocket.Direction);
        var adaptiveThreshold = Math.Min(0.2, 0.05 + distanceToTarget * 0.02);

        if (angleDifference > adaptiveThreshold)
            return Turn.Left;
        else if (angleDifference < -adaptiveThreshold)
            return Turn.Right;
        else
            return Turn.None;
    }

    private static double NormalizeAngle(double angle)
    {
        while (angle > Math.PI) angle -= 2 * Math.PI;
        while (angle <= -Math.PI) angle += 2 * Math.PI;
        return angle;
    }
}
