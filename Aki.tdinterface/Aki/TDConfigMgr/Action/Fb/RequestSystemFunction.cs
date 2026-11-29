using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RequestSystemFunction : ActionParams
{
	private IRequestSystemFunction Instance;

	private IBuyGoods? _SystemFunctionCache;

	private bool _SystemFunctionInited;

	public virtual IBuyGoods SystemFunction
	{
		get
		{
			if (_SystemFunctionInited)
			{
				return _SystemFunctionCache;
			}
			_SystemFunctionInited = true;
			_SystemFunctionCache = IBuyGoods.Create(Instance.SystemFunction);
			return _SystemFunctionCache;
		}
	}

	public static RequestSystemFunction Create(IRequestSystemFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RequestSystemFunction
		{
			Instance = instance.Value
		};
	}
}
