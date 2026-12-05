using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class GodKingFrequencyControllerComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.GodKingFrequencyControllerComponent? FbInstance;

	protected new GodKingFrequencyControllerComponent_SetValue? PocoInterface;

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

	public virtual List<int> StatueEntityIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StatueEntityIdList;
			}
			return PocoInterface?.StatueEntityIdList;
		}
		set
		{
			GetOrCreatePoco().StatueEntityIdList = value;
		}
	}

	public virtual int InitialAttachStatue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialAttachStatue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitialAttachStatue;
		}
		set
		{
			GetOrCreatePoco().InitialAttachStatue = value;
		}
	}

	public virtual int GodKingFrequencyEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GodKingFrequencyEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GodKingFrequencyEntity;
		}
		set
		{
			GetOrCreatePoco().GodKingFrequencyEntity = value;
		}
	}

	public virtual string AttachSocket
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttachSocket;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AttachSocket;
		}
		set
		{
			GetOrCreatePoco().AttachSocket = value;
		}
	}

	public virtual float FlySpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlySpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FlySpeed;
		}
		set
		{
			GetOrCreatePoco().FlySpeed = value;
		}
	}

	public virtual float MaxFlyTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxFlyTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxFlyTime;
		}
		set
		{
			GetOrCreatePoco().MaxFlyTime = value;
		}
	}

	private GodKingFrequencyControllerComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GodKingFrequencyControllerComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GodKingFrequencyControllerComponent_SetValue());
	}

	public static GodKingFrequencyControllerComponent Create(Aki.TDConfigMgr.Component.Fb.GodKingFrequencyControllerComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GodKingFrequencyControllerComponent
		{
			FbInstance = instance
		};
	}

	public static GodKingFrequencyControllerComponent CreateFromSetValue(GodKingFrequencyControllerComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GodKingFrequencyControllerComponent
		{
			PocoInterface = value
		};
	}

	public new GodKingFrequencyControllerComponent_SetValue ToSetValue()
	{
		return new GodKingFrequencyControllerComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			StatueEntityIdList = StatueEntityIdList,
			InitialAttachStatue = InitialAttachStatue,
			GodKingFrequencyEntity = GodKingFrequencyEntity,
			AttachSocket = AttachSocket,
			FlySpeed = FlySpeed,
			MaxFlyTime = MaxFlyTime
		};
	}
}
