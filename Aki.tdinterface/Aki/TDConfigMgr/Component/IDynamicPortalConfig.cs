using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicPortalConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicPortalConfig? FbInstance;

	protected IDynamicPortalConfig_SetValue? PocoInterface;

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

	private IDynamicPortalConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicPortalConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicPortalConfig_SetValue());
	}

	public static IDynamicPortalConfig Create(Aki.TDConfigMgr.Component.Fb.IDynamicPortalConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicPortalConfig
		{
			FbInstance = instance
		};
	}

	public static IDynamicPortalConfig CreateFromSetValue(IDynamicPortalConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicPortalConfig
		{
			PocoInterface = value
		};
	}

	public IDynamicPortalConfig_SetValue ToSetValue()
	{
		return new IDynamicPortalConfig_SetValue
		{
			PortalModel = PortalModel,
			TemplateId = TemplateId
		};
	}
}
