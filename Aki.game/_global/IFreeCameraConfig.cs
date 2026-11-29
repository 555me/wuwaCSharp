using UnrealEngine;

public interface IFreeCameraConfig
{
	FVectorDouble Pos { get; }

	FRotator Rot { get; }

	float Fov { get; }

	float Radius { get; }

	float Interval { get; }

	float InterpDuration { get; }
}
