namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionMorphConfigT
{
	public EFaceExpressionConfigType Type { get; set; }

	public string MorphData { get; set; }

	public IFaceExpressionMorphConfigT()
	{
		Type = EFaceExpressionConfigType.Morph;
		MorphData = null;
	}
}
