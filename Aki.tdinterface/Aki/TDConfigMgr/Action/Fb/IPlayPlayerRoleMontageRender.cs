using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayPlayerRoleMontageRender
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayPlayerRoleMontageRender Instance;

	private Aki.TDConfigMgr.Action.IRenderPlayerRoleMontageControl _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IRenderPlayerRoleMontageControl Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadIPlayPlayerRoleMontageRender_Config(Instance);
			return _ConfigCache;
		}
	}

	public static IPlayPlayerRoleMontageRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayPlayerRoleMontageRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayPlayerRoleMontageRender
		{
			Instance = instance.Value
		};
	}
}
