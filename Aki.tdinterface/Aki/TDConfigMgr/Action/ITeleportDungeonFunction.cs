using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportDungeonFunction : EnableFunction
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportDungeonFunction? FbInstance;

	protected new ITeleportDungeonFunction_SetValue? PocoInterface;

	public override EEnableFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	public virtual List<int>? DungeonList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonList;
			}
			return PocoInterface?.DungeonList;
		}
		set
		{
			GetOrCreatePoco().DungeonList = value;
		}
	}

	private ITeleportDungeonFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportDungeonFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportDungeonFunction_SetValue());
	}

	public static ITeleportDungeonFunction Create(Aki.TDConfigMgr.Action.Fb.ITeleportDungeonFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportDungeonFunction
		{
			FbInstance = instance
		};
	}

	public static ITeleportDungeonFunction CreateFromSetValue(ITeleportDungeonFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportDungeonFunction
		{
			PocoInterface = value
		};
	}

	public new ITeleportDungeonFunction_SetValue ToSetValue()
	{
		return new ITeleportDungeonFunction_SetValue
		{
			Type = Type,
			Enable = Enable,
			DungeonList = DungeonList
		};
	}
}
