using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TreasureBoxComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TreasureBoxComponent? FbInstance;

	protected new TreasureBoxComponent_SetValue? PocoInterface;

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

	public virtual int TypeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TypeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TypeId;
		}
		set
		{
			GetOrCreatePoco().TypeId = value;
		}
	}

	public virtual bool? IsSupportDiscoverDevice
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSupportDiscoverDevice;
			}
			return PocoInterface?.IsSupportDiscoverDevice;
		}
		set
		{
			GetOrCreatePoco().IsSupportDiscoverDevice = value;
		}
	}

	private TreasureBoxComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TreasureBoxComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TreasureBoxComponent_SetValue());
	}

	public static TreasureBoxComponent Create(Aki.TDConfigMgr.Component.Fb.TreasureBoxComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TreasureBoxComponent
		{
			FbInstance = instance
		};
	}

	public static TreasureBoxComponent CreateFromSetValue(TreasureBoxComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TreasureBoxComponent
		{
			PocoInterface = value
		};
	}

	public new TreasureBoxComponent_SetValue ToSetValue()
	{
		return new TreasureBoxComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TypeId = TypeId,
			IsSupportDiscoverDevice = IsSupportDiscoverDevice
		};
	}
}
