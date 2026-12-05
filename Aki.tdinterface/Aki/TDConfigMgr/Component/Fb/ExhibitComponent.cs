using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ExhibitComponent : IComponentBase
{
	private IExhibitComponent Instance;

	private Aki.TDConfigMgr.Component.IExhibitItemType _ExhibitConfigCache;

	private bool _ExhibitConfigInited;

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

	public virtual Aki.TDConfigMgr.Component.IExhibitItemType ExhibitConfig
	{
		get
		{
			if (_ExhibitConfigInited)
			{
				return _ExhibitConfigCache;
			}
			_ExhibitConfigInited = true;
			_ExhibitConfigCache = ComponentReadHelper.ReadExhibitComponent_ExhibitConfig(Instance);
			return _ExhibitConfigCache;
		}
	}

	public static ExhibitComponent Create(IExhibitComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExhibitComponent
		{
			Instance = instance.Value
		};
	}
}
