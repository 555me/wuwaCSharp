using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetResetPosition : ISetTeleControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetResetPosition Instance;

	public override ESetTeleControlType Type => (ESetTeleControlType)Instance.Type;

	public override int EntityId => Instance.EntityId;

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public static ISetResetPosition Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetResetPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetResetPosition
		{
			Instance = instance.Value
		};
	}
}
