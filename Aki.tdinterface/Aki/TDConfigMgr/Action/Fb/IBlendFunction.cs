using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBlendFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBlendFunction Instance;

	public virtual EViewTargetBlendFunction Type => (EViewTargetBlendFunction)Instance.Type;

	public virtual float BlendExp => Instance.BlendExp;

	public virtual string? CurveAsset => Instance.CurveAsset;

	public static IBlendFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.IBlendFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlendFunction
		{
			Instance = instance.Value
		};
	}
}
