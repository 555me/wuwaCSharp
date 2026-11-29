using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStaticEntitiyMatch
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStaticEntitiyMatch Instance;

	private IEntityCategory? _CategoryCache;

	private bool _CategoryInited;

	public virtual IEntityCategory? Category
	{
		get
		{
			if (_CategoryInited)
			{
				return _CategoryCache;
			}
			_CategoryInited = true;
			_CategoryCache = IEntityCategory.Create(Instance.Category);
			return _CategoryCache;
		}
	}

	public virtual EEntityCategory? CategoryType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EEntityCategory)Instance.CategoryType;
		}
	}

	public static IStaticEntitiyMatch Create(Aki.UniverseEditor.Interface.Fbs.Component.IStaticEntitiyMatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStaticEntitiyMatch
		{
			Instance = instance.Value
		};
	}
}
