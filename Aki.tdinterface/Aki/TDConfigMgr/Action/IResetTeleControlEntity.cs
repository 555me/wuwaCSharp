using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResetTeleControlEntity : IResetEntityConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IResetTeleControlEntity? FbInstance;

	protected new IResetTeleControlEntity_SetValue? PocoInterface;

	public override EResetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetEntityType.TeleControl;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IResetTeleControlEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetTeleControlEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetTeleControlEntity_SetValue());
	}

	public static IResetTeleControlEntity Create(Aki.TDConfigMgr.Action.Fb.IResetTeleControlEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetTeleControlEntity
		{
			FbInstance = instance
		};
	}

	public static IResetTeleControlEntity CreateFromSetValue(IResetTeleControlEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetTeleControlEntity
		{
			PocoInterface = value
		};
	}

	public new IResetTeleControlEntity_SetValue ToSetValue()
	{
		return new IResetTeleControlEntity_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
