using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFurnitureSlot
{
	protected Aki.TDConfigMgr.Component.Fb.IFurnitureSlot? FbInstance;

	protected IFurnitureSlot_SetValue? PocoInterface;

	private IFurnitureCamera _SlotCameraCache;

	private bool _SlotCameraInited;

	private ISlotShape _SlotShapeCache;

	private bool _SlotShapeInited;

	public virtual IFurnitureCamera? SlotCamera
	{
		get
		{
			if (_SlotCameraInited)
			{
				return _SlotCameraCache;
			}
			_SlotCameraInited = true;
			if (FbInstance != null)
			{
				_SlotCameraCache = IFurnitureCamera.Create(FbInstance.SlotCamera);
			}
			else
			{
				_SlotCameraCache = PocoInterface?.SlotCamera;
			}
			return _SlotCameraCache;
		}
		set
		{
			GetOrCreatePoco().SlotCamera = value;
			_SlotCameraInited = false;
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
			if (FbInstance != null)
			{
				_SlotShapeCache = ISlotShape.Create(FbInstance.SlotShape);
			}
			else
			{
				_SlotShapeCache = PocoInterface?.SlotShape;
			}
			return _SlotShapeCache;
		}
		set
		{
			GetOrCreatePoco().SlotShape = value;
			_SlotShapeInited = false;
		}
	}

	public virtual int FurnitureTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FurnitureTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FurnitureTag;
		}
		set
		{
			GetOrCreatePoco().FurnitureTag = value;
		}
	}

	public virtual List<int>? ExcludedFurnitureIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludedFurnitureIds;
			}
			return PocoInterface?.ExcludedFurnitureIds;
		}
		set
		{
			GetOrCreatePoco().ExcludedFurnitureIds = value;
		}
	}

	public virtual int? EdPreviewFurnitureId
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPreviewFurnitureId;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPreviewFurnitureId = value;
		}
	}

	private IFurnitureSlot_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFurnitureSlot 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFurnitureSlot_SetValue());
	}

	public static IFurnitureSlot Create(Aki.TDConfigMgr.Component.Fb.IFurnitureSlot? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFurnitureSlot
		{
			FbInstance = instance
		};
	}

	public static IFurnitureSlot CreateFromSetValue(IFurnitureSlot_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFurnitureSlot
		{
			PocoInterface = value
		};
	}

	public IFurnitureSlot_SetValue ToSetValue()
	{
		return new IFurnitureSlot_SetValue
		{
			SlotCamera = SlotCamera,
			SlotShape = SlotShape,
			FurnitureTag = FurnitureTag,
			ExcludedFurnitureIds = ExcludedFurnitureIds,
			EdPreviewFurnitureId = EdPreviewFurnitureId
		};
	}
}
