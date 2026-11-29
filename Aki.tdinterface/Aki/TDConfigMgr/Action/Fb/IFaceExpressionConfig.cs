using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceExpressionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionConfig Instance;

	public virtual EFaceExpressionConfigType Type => (EFaceExpressionConfigType)Instance.Type;

	public static IFaceExpressionConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceExpressionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceExpressionConfig
		{
			Instance = instance.Value
		};
	}
}
