using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolCycleOncely : ICycleModeType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrolCycleOncely? FbInstance;

	protected new IPatrolCycleOncely_SetValue? PocoInterface;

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

	private IPatrolCycleOncely_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolCycleOncely_SetValue());
	}

	public static IPatrolCycleOncely Create(Aki.TDConfigMgr.Component.Fb.IPatrolCycleOncely? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolCycleOncely
		{
			FbInstance = instance
		};
	}

	public static IPatrolCycleOncely CreateFromSetValue(IPatrolCycleOncely_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolCycleOncely
		{
			PocoInterface = value
		};
	}

	public new IPatrolCycleOncely_SetValue ToSetValue()
	{
		return new IPatrolCycleOncely_SetValue
		{
			Type = Type
		};
	}
}
