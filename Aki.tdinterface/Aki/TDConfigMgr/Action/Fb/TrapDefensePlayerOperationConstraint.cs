using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TrapDefensePlayerOperationConstraint : ActionParams
{
	private ITrapDefensePlayerOperationConstraint Instance;

	private Aki.TDConfigMgr.Action.ITrapDefensePlayerOperationType _DisableOperationCache;

	private bool _DisableOperationInited;

	public virtual Aki.TDConfigMgr.Action.ITrapDefensePlayerOperationType DisableOperation
	{
		get
		{
			if (_DisableOperationInited)
			{
				return _DisableOperationCache;
			}
			_DisableOperationInited = true;
			_DisableOperationCache = ActionReadHelper.ReadTrapDefensePlayerOperationConstraint_DisableOperation(Instance);
			return _DisableOperationCache;
		}
	}

	public virtual bool IsConstrained => Instance.IsConstrained;

	public virtual string TidPromptTxt => Instance.TidPromptTxt;

	public virtual string? EdTidPromptTxt => null;

	public static TrapDefensePlayerOperationConstraint Create(ITrapDefensePlayerOperationConstraint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TrapDefensePlayerOperationConstraint
		{
			Instance = instance.Value
		};
	}
}
