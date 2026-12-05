using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAdjustFixedLookAtTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedLookAtTargetBase Instance;

	public virtual EFixedLookAtTargetType Type => (EFixedLookAtTargetType)Instance.Type;

	public static IAdjustFixedLookAtTargetBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedLookAtTargetBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetBase
		{
			Instance = instance.Value
		};
	}
}
