using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRideFlyingCar : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IRideFlyingCar? FbInstance;

	protected new IRideFlyingCar_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? FirstPersonCameraTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FirstPersonCameraTag;
			}
			return PocoInterface?.FirstPersonCameraTag;
		}
		set
		{
			GetOrCreatePoco().FirstPersonCameraTag = value;
		}
	}

	public virtual int? ThirdPersonCameraTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ThirdPersonCameraTag;
			}
			return PocoInterface?.ThirdPersonCameraTag;
		}
		set
		{
			GetOrCreatePoco().ThirdPersonCameraTag = value;
		}
	}

	private IRideFlyingCar_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRideFlyingCar 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRideFlyingCar_SetValue());
	}

	public static IRideFlyingCar Create(Aki.TDConfigMgr.Action.Fb.IRideFlyingCar? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRideFlyingCar
		{
			FbInstance = instance
		};
	}

	public static IRideFlyingCar CreateFromSetValue(IRideFlyingCar_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRideFlyingCar
		{
			PocoInterface = value
		};
	}

	public new IRideFlyingCar_SetValue ToSetValue()
	{
		return new IRideFlyingCar_SetValue
		{
			Type = Type,
			FirstPersonCameraTag = FirstPersonCameraTag,
			ThirdPersonCameraTag = ThirdPersonCameraTag
		};
	}
}
