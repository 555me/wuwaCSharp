using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeTrialCharacterTeamUi : ActionParams
{
	private IChangeTrialCharacterTeamUi Instance;

	private Aki.TDConfigMgr.Action.ITrialCharacterTeamUiOperationBase _OperationCache;

	private bool _OperationInited;

	public virtual Aki.TDConfigMgr.Action.ITrialCharacterTeamUiOperationBase Operation
	{
		get
		{
			if (_OperationInited)
			{
				return _OperationCache;
			}
			_OperationInited = true;
			_OperationCache = ActionReadHelper.ReadChangeTrialCharacterTeamUi_Operation(Instance);
			return _OperationCache;
		}
	}

	public static ChangeTrialCharacterTeamUi Create(IChangeTrialCharacterTeamUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeTrialCharacterTeamUi
		{
			Instance = instance.Value
		};
	}
}
