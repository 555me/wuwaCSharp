using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LiveSetDanmaku : ActionParams
{
	private ILiveSetDanmaku Instance;

	private Aki.TDConfigMgr.Action.ILiveDanmakuOperation _OperationCache;

	private bool _OperationInited;

	public virtual Aki.TDConfigMgr.Action.ILiveDanmakuOperation Operation
	{
		get
		{
			if (_OperationInited)
			{
				return _OperationCache;
			}
			_OperationInited = true;
			_OperationCache = ActionReadHelper.ReadLiveSetDanmaku_Operation(Instance);
			return _OperationCache;
		}
	}

	public static LiveSetDanmaku Create(ILiveSetDanmaku? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LiveSetDanmaku
		{
			Instance = instance.Value
		};
	}
}
