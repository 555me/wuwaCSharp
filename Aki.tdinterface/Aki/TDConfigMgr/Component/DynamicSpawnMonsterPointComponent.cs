using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicSpawnMonsterPointComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicSpawnMonsterPointComponent? FbInstance;

	protected new DynamicSpawnMonsterPointComponent_SetValue? PocoInterface;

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

	public virtual int? TagId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TagId;
			}
			return PocoInterface?.TagId;
		}
		set
		{
			GetOrCreatePoco().TagId = value;
		}
	}

	private DynamicSpawnMonsterPointComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicSpawnMonsterPointComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicSpawnMonsterPointComponent_SetValue());
	}

	public static DynamicSpawnMonsterPointComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicSpawnMonsterPointComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicSpawnMonsterPointComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicSpawnMonsterPointComponent CreateFromSetValue(DynamicSpawnMonsterPointComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicSpawnMonsterPointComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicSpawnMonsterPointComponent_SetValue ToSetValue()
	{
		return new DynamicSpawnMonsterPointComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TagId = TagId
		};
	}
}
