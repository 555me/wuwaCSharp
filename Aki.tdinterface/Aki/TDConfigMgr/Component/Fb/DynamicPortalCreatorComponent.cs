using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicPortalCreatorComponent : IComponentBase
{
	private IDynamicPortalCreatorComponent Instance;

	private IDynamicPortalByBullet? _ModelCache;

	private bool _ModelInited;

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

	public virtual IDynamicPortalByBullet Model
	{
		get
		{
			if (_ModelInited)
			{
				return _ModelCache;
			}
			_ModelInited = true;
			_ModelCache = IDynamicPortalByBullet.Create(Instance.Model);
			return _ModelCache;
		}
	}

	public static DynamicPortalCreatorComponent Create(IDynamicPortalCreatorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicPortalCreatorComponent
		{
			Instance = instance.Value
		};
	}
}
