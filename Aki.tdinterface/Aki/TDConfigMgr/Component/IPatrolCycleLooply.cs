using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolCycleLooply : ICycleModeType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolCycleLooply? FbInstance;

	protected new IPatrolCycleLooply_SetValue? PocoInterface;

	public override EPatrolCycleMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPatrolCycleMode.Loop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool IsCircle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCircle;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCircle;
		}
		set
		{
			GetOrCreatePoco().IsCircle = value;
		}
	}

	private IPatrolCycleLooply_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolCycleLooply 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolCycleLooply_SetValue());
	}

	public static IPatrolCycleLooply Create(Aki.TDConfigMgr.Component.Fb.IPatrolCycleLooply? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolCycleLooply
		{
			FbInstance = instance
		};
	}

	public static IPatrolCycleLooply CreateFromSetValue(IPatrolCycleLooply_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolCycleLooply
		{
			PocoInterface = value
		};
	}

	public new IPatrolCycleLooply_SetValue ToSetValue()
	{
		return new IPatrolCycleLooply_SetValue
		{
			Type = Type,
			IsCircle = IsCircle
		};
	}
}
