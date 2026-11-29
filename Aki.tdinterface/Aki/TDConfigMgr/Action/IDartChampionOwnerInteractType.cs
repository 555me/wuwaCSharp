using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDartChampionOwnerInteractType : IDartInteractTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDartChampionOwnerInteractType? FbInstance;

	protected new IDartChampionOwnerInteractType_SetValue? PocoInterface;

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

	private IDartChampionOwnerInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDartChampionOwnerInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDartChampionOwnerInteractType_SetValue());
	}

	public static IDartChampionOwnerInteractType Create(Aki.TDConfigMgr.Action.Fb.IDartChampionOwnerInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDartChampionOwnerInteractType
		{
			FbInstance = instance
		};
	}

	public static IDartChampionOwnerInteractType CreateFromSetValue(IDartChampionOwnerInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDartChampionOwnerInteractType
		{
			PocoInterface = value
		};
	}

	public new IDartChampionOwnerInteractType_SetValue ToSetValue()
	{
		return new IDartChampionOwnerInteractType_SetValue
		{
			Type = Type,
			CompetitorId = CompetitorId
		};
	}
}
