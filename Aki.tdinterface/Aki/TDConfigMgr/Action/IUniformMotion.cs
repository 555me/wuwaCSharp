using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUniformMotion : ISceneItemMoveMotionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IUniformMotion? FbInstance;

	protected new IUniformMotion_SetValue? PocoInterface;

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

	public virtual float Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	private IUniformMotion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUniformMotion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUniformMotion_SetValue());
	}

	public static IUniformMotion Create(Aki.TDConfigMgr.Action.Fb.IUniformMotion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUniformMotion
		{
			FbInstance = instance
		};
	}

	public static IUniformMotion CreateFromSetValue(IUniformMotion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUniformMotion
		{
			PocoInterface = value
		};
	}

	public new IUniformMotion_SetValue ToSetValue()
	{
		return new IUniformMotion_SetValue
		{
			Type = Type,
			Time = Time
		};
	}
}
