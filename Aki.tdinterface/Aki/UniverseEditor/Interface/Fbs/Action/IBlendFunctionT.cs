namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlendFunctionT
{
	public EViewTargetBlendFunction Type { get; set; }

	public float BlendExp { get; set; }

	public string CurveAsset { get; set; }

	public IBlendFunctionT()
	{
		Type = EViewTargetBlendFunction.Linear;
		BlendExp = 0f;
		CurveAsset = null;
	}
}
