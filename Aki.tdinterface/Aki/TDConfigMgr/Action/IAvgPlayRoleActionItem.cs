using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAvgPlayRoleActionItem
{
	protected Aki.TDConfigMgr.Action.Fb.IAvgPlayRoleActionItem? FbInstance;

	protected IAvgPlayRoleActionItem_SetValue? PocoInterface;

	public virtual EAvgPlayRoleActionType ActionType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionType;
			}
			if (PocoInterface == null)
			{
				return EAvgPlayRoleActionType.Enter;
			}
			return PocoInterface.ActionType;
		}
		set
		{
			GetOrCreatePoco().ActionType = value;
		}
	}

	public virtual int RoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RoleId;
		}
		set
		{
			GetOrCreatePoco().RoleId = value;
		}
	}

	public virtual EAvgRolePosition? PositionConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionConfig;
			}
			return PocoInterface?.PositionConfig;
		}
		set
		{
			GetOrCreatePoco().PositionConfig = value;
		}
	}

	public virtual EAvgRoleAnimationType AnimationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimationType;
			}
			if (PocoInterface == null)
			{
				return EAvgRoleAnimationType.Idle;
			}
			return PocoInterface.AnimationType;
		}
		set
		{
			GetOrCreatePoco().AnimationType = value;
		}
	}

	public virtual bool? IsAnimationLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAnimationLoop;
			}
			return PocoInterface?.IsAnimationLoop;
		}
		set
		{
			GetOrCreatePoco().IsAnimationLoop = value;
		}
	}

	public virtual EAvgVisualEffect? VisualEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisualEffect;
			}
			return PocoInterface?.VisualEffect;
		}
		set
		{
			GetOrCreatePoco().VisualEffect = value;
		}
	}

	private IAvgPlayRoleActionItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAvgPlayRoleActionItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAvgPlayRoleActionItem_SetValue());
	}

	public static IAvgPlayRoleActionItem Create(Aki.TDConfigMgr.Action.Fb.IAvgPlayRoleActionItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAvgPlayRoleActionItem
		{
			FbInstance = instance
		};
	}

	public static IAvgPlayRoleActionItem CreateFromSetValue(IAvgPlayRoleActionItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAvgPlayRoleActionItem
		{
			PocoInterface = value
		};
	}

	public IAvgPlayRoleActionItem_SetValue ToSetValue()
	{
		return new IAvgPlayRoleActionItem_SetValue
		{
			ActionType = ActionType,
			RoleId = RoleId,
			PositionConfig = PositionConfig,
			AnimationType = AnimationType,
			IsAnimationLoop = IsAnimationLoop,
			VisualEffect = VisualEffect
		};
	}
}
