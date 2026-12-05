using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenGravity : ISetTeleControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenGravity Instance;

	public override ESetTeleControlType Type => (ESetTeleControlType)Instance.Type;

	public override int EntityId => Instance.EntityId;

	public virtual int? PositionEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PositionEntityId;
		}
	}

	public static IOpenGravity Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenGravity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenGravity
		{
			Instance = instance.Value
		};
	}
}
