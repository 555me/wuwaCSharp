using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionTextureMultiSlotConfig : IFaceExpressionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionTextureMultiSlotConfig Instance;

	public override EFaceExpressionConfigType Type => (EFaceExpressionConfigType)Instance.Type;

	public virtual int SlotIndex => Instance.SlotIndex;

	public virtual int FaceIndex => Instance.FaceIndex;

	public static IFaceExpressionTextureMultiSlotConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionTextureMultiSlotConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionTextureMultiSlotConfig
		{
			Instance = instance.Value
		};
	}
}
