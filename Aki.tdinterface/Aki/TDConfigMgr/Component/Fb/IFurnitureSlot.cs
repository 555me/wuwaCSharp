using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFurnitureSlot
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFurnitureSlot Instance;

	private IFurnitureCamera? _SlotCameraCache;

	private bool _SlotCameraInited;

	private ISlotShape? _SlotShapeCache;

	private bool _SlotShapeInited;

	private List<int>? _ExcludedFurnitureIdsCache;

	private bool _ExcludedFurnitureIdsInited;

	public virtual IFurnitureCamera? SlotCamera
	{
		get
		{
			if (_SlotCameraInited)
			{
				return _SlotCameraCache;
			}
			_SlotCameraInited = true;
			_SlotCameraCache = IFurnitureCamera.Create(Instance.SlotCamera);
			return _SlotCameraCache;
		}
	}

	public virtual ISlotShape SlotShape
	{
		get
		{
			if (_SlotShapeInited)
			{
				return _SlotShapeCache;
			}
			_SlotShapeInited = true;
			_SlotShapeCache = ISlotShape.Create(Instance.SlotShape);
			return _SlotShapeCache;
		}
	}

	public virtual int FurnitureTag => Instance.FurnitureTag;

	public virtual List<int>? ExcludedFurnitureIds
	{
		get
		{
			if (_ExcludedFurnitureIdsInited)
			{
				return _ExcludedFurnitureIdsCache;
			}
			_ExcludedFurnitureIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int excludedFurnitureIdsLength = Instance.ExcludedFurnitureIdsLength;
			_ExcludedFurnitureIdsCache = new List<int>(excludedFurnitureIdsLength);
			for (int i = 0; i < excludedFurnitureIdsLength; i++)
			{
				_ExcludedFurnitureIdsCache.Add(Instance.ExcludedFurnitureIds(i));
			}
			return _ExcludedFurnitureIdsCache;
		}
	}

	public virtual int? EdPreviewFurnitureId => null;

	public static IFurnitureSlot Create(Aki.UniverseEditor.Interface.Fbs.Component.IFurnitureSlot? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFurnitureSlot
		{
			Instance = instance.Value
		};
	}
}
