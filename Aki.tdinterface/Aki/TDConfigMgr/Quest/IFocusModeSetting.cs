using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFocusModeSetting
{
	protected Aki.TDConfigMgr.Quest.Fb.IFocusModeSetting? FbInstance;

	protected IFocusModeSetting_SetValue? PocoInterface;

	public virtual bool? CanOpenFocusMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanOpenFocusMode;
			}
			return PocoInterface?.CanOpenFocusMode;
		}
		set
		{
			GetOrCreatePoco().CanOpenFocusMode = value;
		}
	}

	public virtual bool? IsFocusModeInherit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFocusModeInherit;
			}
			return PocoInterface?.IsFocusModeInherit;
		}
		set
		{
			GetOrCreatePoco().IsFocusModeInherit = value;
		}
	}

	public virtual bool? CanAcceptInFocusMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanAcceptInFocusMode;
			}
			return PocoInterface?.CanAcceptInFocusMode;
		}
		set
		{
			GetOrCreatePoco().CanAcceptInFocusMode = value;
		}
	}

	public virtual bool? IsFocusModeWhiteList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFocusModeWhiteList;
			}
			return PocoInterface?.IsFocusModeWhiteList;
		}
		set
		{
			GetOrCreatePoco().IsFocusModeWhiteList = value;
		}
	}

	private IFocusModeSetting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFocusModeSetting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFocusModeSetting_SetValue());
	}

	public static IFocusModeSetting Create(Aki.TDConfigMgr.Quest.Fb.IFocusModeSetting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusModeSetting
		{
			FbInstance = instance
		};
	}

	public static IFocusModeSetting CreateFromSetValue(IFocusModeSetting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusModeSetting
		{
			PocoInterface = value
		};
	}

	public IFocusModeSetting_SetValue ToSetValue()
	{
		return new IFocusModeSetting_SetValue
		{
			CanOpenFocusMode = CanOpenFocusMode,
			IsFocusModeInherit = IsFocusModeInherit,
			CanAcceptInFocusMode = CanAcceptInFocusMode,
			IsFocusModeWhiteList = IsFocusModeWhiteList
		};
	}
}
