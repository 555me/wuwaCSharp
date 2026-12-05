using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMonsterMoveSplineConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMonsterMoveSplineConfig Instance;

	public virtual int TargetEntityId => Instance.TargetEntityId;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual bool? IsStrict
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsStrict;
		}
	}

	public static IMonsterMoveSplineConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMonsterMoveSplineConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterMoveSplineConfig
		{
			Instance = instance.Value
		};
	}
}
