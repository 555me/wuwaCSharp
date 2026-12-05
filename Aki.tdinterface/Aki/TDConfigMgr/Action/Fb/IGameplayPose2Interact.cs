using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGameplayPose2Interact : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose2Interact Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGameplayPose2Interact Create(Aki.UniverseEditor.Interface.Fbs.Action.IGameplayPose2Interact? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGameplayPose2Interact
		{
			Instance = instance.Value
		};
	}
}
