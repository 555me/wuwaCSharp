using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FurnitureSlotComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FurnitureSlotComponent? FbInstance;

	protected new FurnitureSlotComponent_SetValue? PocoInterface;

	private List<IFurnitureSlot> _SlotsCache;

	private bool _SlotsInited;

	private IFurnitureCamera _FurnitureCameraCache;

	private bool _FurnitureCameraInited;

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

	public virtual List<IFurnitureSlot> Slots
	{
		get
		{
			if (_SlotsInited)
			{
				return _SlotsCache;
			}
			_SlotsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IFurnitureSlot> slots = FbInstance.Slots;
				if (slots != null)
				{
					_SlotsCache = new List<IFurnitureSlot>(slots.Count);
					for (int i = 0; i < slots.Count; i++)
					{
						_SlotsCache.Add(IFurnitureSlot.Create(slots[i]));
					}
				}
			}
			else
			{
				_SlotsCache = PocoInterface?.Slots;
			}
			return _SlotsCache;
		}
		set
		{
			GetOrCreatePoco().Slots = value;
			_SlotsInited = false;
		}
	}

	public virtual IFurnitureCamera? FurnitureCamera
	{
		get
		{
			if (_FurnitureCameraInited)
			{
				return _FurnitureCameraCache;
			}
			_FurnitureCameraInited = true;
			if (FbInstance != null)
			{
				_FurnitureCameraCache = IFurnitureCamera.Create(FbInstance.FurnitureCamera);
			}
			else
			{
				_FurnitureCameraCache = PocoInterface?.FurnitureCamera;
			}
			return _FurnitureCameraCache;
		}
		set
		{
			GetOrCreatePoco().FurnitureCamera = value;
			_FurnitureCameraInited = false;
		}
	}

	private FurnitureSlotComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FurnitureSlotComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FurnitureSlotComponent_SetValue());
	}

	public static FurnitureSlotComponent Create(Aki.TDConfigMgr.Component.Fb.FurnitureSlotComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FurnitureSlotComponent
		{
			FbInstance = instance
		};
	}

	public static FurnitureSlotComponent CreateFromSetValue(FurnitureSlotComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FurnitureSlotComponent
		{
			PocoInterface = value
		};
	}

	public new FurnitureSlotComponent_SetValue ToSetValue()
	{
		return new FurnitureSlotComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Slots = Slots,
			FurnitureCamera = FurnitureCamera
		};
	}
}
