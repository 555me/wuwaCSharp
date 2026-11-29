using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OpenSystemBoardWithReturn : ActionParams
{
	private IOpenSystemBoardWithReturn Instance;

	private Aki.TDConfigMgr.Action.IOpenSystemBoardWithReturnType _SystemTypeCache;

	private bool _SystemTypeInited;

	public virtual Aki.TDConfigMgr.Action.IOpenSystemBoardWithReturnType SystemType
	{
		get
		{
			if (_SystemTypeInited)
			{
				return _SystemTypeCache;
			}
			_SystemTypeInited = true;
			_SystemTypeCache = ActionReadHelper.ReadOpenSystemBoardWithReturn_SystemType(Instance);
			return _SystemTypeCache;
		}
	}

	public static OpenSystemBoardWithReturn Create(IOpenSystemBoardWithReturn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OpenSystemBoardWithReturn
		{
			Instance = instance.Value
		};
	}
}
