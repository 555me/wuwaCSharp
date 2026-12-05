using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayerLookTowards : ActionParams
{
	private IPlayerLookTowards Instance;

	private Aki.TDConfigMgr.Action.ICharacterLookAtData _TargetCache;

	private bool _TargetInited;

	public virtual Aki.TDConfigMgr.Action.ICharacterLookAtData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadPlayerLookTowards_Target(Instance);
			return _TargetCache;
		}
	}

	public static PlayerLookTowards Create(IPlayerLookTowards? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayerLookTowards
		{
			Instance = instance.Value
		};
	}
}
