namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum EVehicleFeatureFlag : byte
{
	None = 0,
	Movement = 1,
	Battle = 2,
	Audio = 4,
	MovablePlatform = 8,
	Sharing = 0x10,
	Performance = 0x20,
	RoleRideAnim = 0x40
}
