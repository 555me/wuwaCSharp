using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IImmediateStartCondition : ISpawnMonsterStartCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IImmediateStartCondition? FbInstance;

	protected new IImmediateStartCondition_SetValue? PocoInterface;

	public override ESpawnMonsterStartCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IImmediateStartCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IImmediateStartCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IImmediateStartCondition_SetValue());
	}

	public static IImmediateStartCondition Create(Aki.TDConfigMgr.Component.Fb.IImmediateStartCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IImmediateStartCondition
		{
			FbInstance = instance
		};
	}

	public static IImmediateStartCondition CreateFromSetValue(IImmediateStartCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IImmediateStartCondition
		{
			PocoInterface = value
		};
	}

	public new IImmediateStartCondition_SetValue ToSetValue()
	{
		return new IImmediateStartCondition_SetValue
		{
			Type = Type
		};
	}
}
