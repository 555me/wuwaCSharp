using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTip2PrepareCountdown : ICommonTip2Type
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTip2PrepareCountdown? FbInstance;

	protected new ICommonTip2PrepareCountdown_SetValue? PocoInterface;

	public override ECommonTip2Type Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTip2Type.PrepareCountdown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int CountDownNum
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CountDownNum;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CountDownNum;
		}
		set
		{
			GetOrCreatePoco().CountDownNum = value;
		}
	}

	public virtual string TidCountDownTxt
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidCountDownTxt;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidCountDownTxt;
		}
		set
		{
			GetOrCreatePoco().TidCountDownTxt = value;
		}
	}

	public virtual ECountDownUiStyle? UiStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiStyle;
			}
			return PocoInterface?.UiStyle;
		}
		set
		{
			GetOrCreatePoco().UiStyle = value;
		}
	}

	public virtual bool? IsBlockPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsBlockPlayer;
			}
			return PocoInterface?.IsBlockPlayer;
		}
		set
		{
			GetOrCreatePoco().IsBlockPlayer = value;
		}
	}

	public virtual string? EdTidCountDownTxt
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidCountDownTxt;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidCountDownTxt = value;
		}
	}

	private ICommonTip2PrepareCountdown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTip2PrepareCountdown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTip2PrepareCountdown_SetValue());
	}

	public static ICommonTip2PrepareCountdown Create(Aki.TDConfigMgr.Action.Fb.ICommonTip2PrepareCountdown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTip2PrepareCountdown
		{
			FbInstance = instance
		};
	}

	public static ICommonTip2PrepareCountdown CreateFromSetValue(ICommonTip2PrepareCountdown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTip2PrepareCountdown
		{
			PocoInterface = value
		};
	}

	public new ICommonTip2PrepareCountdown_SetValue ToSetValue()
	{
		return new ICommonTip2PrepareCountdown_SetValue
		{
			Type = Type,
			CountDownNum = CountDownNum,
			TidCountDownTxt = TidCountDownTxt,
			UiStyle = UiStyle,
			IsBlockPlayer = IsBlockPlayer,
			EdTidCountDownTxt = EdTidCountDownTxt
		};
	}
}
