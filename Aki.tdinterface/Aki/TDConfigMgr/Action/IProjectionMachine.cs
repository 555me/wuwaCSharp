using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IProjectionMachine : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IProjectionMachine? FbInstance;

	protected new IProjectionMachine_SetValue? PocoInterface;

	private IProjectionMachinePhotoFilter _PhotoFilterCache;

	private bool _PhotoFilterInited;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	public virtual string PhotoAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhotoAsset;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PhotoAsset;
		}
		set
		{
			GetOrCreatePoco().PhotoAsset = value;
		}
	}

	public virtual bool? HideFixedPhoto
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideFixedPhoto;
			}
			return PocoInterface?.HideFixedPhoto;
		}
		set
		{
			GetOrCreatePoco().HideFixedPhoto = value;
		}
	}

	public virtual IProjectionMachinePhotoFilter? PhotoFilter
	{
		get
		{
			if (_PhotoFilterInited)
			{
				return _PhotoFilterCache;
			}
			_PhotoFilterInited = true;
			if (FbInstance != null)
			{
				_PhotoFilterCache = IProjectionMachinePhotoFilter.Create(FbInstance.PhotoFilter);
			}
			else
			{
				_PhotoFilterCache = PocoInterface?.PhotoFilter;
			}
			return _PhotoFilterCache;
		}
		set
		{
			GetOrCreatePoco().PhotoFilter = value;
			_PhotoFilterInited = false;
		}
	}

	private IProjectionMachine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProjectionMachine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProjectionMachine_SetValue());
	}

	public static IProjectionMachine Create(Aki.TDConfigMgr.Action.Fb.IProjectionMachine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProjectionMachine
		{
			FbInstance = instance
		};
	}

	public static IProjectionMachine CreateFromSetValue(IProjectionMachine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProjectionMachine
		{
			PocoInterface = value
		};
	}

	public new IProjectionMachine_SetValue ToSetValue()
	{
		return new IProjectionMachine_SetValue
		{
			Type = Type,
			ItemId = ItemId,
			PhotoAsset = PhotoAsset,
			HideFixedPhoto = HideFixedPhoto,
			PhotoFilter = PhotoFilter
		};
	}
}
