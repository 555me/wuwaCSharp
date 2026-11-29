using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetCameraAnim : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetCameraAnim? FbInstance;

	protected SetCameraAnim_SetValue? PocoInterface;

	public virtual string CameraAnimDataAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraAnimDataAsset;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CameraAnimDataAsset;
		}
		set
		{
			GetOrCreatePoco().CameraAnimDataAsset = value;
		}
	}

	public virtual float Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	public virtual bool? UseNoise
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseNoise;
			}
			return PocoInterface?.UseNoise;
		}
		set
		{
			GetOrCreatePoco().UseNoise = value;
		}
	}

	private SetCameraAnim_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetCameraAnim 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetCameraAnim_SetValue());
	}

	public static SetCameraAnim Create(Aki.TDConfigMgr.Action.Fb.SetCameraAnim? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetCameraAnim
		{
			FbInstance = instance
		};
	}

	public static SetCameraAnim CreateFromSetValue(SetCameraAnim_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetCameraAnim
		{
			PocoInterface = value
		};
	}

	public SetCameraAnim_SetValue ToSetValue()
	{
		return new SetCameraAnim_SetValue
		{
			CameraAnimDataAsset = CameraAnimDataAsset,
			Speed = Speed,
			UseNoise = UseNoise
		};
	}
}
