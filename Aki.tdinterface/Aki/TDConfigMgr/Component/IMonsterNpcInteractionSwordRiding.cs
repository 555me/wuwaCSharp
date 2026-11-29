using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterNpcInteractionSwordRiding : IMonsterNpcInteractionConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionSwordRiding? FbInstance;

	protected new IMonsterNpcInteractionSwordRiding_SetValue? PocoInterface;

	public override EMonsterNpcInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMonsterNpcInteractionType.WallRun;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMonsterNpcInteractionSwordRiding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterNpcInteractionSwordRiding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterNpcInteractionSwordRiding_SetValue());
	}

	public static IMonsterNpcInteractionSwordRiding Create(Aki.TDConfigMgr.Component.Fb.IMonsterNpcInteractionSwordRiding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionSwordRiding
		{
			FbInstance = instance
		};
	}

	public static IMonsterNpcInteractionSwordRiding CreateFromSetValue(IMonsterNpcInteractionSwordRiding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterNpcInteractionSwordRiding
		{
			PocoInterface = value
		};
	}

	public new IMonsterNpcInteractionSwordRiding_SetValue ToSetValue()
	{
		return new IMonsterNpcInteractionSwordRiding_SetValue
		{
			Type = Type
		};
	}
}
