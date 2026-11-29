using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class BuffConsumerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.BuffConsumerComponent? FbInstance;

	protected new BuffConsumerComponent_SetValue? PocoInterface;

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

	public virtual long BuffId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BuffId;
		}
		set
		{
			GetOrCreatePoco().BuffId = value;
		}
	}

	public virtual long? BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			return PocoInterface?.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	public virtual int? ProducerEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProducerEntityId;
			}
			return PocoInterface?.ProducerEntityId;
		}
		set
		{
			GetOrCreatePoco().ProducerEntityId = value;
		}
	}

	private BuffConsumerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BuffConsumerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BuffConsumerComponent_SetValue());
	}

	public static BuffConsumerComponent Create(Aki.TDConfigMgr.Component.Fb.BuffConsumerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BuffConsumerComponent
		{
			FbInstance = instance
		};
	}

	public static BuffConsumerComponent CreateFromSetValue(BuffConsumerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BuffConsumerComponent
		{
			PocoInterface = value
		};
	}

	public new BuffConsumerComponent_SetValue ToSetValue()
	{
		return new BuffConsumerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BuffId = BuffId,
			BulletId = BulletId,
			ProducerEntityId = ProducerEntityId
		};
	}
}
