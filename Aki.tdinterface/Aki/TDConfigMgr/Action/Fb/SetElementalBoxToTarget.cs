using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetElementalBoxToTarget : ActionParams
{
	private ISetElementalBoxToTarget Instance;

	private Aki.TDConfigMgr.Action.ITargetEntityType _TargetCache;

	private bool _TargetInited;

	public virtual int ElementalBoxId => Instance.ElementalBoxId;

	public virtual Aki.TDConfigMgr.Action.ITargetEntityType Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadSetElementalBoxToTarget_Target(Instance);
			return _TargetCache;
		}
	}

	public static SetElementalBoxToTarget Create(ISetElementalBoxToTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetElementalBoxToTarget
		{
			Instance = instance.Value
		};
	}
}
