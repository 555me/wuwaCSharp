using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitStateMagneticStorm : IInitState
{
	protected new Aki.TDConfigMgr.Component.Fb.IInitStateMagneticStorm? FbInstance;

	protected new IInitStateMagneticStorm_SetValue? PocoInterface;

	public override EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInitStateMagneticStorm_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInitStateMagneticStorm 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInitStateMagneticStorm_SetValue());
	}

	public static IInitStateMagneticStorm Create(Aki.TDConfigMgr.Component.Fb.IInitStateMagneticStorm? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitStateMagneticStorm
		{
			FbInstance = instance
		};
	}

	public static IInitStateMagneticStorm CreateFromSetValue(IInitStateMagneticStorm_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitStateMagneticStorm
		{
			PocoInterface = value
		};
	}

	public new IInitStateMagneticStorm_SetValue ToSetValue()
	{
		return new IInitStateMagneticStorm_SetValue
		{
			Type = Type
		};
	}
}
