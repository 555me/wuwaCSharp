using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterLookAtEntityData : ICharacterLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.ICharacterLookAtEntityData? FbInstance;

	protected new ICharacterLookAtEntityData_SetValue? PocoInterface;

	public override ECharacterLookAt Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECharacterLookAt.Empty;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ICharacterLookAtEntityData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterLookAtEntityData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterLookAtEntityData_SetValue());
	}

	public static ICharacterLookAtEntityData Create(Aki.TDConfigMgr.Action.Fb.ICharacterLookAtEntityData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterLookAtEntityData
		{
			FbInstance = instance
		};
	}

	public static ICharacterLookAtEntityData CreateFromSetValue(ICharacterLookAtEntityData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterLookAtEntityData
		{
			PocoInterface = value
		};
	}

	public new ICharacterLookAtEntityData_SetValue ToSetValue()
	{
		return new ICharacterLookAtEntityData_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
