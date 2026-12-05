using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecAlertSystemAction : ActionParams
{
	private IExecAlertSystemAction Instance;

	private Aki.TDConfigMgr.Action.IAlertSystemOption _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.IAlertSystemOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadExecAlertSystemAction_Option(Instance);
			return _OptionCache;
		}
	}

	public static ExecAlertSystemAction Create(IExecAlertSystemAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecAlertSystemAction
		{
			Instance = instance.Value
		};
	}
}
