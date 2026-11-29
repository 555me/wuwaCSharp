using UnrealEngine;

public struct SeekOnEventArgs(AActor? Actor, int? Handle, bool? SnapToMarker)
{
	public AActor? Actor = Actor;

	public int? Handle = Handle;

	public bool? SnapToMarker = SnapToMarker;
}
