using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TaggedActorTarget : ITakePhoto2Target
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TaggedActorTarget Instance;

	private ITakePhoto2TargetCameraDistanceCondition? _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private ITakePhoto2TargetPosByRangeCondition? _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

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

	public virtual string Tag => Instance.Tag;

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

	public virtual int TargetSatisfiedCount => Instance.TargetSatisfiedCount;

	public static ITakePhoto2TaggedActorTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TaggedActorTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TaggedActorTarget
		{
			Instance = instance.Value
		};
	}
}
