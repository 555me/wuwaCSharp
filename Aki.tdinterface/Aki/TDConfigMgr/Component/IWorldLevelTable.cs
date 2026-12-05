using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWorldLevelTable : IWorldLevelBonusType
{
	protected new Aki.TDConfigMgr.Component.Fb.IWorldLevelTable? FbInstance;

	protected new IWorldLevelTable_SetValue? PocoInterface;

	public override EWorldLevelBonus Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWorldLevelBonus.WorldLevelTable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? WorldLevelBonusId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WorldLevelBonusId;
			}
			return PocoInterface?.WorldLevelBonusId;
		}
		set
		{
			GetOrCreatePoco().WorldLevelBonusId = value;
		}
	}

	private IWorldLevelTable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWorldLevelTable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWorldLevelTable_SetValue());
	}

	public static IWorldLevelTable Create(Aki.TDConfigMgr.Component.Fb.IWorldLevelTable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWorldLevelTable
		{
			FbInstance = instance
		};
	}

	public static IWorldLevelTable CreateFromSetValue(IWorldLevelTable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWorldLevelTable
		{
			PocoInterface = value
		};
	}

	public new IWorldLevelTable_SetValue ToSetValue()
	{
		return new IWorldLevelTable_SetValue
		{
			Type = Type,
			WorldLevelBonusId = WorldLevelBonusId
		};
	}
}
