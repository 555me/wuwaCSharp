using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterPoint : IPointChooseType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPoint Instance;

	private ISearchSpawnMonsterPoint? _RangeConstraintCache;

	private bool _RangeConstraintInited;

	public override EPointChooseType Type => (EPointChooseType)Instance.Type;

	public virtual ISearchSpawnMonsterPoint RangeConstraint
	{
		get
		{
			if (_RangeConstraintInited)
			{
				return _RangeConstraintCache;
			}
			_RangeConstraintInited = true;
			_RangeConstraintCache = ISearchSpawnMonsterPoint.Create(Instance.RangeConstraint);
			return _RangeConstraintCache;
		}
	}

	public static ISpawnMonsterPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterPoint
		{
			Instance = instance.Value
		};
	}
}
