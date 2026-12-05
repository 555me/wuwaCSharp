using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TaggedActorTarget : ITakePhoto2Target
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TaggedActorTarget? FbInstance;

	protected new ITakePhoto2TaggedActorTarget_SetValue? PocoInterface;

	private ITakePhoto2TargetCameraDistanceCondition _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private ITakePhoto2TargetPosByRangeCondition _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

	public override ETakePhoto2TargetType Type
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

	public override bool? IsOptionalTarget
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

	public override ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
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

	public virtual string Tag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Tag;
		}
		set
		{
			GetOrCreatePoco().Tag = value;
		}
	}

	public virtual ITakePhoto2TargetPosByRangeCondition? TargetPosCondition
	{
		get
		{
			if (_TargetPosConditionInited)
			{
				return _TargetPosConditionCache;
			}
			_TargetPosConditionInited = true;
			if (FbInstance != null)
			{
				_TargetPosConditionCache = ITakePhoto2TargetPosByRangeCondition.Create(FbInstance.TargetPosCondition);
			}
			else
			{
				_TargetPosConditionCache = PocoInterface?.TargetPosCondition;
			}
			return _TargetPosConditionCache;
		}
		set
		{
			GetOrCreatePoco().TargetPosCondition = value;
			_TargetPosConditionInited = false;
		}
	}

	public virtual int TargetSatisfiedCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetSatisfiedCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetSatisfiedCount;
		}
		set
		{
			GetOrCreatePoco().TargetSatisfiedCount = value;
		}
	}

	private ITakePhoto2TaggedActorTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2TaggedActorTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TaggedActorTarget_SetValue());
	}

	public static ITakePhoto2TaggedActorTarget Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TaggedActorTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TaggedActorTarget
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TaggedActorTarget CreateFromSetValue(ITakePhoto2TaggedActorTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TaggedActorTarget
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2TaggedActorTarget_SetValue ToSetValue()
	{
		return new ITakePhoto2TaggedActorTarget_SetValue
		{
			Type = Type,
			IsOptionalTarget = IsOptionalTarget,
			TargetCameraDistanceCondition = TargetCameraDistanceCondition,
			Tag = Tag,
			TargetPosCondition = TargetPosCondition,
			TargetSatisfiedCount = TargetSatisfiedCount
		};
	}
}
