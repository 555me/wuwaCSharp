using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetHeadIconVisible : ActionParams
{
	private ISetHeadIconVisible Instance;

	private Aki.TDConfigMgr.Action.IHeadStyle _HeadStyleConfigCache;

	private bool _HeadStyleConfigInited;

	public virtual Aki.TDConfigMgr.Action.IHeadStyle HeadStyleConfig
	{
		get
		{
			if (_HeadStyleConfigInited)
			{
				return _HeadStyleConfigCache;
			}
			_HeadStyleConfigInited = true;
			_HeadStyleConfigCache = ActionReadHelper.ReadSetHeadIconVisible_HeadStyleConfig(Instance);
			return _HeadStyleConfigCache;
		}
	}

	public virtual bool Visible => Instance.Visible;

	public static SetHeadIconVisible Create(ISetHeadIconVisible? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetHeadIconVisible
		{
			Instance = instance.Value
		};
	}
}
