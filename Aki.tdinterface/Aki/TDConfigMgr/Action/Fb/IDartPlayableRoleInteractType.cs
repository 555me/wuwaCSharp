using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDartPlayableRoleInteractType : IDartInteractTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDartPlayableRoleInteractType Instance;

	public override EDartInteractType Type => (EDartInteractType)Instance.Type;

	public virtual int CompetitorId => Instance.CompetitorId;

	public virtual int? TargetEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TargetEntityId;
		}
	}

	public static IDartPlayableRoleInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDartPlayableRoleInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDartPlayableRoleInteractType
		{
			Instance = instance.Value
		};
	}
}
