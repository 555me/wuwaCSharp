using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicPortalCreatorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicPortalCreatorComponent? FbInstance;

	protected new DynamicPortalCreatorComponent_SetValue? PocoInterface;

	private IDynamicPortalByBullet _ModelCache;

	private bool _ModelInited;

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

	public virtual IDynamicPortalByBullet Model
	{
		get
		{
			if (_ModelInited)
			{
				return _ModelCache;
			}
			_ModelInited = true;
			if (FbInstance != null)
			{
				_ModelCache = IDynamicPortalByBullet.Create(FbInstance.Model);
			}
			else
			{
				_ModelCache = PocoInterface?.Model;
			}
			return _ModelCache;
		}
		set
		{
			GetOrCreatePoco().Model = value;
			_ModelInited = false;
		}
	}

	private DynamicPortalCreatorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicPortalCreatorComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicPortalCreatorComponent_SetValue());
	}

	public static DynamicPortalCreatorComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicPortalCreatorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicPortalCreatorComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicPortalCreatorComponent CreateFromSetValue(DynamicPortalCreatorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicPortalCreatorComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicPortalCreatorComponent_SetValue ToSetValue()
	{
		return new DynamicPortalCreatorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Model = Model
		};
	}
}
