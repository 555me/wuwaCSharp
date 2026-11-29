using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggeredEntity : ITargetEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggeredEntity? FbInstance;

	protected new ITriggeredEntity_SetValue? PocoInterface;

	public override ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITriggeredEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggeredEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggeredEntity_SetValue());
	}

	public static ITriggeredEntity Create(Aki.TDConfigMgr.Action.Fb.ITriggeredEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggeredEntity
		{
			FbInstance = instance
		};
	}

	public static ITriggeredEntity CreateFromSetValue(ITriggeredEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggeredEntity
		{
			PocoInterface = value
		};
	}

	public new ITriggeredEntity_SetValue ToSetValue()
	{
		return new ITriggeredEntity_SetValue
		{
			Type = Type
		};
	}
}
