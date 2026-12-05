using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FurnitureSlotComponent : IComponentBase
{
	private IFurnitureSlotComponent Instance;

	private List<IFurnitureSlot> _SlotsCache;

	private bool _SlotsInited;

	private IFurnitureCamera? _FurnitureCameraCache;

	private bool _FurnitureCameraInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IFurnitureSlot> Slots
	{
		get
		{
			if (_SlotsInited)
			{
				return _SlotsCache;
			}
			_SlotsInited = true;
			int slotsLength = Instance.SlotsLength;
			_SlotsCache = new List<IFurnitureSlot>(slotsLength);
			for (int i = 0; i < slotsLength; i++)
			{
				_SlotsCache.Add(IFurnitureSlot.Create(Instance.Slots(i)));
			}
			return _SlotsCache;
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
			_FurnitureCameraCache = IFurnitureCamera.Create(Instance.FurnitureCamera);
			return _FurnitureCameraCache;
		}
	}

	public static FurnitureSlotComponent Create(IFurnitureSlotComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FurnitureSlotComponent
		{
			Instance = instance.Value
		};
	}
}
