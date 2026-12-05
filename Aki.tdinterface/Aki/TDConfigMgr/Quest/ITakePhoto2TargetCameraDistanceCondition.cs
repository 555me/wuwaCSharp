using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetCameraDistanceCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetCameraDistanceCondition? FbInstance;

	protected ITakePhoto2TargetCameraDistanceCondition_SetValue? PocoInterface;

	public virtual int MaxDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxDistance;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxDistance;
		}
		set
		{
			GetOrCreatePoco().MaxDistance = value;
		}
	}

	private ITakePhoto2TargetCameraDistanceCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2TargetCameraDistanceCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TargetCameraDistanceCondition_SetValue());
	}

	public static ITakePhoto2TargetCameraDistanceCondition Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetCameraDistanceCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TargetCameraDistanceCondition
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TargetCameraDistanceCondition CreateFromSetValue(ITakePhoto2TargetCameraDistanceCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TargetCameraDistanceCondition
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2TargetCameraDistanceCondition_SetValue ToSetValue()
	{
		return new ITakePhoto2TargetCameraDistanceCondition_SetValue
		{
			MaxDistance = MaxDistance
		};
	}
}
