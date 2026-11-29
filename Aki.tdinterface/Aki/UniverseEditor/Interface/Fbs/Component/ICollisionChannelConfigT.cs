namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICollisionChannelConfigT
{
	public IOverrideCollisionChannelT OverrideCollisionChannel { get; set; }

	public ICollisionChannelConfigT()
	{
		OverrideCollisionChannel = null;
	}
}
