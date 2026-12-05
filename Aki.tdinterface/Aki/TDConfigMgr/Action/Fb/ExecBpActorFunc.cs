using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecBpActorFunc : ActionParams
{
	private IExecBpActorFunc Instance;

	private Aki.TDConfigMgr.Action.IBpActorFuncTypeBase _ExecFuncTypeCache;

	private bool _ExecFuncTypeInited;

	public virtual Aki.TDConfigMgr.Action.IBpActorFuncTypeBase ExecFuncType
	{
		get
		{
			if (_ExecFuncTypeInited)
			{
				return _ExecFuncTypeCache;
			}
			_ExecFuncTypeInited = true;
			_ExecFuncTypeCache = ActionReadHelper.ReadExecBpActorFunc_ExecFuncType(Instance);
			return _ExecFuncTypeCache;
		}
	}

	public static ExecBpActorFunc Create(IExecBpActorFunc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecBpActorFunc
		{
			Instance = instance.Value
		};
	}
}
