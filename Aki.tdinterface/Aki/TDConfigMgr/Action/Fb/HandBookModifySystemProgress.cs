using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HandBookModifySystemProgress : ActionParams
{
	private IHandBookModifySystemProgress Instance;

	private Aki.TDConfigMgr.Action.IHandBookProgressOption _OperationCache;

	private bool _OperationInited;

	public virtual Aki.TDConfigMgr.Action.IHandBookProgressOption Operation
	{
		get
		{
			if (_OperationInited)
			{
				return _OperationCache;
			}
			_OperationInited = true;
			_OperationCache = ActionReadHelper.ReadHandBookModifySystemProgress_Operation(Instance);
			return _OperationCache;
		}
	}

	public static HandBookModifySystemProgress Create(IHandBookModifySystemProgress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HandBookModifySystemProgress
		{
			Instance = instance.Value
		};
	}
}
