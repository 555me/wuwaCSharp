using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemAvgRoleConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkItemAvgRoleConfig? FbInstance;

	protected ITalkItemAvgRoleConfig_SetValue? PocoInterface;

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

	private ITalkItemAvgRoleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemAvgRoleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemAvgRoleConfig_SetValue());
	}

	public static ITalkItemAvgRoleConfig Create(Aki.TDConfigMgr.Action.Fb.ITalkItemAvgRoleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemAvgRoleConfig
		{
			FbInstance = instance
		};
	}

	public static ITalkItemAvgRoleConfig CreateFromSetValue(ITalkItemAvgRoleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemAvgRoleConfig
		{
			PocoInterface = value
		};
	}

	public ITalkItemAvgRoleConfig_SetValue ToSetValue()
	{
		return new ITalkItemAvgRoleConfig_SetValue
		{
			VisualEffect = VisualEffect,
			AnimationType = AnimationType,
			IsAnimationLoop = IsAnimationLoop
		};
	}
}
