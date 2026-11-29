using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2EntityTarget : ITakePhoto2Target
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2EntityTarget Instance;

	private ITakePhoto2TargetCameraDistanceCondition? _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private ITakePhoto2TargetPosByRangeCondition? _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

	private ITakePhoto2TargetPlayMontageCondition? _TargetPlayMontageConditionCache;

	private bool _TargetPlayMontageConditionInited;

	private ITakePhoto2TargetAnsTagCondition? _TargetAnsTagConditionCache;

	private bool _TargetAnsTagConditionInited;

	private ITakePhoto2TargetPartCondition? _TargetPartConditionCache;

	private bool _TargetPartConditionInited;

	public override ETakePhoto2TargetType Type => (ETakePhoto2TargetType)Instance.Type;

	public override bool? IsOptionalTarget
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOptionalTarget;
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
			_TargetCameraDistanceConditionCache = ITakePhoto2TargetCameraDistanceCondition.Create(Instance.TargetCameraDistanceCondition);
			return _TargetCameraDistanceConditionCache;
		}
	}

	public virtual int EntityId => Instance.EntityId;

	public virtual ITakePhoto2TargetPosByRangeCondition? TargetPosCondition
	{
		get
		{
			if (_TargetPosConditionInited)
			{
				return _TargetPosConditionCache;
			}
			_TargetPosConditionInited = true;
			_TargetPosConditionCache = ITakePhoto2TargetPosByRangeCondition.Create(Instance.TargetPosCondition);
			return _TargetPosConditionCache;
		}
	}

	public virtual ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition
	{
		get
		{
			if (_TargetPlayMontageConditionInited)
			{
				return _TargetPlayMontageConditionCache;
			}
			_TargetPlayMontageConditionInited = true;
			_TargetPlayMontageConditionCache = ITakePhoto2TargetPlayMontageCondition.Create(Instance.TargetPlayMontageCondition);
			return _TargetPlayMontageConditionCache;
		}
	}

	public virtual ITakePhoto2TargetAnsTagCondition? TargetAnsTagCondition
	{
		get
		{
			if (_TargetAnsTagConditionInited)
			{
				return _TargetAnsTagConditionCache;
			}
			_TargetAnsTagConditionInited = true;
			_TargetAnsTagConditionCache = ITakePhoto2TargetAnsTagCondition.Create(Instance.TargetAnsTagCondition);
			return _TargetAnsTagConditionCache;
		}
	}

	public virtual ITakePhoto2TargetPartCondition? TargetPartCondition
	{
		get
		{
			if (_TargetPartConditionInited)
			{
				return _TargetPartConditionCache;
			}
			_TargetPartConditionInited = true;
			_TargetPartConditionCache = ITakePhoto2TargetPartCondition.Create(Instance.TargetPartCondition);
			return _TargetPartConditionCache;
		}
	}

	public static ITakePhoto2EntityTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2EntityTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2EntityTarget
		{
			Instance = instance.Value
		};
	}
}
