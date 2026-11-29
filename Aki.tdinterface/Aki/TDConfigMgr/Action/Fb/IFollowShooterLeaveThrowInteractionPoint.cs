using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFollowShooterLeaveThrowInteractionPoint : IFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterLeaveThrowInteractionPoint Instance;

	public override EFollowShooterLeisureInteractType Type => (EFollowShooterLeisureInteractType)Instance.Type;

	public static IFollowShooterLeaveThrowInteractionPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IFollowShooterLeaveThrowInteractionPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterLeaveThrowInteractionPoint
		{
			Instance = instance.Value
		};
	}
}
