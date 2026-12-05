using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraShakeConfig Instance;

	public virtual ECameraShakeType Type => (ECameraShakeType)Instance.Type;

	public static ICameraShakeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraShakeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraShakeConfig
		{
			Instance = instance.Value
		};
	}
}
