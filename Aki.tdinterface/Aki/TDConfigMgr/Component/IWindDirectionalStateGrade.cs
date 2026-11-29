using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWindDirectionalStateGrade
{
	protected Aki.TDConfigMgr.Component.Fb.IWindDirectionalStateGrade? FbInstance;

	protected IWindDirectionalStateGrade_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual float Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	public virtual float Strength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Strength;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Strength;
		}
		set
		{
			GetOrCreatePoco().Strength = value;
		}
	}

	private IWindDirectionalStateGrade_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWindDirectionalStateGrade 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWindDirectionalStateGrade_SetValue());
	}

	public static IWindDirectionalStateGrade Create(Aki.TDConfigMgr.Component.Fb.IWindDirectionalStateGrade? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindDirectionalStateGrade
		{
			FbInstance = instance
		};
	}

	public static IWindDirectionalStateGrade CreateFromSetValue(IWindDirectionalStateGrade_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindDirectionalStateGrade
		{
			PocoInterface = value
		};
	}

	public IWindDirectionalStateGrade_SetValue ToSetValue()
	{
		return new IWindDirectionalStateGrade_SetValue
		{
			State = State,
			Speed = Speed,
			Strength = Strength
		};
	}
}
