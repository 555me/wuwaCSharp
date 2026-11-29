using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResumeSystemRewardPopup : ActionParams
{
	private IResumeSystemRewardPopup Instance;

	private IResumeGiantDeliveryRewardPopup? _SystemTypeCache;

	private bool _SystemTypeInited;

	public virtual IResumeGiantDeliveryRewardPopup SystemType
	{
		get
		{
			if (_SystemTypeInited)
			{
				return _SystemTypeCache;
			}
			_SystemTypeInited = true;
			_SystemTypeCache = IResumeGiantDeliveryRewardPopup.Create(Instance.SystemType);
			return _SystemTypeCache;
		}
	}

	public static ResumeSystemRewardPopup Create(IResumeSystemRewardPopup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResumeSystemRewardPopup
		{
			Instance = instance.Value
		};
	}
}
