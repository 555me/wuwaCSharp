using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2EntityTarget : ITakePhoto2Target
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITakePhoto2EntityTarget? FbInstance;

	protected new ITakePhoto2EntityTarget_SetValue? PocoInterface;

	private ITakePhoto2TargetCameraDistanceCondition _TargetCameraDistanceConditionCache;

	private bool _TargetCameraDistanceConditionInited;

	private ITakePhoto2TargetPosByRangeCondition _TargetPosConditionCache;

	private bool _TargetPosConditionInited;

	private ITakePhoto2TargetPlayMontageCondition _TargetPlayMontageConditionCache;

	private bool _TargetPlayMontageConditionInited;

	private ITakePhoto2TargetAnsTagCondition _TargetAnsTagConditionCache;

	private bool _TargetAnsTagConditionInited;

	private ITakePhoto2TargetPartCondition _TargetPartConditionCache;

	private bool _TargetPartConditionInited;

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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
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

	public virtual ITakePhoto2TargetPartCondition? TargetPartCondition
	{
		get
		{
			if (_TargetPartConditionInited)
			{
				return _TargetPartConditionCache;
			}
			_TargetPartConditionInited = true;
			if (FbInstance != null)
			{
				_TargetPartConditionCache = ITakePhoto2TargetPartCondition.Create(FbInstance.TargetPartCondition);
			}
			else
			{
				_TargetPartConditionCache = PocoInterface?.TargetPartCondition;
			}
			return _TargetPartConditionCache;
		}
		set
		{
			GetOrCreatePoco().TargetPartCondition = value;
			_TargetPartConditionInited = false;
		}
	}

	private ITakePhoto2EntityTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2EntityTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2EntityTarget_SetValue());
	}

	public static ITakePhoto2EntityTarget Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2EntityTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2EntityTarget
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2EntityTarget CreateFromSetValue(ITakePhoto2EntityTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2EntityTarget
		{
			PocoInterface = value
		};
	}

	public new ITakePhoto2EntityTarget_SetValue ToSetValue()
	{
		return new ITakePhoto2EntityTarget_SetValue
		{
			Type = Type,
			IsOptionalTarget = IsOptionalTarget,
			TargetCameraDistanceCondition = TargetCameraDistanceCondition,
			EntityId = EntityId,
			TargetPosCondition = TargetPosCondition,
			TargetPlayMontageCondition = TargetPlayMontageCondition,
			TargetAnsTagCondition = TargetAnsTagCondition,
			TargetPartCondition = TargetPartCondition
		};
	}
}
