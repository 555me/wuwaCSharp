using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LiveSetParam : ActionParams
{
	private ILiveSetParam Instance;

	private Aki.TDConfigMgr.Action.ILiveParamConfig _ParamCache;

	private bool _ParamInited;

	public virtual Aki.TDConfigMgr.Action.ILiveParamConfig Param
	{
		get
		{
			if (_ParamInited)
			{
				return _ParamCache;
			}
			_ParamInited = true;
			_ParamCache = ActionReadHelper.ReadLiveSetParam_Param(Instance);
			return _ParamCache;
		}
	}

	public static LiveSetParam Create(ILiveSetParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LiveSetParam
		{
			Instance = instance.Value
		};
	}
}
