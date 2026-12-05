using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BvbPlayerOperationConstraint : ActionParams
{
	private IBvbPlayerOperationConstraint Instance;

	private Aki.TDConfigMgr.Action.IBvbPlayerOperationType _EnableOperationCache;

	private bool _EnableOperationInited;

	public virtual Aki.TDConfigMgr.Action.IBvbPlayerOperationType EnableOperation
	{
		get
		{
			if (_EnableOperationInited)
			{
				return _EnableOperationCache;
			}
			_EnableOperationInited = true;
			_EnableOperationCache = ActionReadHelper.ReadBvbPlayerOperationConstraint_EnableOperation(Instance);
			return _EnableOperationCache;
		}
	}

	public virtual bool? IsTheLast
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsTheLast;
		}
	}

	public virtual string TidPromptTxt => Instance.TidPromptTxt;

	public virtual string? EdTidPromptTxt => null;

	public static BvbPlayerOperationConstraint Create(IBvbPlayerOperationConstraint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BvbPlayerOperationConstraint
		{
			Instance = instance.Value
		};
	}
}
