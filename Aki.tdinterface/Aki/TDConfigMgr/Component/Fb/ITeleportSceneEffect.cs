using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITeleportSceneEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITeleportSceneEffect Instance;

	public virtual string? WorldEffectPath => Instance.WorldEffectPath;

	public virtual string? ScreenEffectPath => Instance.ScreenEffectPath;

	public static ITeleportSceneEffect Create(Aki.UniverseEditor.Interface.Fbs.Component.ITeleportSceneEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportSceneEffect
		{
			Instance = instance.Value
		};
	}
}
