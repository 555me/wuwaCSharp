using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeElementalBoxState : ActionParams
{
	private IChangeElementalBoxState Instance;

	private Aki.TDConfigMgr.Action.IChangeElementalBoxStateTarget _TargetCache;

	private bool _TargetInited;

	public virtual Aki.TDConfigMgr.Action.IChangeElementalBoxStateTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadChangeElementalBoxState_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual string State => Instance.State;

	public static ChangeElementalBoxState Create(IChangeElementalBoxState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeElementalBoxState
		{
			Instance = instance.Value
		};
	}
}
