namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IScaleUpSpiritPerformConfigT
{
	public bool IsInitHide { get; set; }

	public string AppearEffectDa { get; set; }

	public string ScaleUpEffectDa { get; set; }

	public int ScaleUpPerformTag { get; set; }

	public byte NullMask { get; set; }

	public IScaleUpSpiritPerformConfigT()
	{
		IsInitHide = false;
		AppearEffectDa = null;
		ScaleUpEffectDa = null;
		ScaleUpPerformTag = 0;
		NullMask = 0;
	}
}
