using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithCustomLoading : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCustomLoading Instance;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual int ConfigId => Instance.ConfigId;

	public static ITeleportTransitionWithCustomLoading Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCustomLoading? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomLoading
		{
			Instance = instance.Value
		};
	}
}
