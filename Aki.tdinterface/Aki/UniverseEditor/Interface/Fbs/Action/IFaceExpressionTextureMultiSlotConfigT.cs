namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionTextureMultiSlotConfigT
{
	public EFaceExpressionConfigType Type { get; set; }

	public int SlotIndex { get; set; }

	public int FaceIndex { get; set; }

	public IFaceExpressionTextureMultiSlotConfigT()
	{
		Type = EFaceExpressionConfigType.Morph;
		SlotIndex = 0;
		FaceIndex = 0;
	}
}
