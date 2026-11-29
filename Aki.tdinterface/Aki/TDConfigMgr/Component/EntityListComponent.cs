using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityListComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityListComponent? FbInstance;

	protected new EntityListComponent_SetValue? PocoInterface;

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

	private EntityListComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityListComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityListComponent_SetValue());
	}

	public static EntityListComponent Create(Aki.TDConfigMgr.Component.Fb.EntityListComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityListComponent
		{
			FbInstance = instance
		};
	}

	public static EntityListComponent CreateFromSetValue(EntityListComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityListComponent
		{
			PocoInterface = value
		};
	}

	public new EntityListComponent_SetValue ToSetValue()
	{
		return new EntityListComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
