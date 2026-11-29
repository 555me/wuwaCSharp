using System;
using Aki.TDConfigMgr.Component;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetEntityType : ITakePhoto2Target
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetEntityType? FbInstance;

	protected new ITakePhoto2TargetEntityType_SetValue? PocoInterface;

	private ITakePhoto2TargetCameraDistanceCondition _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private IEntityCategory _EntityCategoryCache;

	private bool _EntityCategoryInited;

	private ITakePhoto2TargetPosByRangeCondition _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

	private ITakePhoto2TargetPlayMontageCondition _TargetPlayMontageConditionCache;

	private bool _TargetPlayMontageConditionInited;

	private ITakePhoto2TargetAnsTagCondition _TargetAnsTagConditionCache;

	private bool _TargetAnsTagConditionInited;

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

	public virtual IEntityCategory EntityCategory
	{
		get
		{
			if (_EntityCategoryInited)
			{
				return _EntityCategoryCache;
			}
			_EntityCategoryInited = true;
			if (FbInstance != null)
			{
				_EntityCategoryCache = IEntityCategory.Create(FbInstance.EntityCategory);
			}
			else
			{
				_EntityCategoryCache = PocoInterface?.EntityCategory;
			}
			return _EntityCategoryCache;
		}
		set
		{
			GetOrCreatePoco().EntityCategory = value;
			_EntityCategoryInited = false;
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

	public virtual ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition
	{
		get
		{
			if (_TargetPlayMontageConditionInited)
			{
				return _TargetPlayMontageConditionCache;
			}
			_TargetPlayMontageConditionInited = true;
			if (FbInstance != null)
			{
				_TargetPlayMontageConditionCache = ITakePhoto2TargetPlayMontageCondition.Create(FbInstance.TargetPlayMontageCondition);
			}
			else
			{
				_TargetPlayMontageConditionCache = PocoInterface?.TargetPlayMontageCondition;
			}
			return _TargetPlayMontageConditionCache;
		}
		set
		{
			GetOrCreatePoco().TargetPlayMontageCondition = value;
			_TargetPlayMontageConditionInited = false;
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
			if (FbInstance != null)
			{
				_TargetAnsTagConditionCache = ITakePhoto2TargetAnsTagCondition.Create(FbInstance.TargetAnsTagCondition);
			}
			else
			{
				_TargetAnsTagConditionCache = PocoInterface?.TargetAnsTagCondition;
			}
			return _TargetAnsTagConditionCache;
		}
		set
		{
			GetOrCreatePoco().TargetAnsTagCondition = value;
			_TargetAnsTagConditionInited = false;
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

	private ITakePhoto2TargetEntityType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2TargetEntityType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2TargetEntityType_SetValue());
	}

	public static ITakePhoto2TargetEntityType Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2TargetEntityType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2TargetEntityType
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2TargetEntityType CreateFromSetValue(ITakePhoto2TargetEntityType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2TargetEntityType
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2TargetEntityType_SetValue ToSetValue()
	{
		return new ITakePhoto2TargetEntityType_SetValue
		{
			Type = Type,
			IsOptionalTarget = IsOptionalTarget,
			TargetCameraDistanceCondition = TargetCameraDistanceCondition,
			EntityCategory = EntityCategory,
			TargetPosCondition = TargetPosCondition,
			TargetPlayMontageCondition = TargetPlayMontageCondition,
			TargetAnsTagCondition = TargetAnsTagCondition,
			TargetSatisfiedCount = TargetSatisfiedCount
		};
	}
}
