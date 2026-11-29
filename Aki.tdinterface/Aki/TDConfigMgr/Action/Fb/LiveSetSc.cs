using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LiveSetSc : ActionParams
{
	private ILiveSetSc Instance;

	private Aki.TDConfigMgr.Action.ILiveScOperation _OperationCache;

	private bool _OperationInited;

	public virtual Aki.TDConfigMgr.Action.ILiveScOperation Operation
	{
		get
		{
			if (_OperationInited)
			{
				return _OperationCache;
			}
			_OperationInited = true;
			_OperationCache = ActionReadHelper.ReadLiveSetSc_Operation(Instance);
			return _OperationCache;
		}
	}

	public static LiveSetSc Create(ILiveSetSc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LiveSetSc
		{
			Instance = instance.Value
		};
	}
}
