using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGameplayPose3Interact : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose3Interact Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGameplayPose3Interact Create(Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose3Interact? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGameplayPose3Interact
		{
			Instance = instance.Value
		};
	}
}
