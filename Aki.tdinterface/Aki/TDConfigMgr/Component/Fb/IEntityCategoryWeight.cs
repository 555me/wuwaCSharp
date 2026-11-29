using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityCategoryWeight
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityCategoryWeight Instance;

	private IStaticEntitiyMatch? _EntitiyMatchCache;

	private bool _EntitiyMatchInited;

	public virtual IStaticEntitiyMatch EntitiyMatch
	{
		get
		{
			if (_EntitiyMatchInited)
			{
				return _EntitiyMatchCache;
			}
			_EntitiyMatchInited = true;
			_EntitiyMatchCache = IStaticEntitiyMatch.Create(Instance.EntitiyMatch);
			return _EntitiyMatchCache;
		}
	}

	public virtual int Weight => Instance.Weight;

	public static IEntityCategoryWeight Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityCategoryWeight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityCategoryWeight
		{
			Instance = instance.Value
		};
	}
}
