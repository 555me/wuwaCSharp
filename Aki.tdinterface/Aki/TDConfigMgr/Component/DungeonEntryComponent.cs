using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DungeonEntryComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DungeonEntryComponent? FbInstance;

	protected new DungeonEntryComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	private DungeonEntryComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DungeonEntryComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DungeonEntryComponent_SetValue());
	}

	public static DungeonEntryComponent Create(Aki.TDConfigMgr.Component.Fb.DungeonEntryComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DungeonEntryComponent
		{
			FbInstance = instance
		};
	}

	public static DungeonEntryComponent CreateFromSetValue(DungeonEntryComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DungeonEntryComponent
		{
			PocoInterface = value
		};
	}

	public new DungeonEntryComponent_SetValue ToSetValue()
	{
		return new DungeonEntryComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
