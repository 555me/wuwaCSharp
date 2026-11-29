using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UnlockDungeonEntry : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UnlockDungeonEntry? FbInstance;

	protected UnlockDungeonEntry_SetValue? PocoInterface;

	public virtual int DungeonEntryId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonEntryId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DungeonEntryId;
		}
		set
		{
			GetOrCreatePoco().DungeonEntryId = value;
		}
	}

	private UnlockDungeonEntry_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("UnlockDungeonEntry 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new UnlockDungeonEntry_SetValue());
	}

	public static UnlockDungeonEntry Create(Aki.TDConfigMgr.Action.Fb.UnlockDungeonEntry? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnlockDungeonEntry
		{
			FbInstance = instance
		};
	}

	public static UnlockDungeonEntry CreateFromSetValue(UnlockDungeonEntry_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new UnlockDungeonEntry
		{
			PocoInterface = value
		};
	}

	public UnlockDungeonEntry_SetValue ToSetValue()
	{
		return new UnlockDungeonEntry_SetValue
		{
			DungeonEntryId = DungeonEntryId
		};
	}
}
