using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemovePreloadResourceAction : ActionParams
{
	private IRemovePreloadResourceAction Instance;

	private Aki.TDConfigMgr.Action.IRemovePreloadResourceCharacterType _RemovePreloadResourceObjectTypeCache;

	private bool _RemovePreloadResourceObjectTypeInited;

	public virtual Aki.TDConfigMgr.Action.IRemovePreloadResourceCharacterType RemovePreloadResourceObjectType
	{
		get
		{
			if (_RemovePreloadResourceObjectTypeInited)
			{
				return _RemovePreloadResourceObjectTypeCache;
			}
			_RemovePreloadResourceObjectTypeInited = true;
			_RemovePreloadResourceObjectTypeCache = ActionReadHelper.ReadRemovePreloadResourceAction_RemovePreloadResourceObjectType(Instance);
			return _RemovePreloadResourceObjectTypeCache;
		}
	}

	public static RemovePreloadResourceAction Create(IRemovePreloadResourceAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemovePreloadResourceAction
		{
			Instance = instance.Value
		};
	}
}
