using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerBlendAnimTarget : IBlendAnimTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerBlendAnimTarget Instance;

	public override EBlendAnimTarget Type => (EBlendAnimTarget)Instance.Type;

	public static IPlayerBlendAnimTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerBlendAnimTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerBlendAnimTarget
		{
			Instance = instance.Value
		};
	}
}
