using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionTextureConfig : IFaceExpressionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionTextureConfig Instance;

	public override EFaceExpressionConfigType Type => (EFaceExpressionConfigType)Instance.Type;

	public virtual int FaceIndex => Instance.FaceIndex;

	public static IFaceExpressionTextureConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionTextureConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionTextureConfig
		{
			Instance = instance.Value
		};
	}
}
