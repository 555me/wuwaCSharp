namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionTextureConfigT
{
	public EFaceExpressionConfigType Type { get; set; }

	public int FaceIndex { get; set; }

	public IFaceExpressionTextureConfigT()
	{
		Type = EFaceExpressionConfigType.Morph;
		FaceIndex = 0;
	}
}
