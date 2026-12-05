namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMpcEffectParamBaseT
{
	public EMpcEffectParamType Type { get; set; }

	public IMpcEffectParamBaseT()
	{
		Type = EMpcEffectParamType.PostProcessVolumeCenterPosition;
	}
}
