using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshSingle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshSingle Instance;

	private ITempleGuid? _TemplateGuidCache;

	private bool _TemplateGuidInited;

	public virtual int RefreshInterval => Instance.RefreshInterval;

	public virtual int MaxRefreshTimes => Instance.MaxRefreshTimes;

	public virtual bool DelayRefresh => Instance.DelayRefresh;

	public virtual ITempleGuid TemplateGuid
	{
		get
		{
			if (_TemplateGuidInited)
			{
				return _TemplateGuidCache;
			}
			_TemplateGuidInited = true;
			_TemplateGuidCache = ITempleGuid.Create(Instance.TemplateGuid);
			return _TemplateGuidCache;
		}
	}

	public static IRefreshSingle Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshSingle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshSingle
		{
			Instance = instance.Value
		};
	}
}
