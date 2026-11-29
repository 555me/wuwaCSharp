using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityPackageComponent : IComponentBase
{
	private IEntityPackageComponent Instance;

	private IEntityPackageData? _PackageDataCache;

	private bool _PackageDataInited;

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

	public virtual bool BindTemplate => Instance.BindTemplate;

	public virtual IEntityPackageData? PackageData
	{
		get
		{
			if (_PackageDataInited)
			{
				return _PackageDataCache;
			}
			_PackageDataInited = true;
			_PackageDataCache = IEntityPackageData.Create(Instance.PackageData);
			return _PackageDataCache;
		}
	}

	public static EntityPackageComponent Create(IEntityPackageComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityPackageComponent
		{
			Instance = instance.Value
		};
	}
}
