namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicLevelPlayRandomPointComponentT
{
	public bool Disabled { get; set; }

	public IDynamicLevelPlayDarkTideT DynamicLevelPlay { get; set; }

	public byte NullMask { get; set; }

	public IDynamicLevelPlayRandomPointComponentT()
	{
		Disabled = false;
		DynamicLevelPlay = null;
		NullMask = 0;
	}
}
