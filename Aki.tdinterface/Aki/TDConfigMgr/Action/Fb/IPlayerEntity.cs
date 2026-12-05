using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerEntity : ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerEntity Instance;

	public override ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public virtual EPlayerTargetType? PlayerTargetType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EPlayerTargetType)Instance.PlayerTargetType;
		}
	}

	public static IPlayerEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerEntity
		{
			Instance = instance.Value
		};
	}
}
