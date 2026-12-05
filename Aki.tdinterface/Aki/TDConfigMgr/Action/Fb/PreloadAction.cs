using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PreloadAction : ActionParams
{
	private IPreloadAction Instance;

	private Aki.TDConfigMgr.Action.IPreloadCharacterType _PreloadObjectTypeCache;

	private bool _PreloadObjectTypeInited;

	public virtual Aki.TDConfigMgr.Action.IPreloadCharacterType PreloadObjectType
	{
		get
		{
			if (_PreloadObjectTypeInited)
			{
				return _PreloadObjectTypeCache;
			}
			_PreloadObjectTypeInited = true;
			_PreloadObjectTypeCache = ActionReadHelper.ReadPreloadAction_PreloadObjectType(Instance);
			return _PreloadObjectTypeCache;
		}
	}

	public static PreloadAction Create(IPreloadAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PreloadAction
		{
			Instance = instance.Value
		};
	}
}
