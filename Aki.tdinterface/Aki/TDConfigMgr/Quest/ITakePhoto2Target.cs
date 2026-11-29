using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2Target
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2Target? FbInstance;

	protected ITakePhoto2Target_SetValue? PocoInterface;

	private ITakePhoto2TargetCameraDistanceCondition _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	public virtual ETakePhoto2TargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETakePhoto2TargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? IsOptionalTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOptionalTarget;
			}
			return PocoInterface?.IsOptionalTarget;
		}
		set
		{
			GetOrCreatePoco().IsOptionalTarget = value;
		}
	}

	public virtual ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
	{
		get
		{
			if (_TargetCameraDistanceConditionInited)
			{
				return _TargetCameraDistanceConditionCache;
			}
			_TargetCameraDistanceConditionInited = true;
			if (FbInstance != null)
			{
				_TargetCameraDistanceConditionCache = ITakePhoto2TargetCameraDistanceCondition.Create(FbInstance.TargetCameraDistanceCondition);
			}
			else
			{
				_TargetCameraDistanceConditionCache = PocoInterface?.TargetCameraDistanceCondition;
			}
			return _TargetCameraDistanceConditionCache;
		}
		set
		{
			GetOrCreatePoco().TargetCameraDistanceCondition = value;
			_TargetCameraDistanceConditionInited = false;
		}
	}

	private ITakePhoto2Target_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2Target 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2Target_SetValue());
	}

	public static ITakePhoto2Target Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2Target? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2Target
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2Target CreateFromSetValue(ITakePhoto2Target_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2Target
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2Target_SetValue ToSetValue()
	{
		return new ITakePhoto2Target_SetValue
		{
			Type = Type,
			IsOptionalTarget = IsOptionalTarget,
			TargetCameraDistanceCondition = TargetCameraDistanceCondition
		};
	}
}
