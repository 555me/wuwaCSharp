namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionConfigT
{
	public EFaceExpressionConfigType Type { get; set; }

	public IFaceExpressionConfigT()
	{
		Type = EFaceExpressionConfigType.Morph;
	}
}
