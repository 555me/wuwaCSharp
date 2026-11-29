namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionAnimSequenceConfigT
{
	public EFaceExpressionConfigType Type { get; set; }

	public string Path { get; set; }

	public IFaceExpressionAnimSequenceConfigT()
	{
		Type = EFaceExpressionConfigType.Morph;
		Path = null;
	}
}
