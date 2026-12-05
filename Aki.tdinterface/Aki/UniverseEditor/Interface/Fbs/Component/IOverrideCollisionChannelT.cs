namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOverrideCollisionChannelT
{
	public ECollisionChannelPreset CollisionChannelPreset { get; set; }

	public float BlurResponseRadius { get; set; }

	public byte NullMask { get; set; }

	public IOverrideCollisionChannelT()
	{
		CollisionChannelPreset = ECollisionChannelPreset.CanBePassedThrough;
		BlurResponseRadius = 0f;
		NullMask = 0;
	}
}
