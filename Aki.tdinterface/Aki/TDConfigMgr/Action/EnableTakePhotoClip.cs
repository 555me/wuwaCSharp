using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableTakePhotoClip : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableTakePhotoClip? FbInstance;

	protected EnableTakePhotoClip_SetValue? PocoInterface;

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	private EnableTakePhotoClip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableTakePhotoClip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableTakePhotoClip_SetValue());
	}

	public static EnableTakePhotoClip Create(Aki.TDConfigMgr.Action.Fb.EnableTakePhotoClip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableTakePhotoClip
		{
			FbInstance = instance
		};
	}

	public static EnableTakePhotoClip CreateFromSetValue(EnableTakePhotoClip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableTakePhotoClip
		{
			PocoInterface = value
		};
	}

	public EnableTakePhotoClip_SetValue ToSetValue()
	{
		return new EnableTakePhotoClip_SetValue
		{
			Enable = Enable
		};
	}
}
