using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RefreshSingleComponent : IComponentBase
{
	private IRefreshSingleComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int RefreshInterval => Instance.RefreshInterval;

	public virtual bool DelayRefresh => Instance.DelayRefresh;

	public virtual string TemplateGuid => Instance.TemplateGuid;

	public static RefreshSingleComponent Create(IRefreshSingleComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RefreshSingleComponent
		{
			Instance = instance.Value
		};
	}
}
