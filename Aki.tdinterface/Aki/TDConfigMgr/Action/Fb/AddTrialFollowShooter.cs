using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AddTrialFollowShooter : ActionParams
{
	private IAddTrialFollowShooter Instance;

	private IActiveRange? _ActiveRangeCache;

	private bool _ActiveRangeInited;

	public virtual int Id => Instance.Id;

	public virtual IActiveRange ActiveRange
	{
		get
		{
			if (_ActiveRangeInited)
			{
				return _ActiveRangeCache;
			}
			_ActiveRangeInited = true;
			_ActiveRangeCache = IActiveRange.Create(Instance.ActiveRange);
			return _ActiveRangeCache;
		}
	}

	public static AddTrialFollowShooter Create(IAddTrialFollowShooter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AddTrialFollowShooter
		{
			Instance = instance.Value
		};
	}
}
