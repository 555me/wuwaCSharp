using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorSoarInWindFieldControlType
{
	protected Aki.TDConfigMgr.Action.Fb.IMotorSoarInWindFieldControlType? FbInstance;

	protected IMotorSoarInWindFieldControlType_SetValue? PocoInterface;

	public virtual EMotorSoarInWindFieldControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMotorSoarInWindFieldControlType.EnterWindField;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMotorSoarInWindFieldControlType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorSoarInWindFieldControlType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorSoarInWindFieldControlType_SetValue());
	}

	public static IMotorSoarInWindFieldControlType Create(Aki.TDConfigMgr.Action.Fb.IMotorSoarInWindFieldControlType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorSoarInWindFieldControlType
		{
			FbInstance = instance
		};
	}

	public static IMotorSoarInWindFieldControlType CreateFromSetValue(IMotorSoarInWindFieldControlType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorSoarInWindFieldControlType
		{
			PocoInterface = value
		};
	}

	public IMotorSoarInWindFieldControlType_SetValue ToSetValue()
	{
		return new IMotorSoarInWindFieldControlType_SetValue
		{
			Type = Type
		};
	}
}
