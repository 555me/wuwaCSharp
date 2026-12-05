using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITurntableControlType
{
	protected Aki.TDConfigMgr.Component.Fb.ITurntableControlType? FbInstance;

	protected ITurntableControlType_SetValue? PocoInterface;

	public virtual EControllerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControllerType.FreeAngle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RotationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RotationSpeed;
		}
		set
		{
			GetOrCreatePoco().RotationSpeed = value;
		}
	}

	private ITurntableControlType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITurntableControlType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableControlType_SetValue());
	}

	public static ITurntableControlType Create(Aki.TDConfigMgr.Component.Fb.ITurntableControlType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableControlType
		{
			FbInstance = instance
		};
	}

	public static ITurntableControlType CreateFromSetValue(ITurntableControlType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableControlType
		{
			PocoInterface = value
		};
	}

	public ITurntableControlType_SetValue ToSetValue()
	{
		return new ITurntableControlType_SetValue
		{
			Type = Type,
			RotationSpeed = RotationSpeed
		};
	}
}
