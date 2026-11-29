using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDartPlayableRoleInteractType : IDartInteractTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDartPlayableRoleInteractType? FbInstance;

	protected new IDartPlayableRoleInteractType_SetValue? PocoInterface;

	public override EDartInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDartInteractType.Machine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int CompetitorId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CompetitorId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CompetitorId;
		}
		set
		{
			GetOrCreatePoco().CompetitorId = value;
		}
	}

	public virtual int? TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			return PocoInterface?.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	private IDartPlayableRoleInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDartPlayableRoleInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDartPlayableRoleInteractType_SetValue());
	}

	public static IDartPlayableRoleInteractType Create(Aki.TDConfigMgr.Action.Fb.IDartPlayableRoleInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDartPlayableRoleInteractType
		{
			FbInstance = instance
		};
	}

	public static IDartPlayableRoleInteractType CreateFromSetValue(IDartPlayableRoleInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDartPlayableRoleInteractType
		{
			PocoInterface = value
		};
	}

	public new IDartPlayableRoleInteractType_SetValue ToSetValue()
	{
		return new IDartPlayableRoleInteractType_SetValue
		{
			Type = Type,
			CompetitorId = CompetitorId,
			TargetEntityId = TargetEntityId
		};
	}
}
