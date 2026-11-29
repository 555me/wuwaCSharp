namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantIdleAnimDataT
{
	public EGiantAnimationType Type { get; set; }

	public EGiantIdleType IdleType { get; set; }

	public IGiantIdleAnimDataT()
	{
		Type = EGiantAnimationType.Idle;
		IdleType = EGiantIdleType.Common;
	}
}
