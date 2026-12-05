using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableFuncConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IEnableFuncConfig? FbInstance;

	protected IEnableFuncConfig_SetValue? PocoInterface;

	public virtual float? DelayDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayDuration;
			}
			return PocoInterface?.DelayDuration;
		}
		set
		{
			GetOrCreatePoco().DelayDuration = value;
		}
	}

	public virtual bool? IsEnableEsc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnableEsc;
			}
			return PocoInterface?.IsEnableEsc;
		}
		set
		{
			GetOrCreatePoco().IsEnableEsc = value;
		}
	}

	public virtual bool? IsEnablePhoto
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnablePhoto;
			}
			return PocoInterface?.IsEnablePhoto;
		}
		set
		{
			GetOrCreatePoco().IsEnablePhoto = value;
		}
	}

	private IEnableFuncConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableFuncConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableFuncConfig_SetValue());
	}

	public static IEnableFuncConfig Create(Aki.TDConfigMgr.Action.Fb.IEnableFuncConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableFuncConfig
		{
			FbInstance = instance
		};
	}

	public static IEnableFuncConfig CreateFromSetValue(IEnableFuncConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableFuncConfig
		{
			PocoInterface = value
		};
	}

	public IEnableFuncConfig_SetValue ToSetValue()
	{
		return new IEnableFuncConfig_SetValue
		{
			DelayDuration = DelayDuration,
			IsEnableEsc = IsEnableEsc,
			IsEnablePhoto = IsEnablePhoto
		};
	}
}
