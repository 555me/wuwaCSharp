using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RefreshSingleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RefreshSingleComponent? FbInstance;

	protected new RefreshSingleComponent_SetValue? PocoInterface;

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

	public virtual int RefreshInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshInterval;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RefreshInterval;
		}
		set
		{
			GetOrCreatePoco().RefreshInterval = value;
		}
	}

	public virtual bool DelayRefresh
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayRefresh;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DelayRefresh;
		}
		set
		{
			GetOrCreatePoco().DelayRefresh = value;
		}
	}

	public virtual string TemplateGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateGuid;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TemplateGuid;
		}
		set
		{
			GetOrCreatePoco().TemplateGuid = value;
		}
	}

	private RefreshSingleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RefreshSingleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RefreshSingleComponent_SetValue());
	}

	public static RefreshSingleComponent Create(Aki.TDConfigMgr.Component.Fb.RefreshSingleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RefreshSingleComponent
		{
			FbInstance = instance
		};
	}

	public static RefreshSingleComponent CreateFromSetValue(RefreshSingleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RefreshSingleComponent
		{
			PocoInterface = value
		};
	}

	public new RefreshSingleComponent_SetValue ToSetValue()
	{
		return new RefreshSingleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RefreshInterval = RefreshInterval,
			DelayRefresh = DelayRefresh,
			TemplateGuid = TemplateGuid
		};
	}
}
