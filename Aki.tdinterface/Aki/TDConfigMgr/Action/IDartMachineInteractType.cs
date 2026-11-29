using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDartMachineInteractType : IDartInteractTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDartMachineInteractType? FbInstance;

	protected new IDartMachineInteractType_SetValue? PocoInterface;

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

	public virtual List<int> CanInviteCompetitorIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanInviteCompetitorIds;
			}
			return PocoInterface?.CanInviteCompetitorIds;
		}
		set
		{
			GetOrCreatePoco().CanInviteCompetitorIds = value;
		}
	}

	public virtual int? ChampionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChampionId;
			}
			return PocoInterface?.ChampionId;
		}
		set
		{
			GetOrCreatePoco().ChampionId = value;
		}
	}

	private IDartMachineInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDartMachineInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDartMachineInteractType_SetValue());
	}

	public static IDartMachineInteractType Create(Aki.TDConfigMgr.Action.Fb.IDartMachineInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDartMachineInteractType
		{
			FbInstance = instance
		};
	}

	public static IDartMachineInteractType CreateFromSetValue(IDartMachineInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDartMachineInteractType
		{
			PocoInterface = value
		};
	}

	public new IDartMachineInteractType_SetValue ToSetValue()
	{
		return new IDartMachineInteractType_SetValue
		{
			Type = Type,
			CanInviteCompetitorIds = CanInviteCompetitorIds,
			ChampionId = ChampionId
		};
	}
}
