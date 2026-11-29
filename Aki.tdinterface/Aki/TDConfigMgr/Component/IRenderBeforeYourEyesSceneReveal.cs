using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderBeforeYourEyesSceneReveal : IRenderSpecifiedRangeType
{
	protected new Aki.TDConfigMgr.Component.Fb.IRenderBeforeYourEyesSceneReveal? FbInstance;

	protected new IRenderBeforeYourEyesSceneReveal_SetValue? PocoInterface;

	private List<IRenderStateRadiusConfig> _StateRadiusConfigsCache;

	private bool _StateRadiusConfigsInited;

	public override ERenderSpecifiedRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITargetEntityType CenterTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenterTarget;
			}
			return PocoInterface?.CenterTarget;
		}
		set
		{
			GetOrCreatePoco().CenterTarget = value;
		}
	}

	public virtual List<IRenderStateRadiusConfig> StateRadiusConfigs
	{
		get
		{
			if (_StateRadiusConfigsInited)
			{
				return _StateRadiusConfigsCache;
			}
			_StateRadiusConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IRenderStateRadiusConfig> stateRadiusConfigs = FbInstance.StateRadiusConfigs;
				if (stateRadiusConfigs != null)
				{
					_StateRadiusConfigsCache = new List<IRenderStateRadiusConfig>(stateRadiusConfigs.Count);
					for (int i = 0; i < stateRadiusConfigs.Count; i++)
					{
						_StateRadiusConfigsCache.Add(IRenderStateRadiusConfig.Create(stateRadiusConfigs[i]));
					}
				}
			}
			else
			{
				_StateRadiusConfigsCache = PocoInterface?.StateRadiusConfigs;
			}
			return _StateRadiusConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StateRadiusConfigs = value;
			_StateRadiusConfigsInited = false;
		}
	}

	private IRenderBeforeYourEyesSceneReveal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenderBeforeYourEyesSceneReveal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenderBeforeYourEyesSceneReveal_SetValue());
	}

	public static IRenderBeforeYourEyesSceneReveal Create(Aki.TDConfigMgr.Component.Fb.IRenderBeforeYourEyesSceneReveal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderBeforeYourEyesSceneReveal
		{
			FbInstance = instance
		};
	}

	public static IRenderBeforeYourEyesSceneReveal CreateFromSetValue(IRenderBeforeYourEyesSceneReveal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderBeforeYourEyesSceneReveal
		{
			PocoInterface = value
		};
	}

	public new IRenderBeforeYourEyesSceneReveal_SetValue ToSetValue()
	{
		return new IRenderBeforeYourEyesSceneReveal_SetValue
		{
			Type = Type,
			CenterTarget = CenterTarget,
			StateRadiusConfigs = StateRadiusConfigs
		};
	}
}
