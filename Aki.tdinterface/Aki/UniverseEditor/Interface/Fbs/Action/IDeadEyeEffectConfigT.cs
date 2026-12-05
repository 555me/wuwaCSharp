namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeadEyeEffectConfigT
{
	public string FilterEffect { get; set; }

	public string TargetIdleMaterialDa { get; set; }

	public string TargetLockedMaterialDa { get; set; }

	public IDeadEyeEffectConfigT()
	{
		FilterEffect = null;
		TargetIdleMaterialDa = null;
		TargetLockedMaterialDa = null;
	}
}
