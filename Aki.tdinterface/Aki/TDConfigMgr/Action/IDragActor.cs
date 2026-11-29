using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDragActor : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDragActor? FbInstance;

	protected new IDragActor_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	private IDragActor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDragActor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDragActor_SetValue());
	}

	public static IDragActor Create(Aki.TDConfigMgr.Action.Fb.IDragActor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDragActor
		{
			FbInstance = instance
		};
	}

	public static IDragActor CreateFromSetValue(IDragActor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDragActor
		{
			PocoInterface = value
		};
	}

	public new IDragActor_SetValue ToSetValue()
	{
		return new IDragActor_SetValue
		{
			Type = Type,
			TargetEntityId = TargetEntityId
		};
	}
}
