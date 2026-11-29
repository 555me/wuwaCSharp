using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpringArmFixConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISpringArmFixConfig? FbInstance;

	protected ISpringArmFixConfig_SetValue? PocoInterface;

	public virtual bool? LeftRightFix
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeftRightFix;
			}
			return PocoInterface?.LeftRightFix;
		}
		set
		{
			GetOrCreatePoco().LeftRightFix = value;
		}
	}

	public virtual bool? ForwardBackFix
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardBackFix;
			}
			return PocoInterface?.ForwardBackFix;
		}
		set
		{
			GetOrCreatePoco().ForwardBackFix = value;
		}
	}

	public virtual bool? UpDownFix
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UpDownFix;
			}
			return PocoInterface?.UpDownFix;
		}
		set
		{
			GetOrCreatePoco().UpDownFix = value;
		}
	}

	private ISpringArmFixConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpringArmFixConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpringArmFixConfig_SetValue());
	}

	public static ISpringArmFixConfig Create(Aki.TDConfigMgr.Action.Fb.ISpringArmFixConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpringArmFixConfig
		{
			FbInstance = instance
		};
	}

	public static ISpringArmFixConfig CreateFromSetValue(ISpringArmFixConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpringArmFixConfig
		{
			PocoInterface = value
		};
	}

	public ISpringArmFixConfig_SetValue ToSetValue()
	{
		return new ISpringArmFixConfig_SetValue
		{
			LeftRightFix = LeftRightFix,
			ForwardBackFix = ForwardBackFix,
			UpDownFix = UpDownFix
		};
	}
}
