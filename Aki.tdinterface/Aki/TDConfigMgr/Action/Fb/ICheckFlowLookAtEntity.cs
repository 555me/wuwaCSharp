using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICheckFlowLookAtEntity : ICheckFlowLookAtTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtEntity Instance;

	public override ECheckFlowLookAtTargetType Type => (ECheckFlowLookAtTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ICheckFlowLookAtEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckFlowLookAtEntity
		{
			Instance = instance.Value
		};
	}
}
