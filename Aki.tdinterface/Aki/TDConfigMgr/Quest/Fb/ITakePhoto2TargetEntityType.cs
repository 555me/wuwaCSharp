using Aki.TDConfigMgr.Component.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TargetEntityType : ITakePhoto2Target
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetEntityType Instance;

	private ITakePhoto2TargetCameraDistanceCondition? _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private IEntityCategory? _EntityCategoryCache;

	private bool _EntityCategoryInited;

	private ITakePhoto2TargetPosByRangeCondition? _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

	private ITakePhoto2TargetPlayMontageCondition? _TargetPlayMontageConditionCache;

	private bool _TargetPlayMontageConditionInited;

	private ITakePhoto2TargetAnsTagCondition? _TargetAnsTagConditionCache;

	private bool _TargetAnsTagConditionInited;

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

	public virtual IEntityCategory EntityCategory
	{
		get
		{
			if (_EntityCategoryInited)
			{
				return _EntityCategoryCache;
			}
			_EntityCategoryInited = true;
			_EntityCategoryCache = IEntityCategory.Create(Instance.EntityCategory);
			return _EntityCategoryCache;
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

	public virtual int TargetSatisfiedCount => Instance.TargetSatisfiedCount;

	public static ITakePhoto2TargetEntityType Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetEntityType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TargetEntityType
		{
			Instance = instance.Value
		};
	}
}
