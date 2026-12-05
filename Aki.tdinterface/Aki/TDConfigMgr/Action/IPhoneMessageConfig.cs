using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhoneMessageConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPhoneMessageConfig? FbInstance;

	protected IPhoneMessageConfig_SetValue? PocoInterface;

	public virtual bool? IsJumpToFirstOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsJumpToFirstOption;
			}
			return PocoInterface?.IsJumpToFirstOption;
		}
		set
		{
			GetOrCreatePoco().IsJumpToFirstOption = value;
		}
	}

	private IPhoneMessageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhoneMessageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneMessageConfig_SetValue());
	}

	public static IPhoneMessageConfig Create(Aki.TDConfigMgr.Action.Fb.IPhoneMessageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneMessageConfig
		{
			FbInstance = instance
		};
	}

	public static IPhoneMessageConfig CreateFromSetValue(IPhoneMessageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneMessageConfig
		{
			PocoInterface = value
		};
	}

	public IPhoneMessageConfig_SetValue ToSetValue()
	{
		return new IPhoneMessageConfig_SetValue
		{
			IsJumpToFirstOption = IsJumpToFirstOption
		};
	}
}
