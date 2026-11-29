using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CommonTip : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CommonTip? FbInstance;

	protected CommonTip_SetValue? PocoInterface;

	public virtual ICommonTipType TipOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TipOption;
			}
			return PocoInterface?.TipOption;
		}
		set
		{
			GetOrCreatePoco().TipOption = value;
		}
	}

	public virtual int? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual string? Token
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Token;
			}
			return PocoInterface?.Token;
		}
		set
		{
			GetOrCreatePoco().Token = value;
		}
	}

	private CommonTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CommonTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CommonTip_SetValue());
	}

	public static CommonTip Create(Aki.TDConfigMgr.Action.Fb.CommonTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CommonTip
		{
			FbInstance = instance
		};
	}

	public static CommonTip CreateFromSetValue(CommonTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CommonTip
		{
			PocoInterface = value
		};
	}

	public CommonTip_SetValue ToSetValue()
	{
		return new CommonTip_SetValue
		{
			TipOption = TipOption,
			Duration = Duration,
			Token = Token
		};
	}
}
