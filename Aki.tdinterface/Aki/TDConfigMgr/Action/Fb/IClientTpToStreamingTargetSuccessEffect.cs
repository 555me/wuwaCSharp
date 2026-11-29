using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientTpToStreamingTargetSuccessEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientTpToStreamingTargetSuccessEffect Instance;

	public virtual string? SceneEffectDaPath => Instance.SceneEffectDaPath;

	public static IClientTpToStreamingTargetSuccessEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientTpToStreamingTargetSuccessEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientTpToStreamingTargetSuccessEffect
		{
			Instance = instance.Value
		};
	}
}
