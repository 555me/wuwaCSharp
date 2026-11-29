using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVariableMotion : ISceneItemMoveMotionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IVariableMotion? FbInstance;

	protected new IVariableMotion_SetValue? PocoInterface;

	public override EMoveMotion Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveMotion.UniformMotion;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Acceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Acceleration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Acceleration;
		}
		set
		{
			GetOrCreatePoco().Acceleration = value;
		}
	}

	public virtual float MaxSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxSpeed = value;
		}
	}

	private IVariableMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVariableMotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVariableMotion_SetValue());
	}

	public static IVariableMotion Create(Aki.TDConfigMgr.Action.Fb.IVariableMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVariableMotion
		{
			FbInstance = instance
		};
	}

	public static IVariableMotion CreateFromSetValue(IVariableMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVariableMotion
		{
			PocoInterface = value
		};
	}

	public new IVariableMotion_SetValue ToSetValue()
	{
		return new IVariableMotion_SetValue
		{
			Type = Type,
			Acceleration = Acceleration,
			MaxSpeed = MaxSpeed
		};
	}
}
