using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGamepadShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeConfig Instance;

	public virtual EGamepadShakeType Type => (EGamepadShakeType)Instance.Type;

	public static IGamepadShakeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGamepadShakeConfig
		{
			Instance = instance.Value
		};
	}
}
