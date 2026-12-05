namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionConfigDataT
{
	public int Id { get; set; }

	public IFaceExpressionConfig_UnionUnion FaceExpression { get; set; }

	public IFaceExpressionConfig_UnionUnion MaleVariant { get; set; }

	public bool CloseAutoBlink { get; set; }

	public byte NullMask { get; set; }

	public IFaceExpressionConfigDataT()
	{
		Id = 0;
		FaceExpression = null;
		MaleVariant = null;
		CloseAutoBlink = false;
		NullMask = 0;
	}
}
