using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicBulletConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicBulletConfig? FbInstance;

	protected IDynamicBulletConfig_SetValue? PocoInterface;

	public virtual int BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	public virtual EPortalModel PortalModel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PortalModel;
			}
			if (PocoInterface == null)
			{
				return EPortalModel.A;
			}
			return PocoInterface.PortalModel;
		}
		set
		{
			GetOrCreatePoco().PortalModel = value;
		}
	}

	public virtual string TemplateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TemplateId;
		}
		set
		{
			GetOrCreatePoco().TemplateId = value;
		}
	}

	private IDynamicBulletConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicBulletConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicBulletConfig_SetValue());
	}

	public static IDynamicBulletConfig Create(Aki.TDConfigMgr.Component.Fb.IDynamicBulletConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicBulletConfig
		{
			FbInstance = instance
		};
	}

	public static IDynamicBulletConfig CreateFromSetValue(IDynamicBulletConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicBulletConfig
		{
			PocoInterface = value
		};
	}

	public IDynamicBulletConfig_SetValue ToSetValue()
	{
		return new IDynamicBulletConfig_SetValue
		{
			BulletId = BulletId,
			PortalModel = PortalModel,
			TemplateId = TemplateId
		};
	}
}
