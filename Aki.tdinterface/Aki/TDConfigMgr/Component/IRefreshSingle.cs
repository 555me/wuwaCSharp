using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshSingle
{
	protected Aki.TDConfigMgr.Component.Fb.IRefreshSingle? FbInstance;

	protected IRefreshSingle_SetValue? PocoInterface;

	private ITempleGuid _TemplateGuidCache;

	private bool _TemplateGuidInited;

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

	public virtual int MaxRefreshTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxRefreshTimes;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxRefreshTimes;
		}
		set
		{
			GetOrCreatePoco().MaxRefreshTimes = value;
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

	public virtual ITempleGuid TemplateGuid
	{
		get
		{
			if (_TemplateGuidInited)
			{
				return _TemplateGuidCache;
			}
			_TemplateGuidInited = true;
			if (FbInstance != null)
			{
				_TemplateGuidCache = ITempleGuid.Create(FbInstance.TemplateGuid);
			}
			else
			{
				_TemplateGuidCache = PocoInterface?.TemplateGuid;
			}
			return _TemplateGuidCache;
		}
		set
		{
			GetOrCreatePoco().TemplateGuid = value;
			_TemplateGuidInited = false;
		}
	}

	private IRefreshSingle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshSingle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshSingle_SetValue());
	}

	public static IRefreshSingle Create(Aki.TDConfigMgr.Component.Fb.IRefreshSingle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshSingle
		{
			FbInstance = instance
		};
	}

	public static IRefreshSingle CreateFromSetValue(IRefreshSingle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshSingle
		{
			PocoInterface = value
		};
	}

	public IRefreshSingle_SetValue ToSetValue()
	{
		return new IRefreshSingle_SetValue
		{
			RefreshInterval = RefreshInterval,
			MaxRefreshTimes = MaxRefreshTimes,
			DelayRefresh = DelayRefresh,
			TemplateGuid = TemplateGuid
		};
	}
}
