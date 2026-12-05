using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenLevelQte : IOpenQteConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenLevelQte Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _LevelQteEntityCache;

	private bool _LevelQteEntityInited;

	public override EOpenQteType Type => (EOpenQteType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType LevelQteEntity
	{
		get
		{
			if (_LevelQteEntityInited)
			{
				return _LevelQteEntityCache;
			}
			_LevelQteEntityInited = true;
			_LevelQteEntityCache = ActionReadHelper.ReadIOpenLevelQte_LevelQteEntity(Instance);
			return _LevelQteEntityCache;
		}
	}

	public static IOpenLevelQte Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenLevelQte? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenLevelQte
		{
			Instance = instance.Value
		};
	}
}
