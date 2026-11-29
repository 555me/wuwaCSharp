using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingCondition Instance;

	private IDynamicEntityMatch? _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual IDynamicEntityMatch? EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			_EntityMatchCache = IDynamicEntityMatch.Create(Instance.EntityMatch);
			return _EntityMatchCache;
		}
	}

	public virtual string? SelfState => Instance.SelfState;

	public static ICategoryMatchingCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingCondition
		{
			Instance = instance.Value
		};
	}
}
