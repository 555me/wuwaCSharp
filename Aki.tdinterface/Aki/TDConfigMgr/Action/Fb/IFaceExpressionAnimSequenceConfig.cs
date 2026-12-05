using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionAnimSequenceConfig : IFaceExpressionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionAnimSequenceConfig Instance;

	public override EFaceExpressionConfigType Type => (EFaceExpressionConfigType)Instance.Type;

	public virtual string Path => Instance.Path;

	public static IFaceExpressionAnimSequenceConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionAnimSequenceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionAnimSequenceConfig
		{
			Instance = instance.Value
		};
	}
}
