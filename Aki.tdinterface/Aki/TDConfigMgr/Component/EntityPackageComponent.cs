using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityPackageComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityPackageComponent? FbInstance;

	protected new EntityPackageComponent_SetValue? PocoInterface;

	private IEntityPackageData _PackageDataCache;

	private bool _PackageDataInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual bool BindTemplate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindTemplate;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.BindTemplate;
		}
		set
		{
			GetOrCreatePoco().BindTemplate = value;
		}
	}

	public virtual IEntityPackageData? PackageData
	{
		get
		{
			if (_PackageDataInited)
			{
				return _PackageDataCache;
			}
			_PackageDataInited = true;
			if (FbInstance != null)
			{
				_PackageDataCache = IEntityPackageData.Create(FbInstance.PackageData);
			}
			else
			{
				_PackageDataCache = PocoInterface?.PackageData;
			}
			return _PackageDataCache;
		}
		set
		{
			GetOrCreatePoco().PackageData = value;
			_PackageDataInited = false;
		}
	}

	private EntityPackageComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityPackageComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityPackageComponent_SetValue());
	}

	public static EntityPackageComponent Create(Aki.TDConfigMgr.Component.Fb.EntityPackageComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityPackageComponent
		{
			FbInstance = instance
		};
	}

	public static EntityPackageComponent CreateFromSetValue(EntityPackageComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityPackageComponent
		{
			PocoInterface = value
		};
	}

	public new EntityPackageComponent_SetValue ToSetValue()
	{
		return new EntityPackageComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BindTemplate = BindTemplate,
			PackageData = PackageData
		};
	}
}
