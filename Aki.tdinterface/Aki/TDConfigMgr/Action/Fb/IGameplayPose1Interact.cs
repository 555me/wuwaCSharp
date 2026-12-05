using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGameplayPose1Interact : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose1Interact Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGameplayPose1Interact Create(Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose1Interact? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGameplayPose1Interact
		{
			Instance = instance.Value
		};
	}
}
