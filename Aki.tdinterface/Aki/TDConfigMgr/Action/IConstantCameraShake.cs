using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IConstantCameraShake : ICameraShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IConstantCameraShake? FbInstance;

	protected new IConstantCameraShake_SetValue? PocoInterface;

	public override ECameraShakeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraShakeType.Constant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IConstantCameraShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConstantCameraShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConstantCameraShake_SetValue());
	}

	public static IConstantCameraShake Create(Aki.TDConfigMgr.Action.Fb.IConstantCameraShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConstantCameraShake
		{
			FbInstance = instance
		};
	}

	public static IConstantCameraShake CreateFromSetValue(IConstantCameraShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConstantCameraShake
		{
			PocoInterface = value
		};
	}

	public new IConstantCameraShake_SetValue ToSetValue()
	{
		return new IConstantCameraShake_SetValue
		{
			Type = Type
		};
	}
}
