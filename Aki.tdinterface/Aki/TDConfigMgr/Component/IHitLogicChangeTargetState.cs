using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeTargetState : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeTargetState? FbInstance;

	protected new IHitLogicChangeTargetState_SetValue? PocoInterface;

	private List<IConditionHitConfigWithBullet> _TargetBulletHitConfigsCache;

	private bool _TargetBulletHitConfigsInited;

	private List<IConditionHitConfig> _OtherBulletsHitConfigCache;

	private bool _OtherBulletsHitConfigInited;

	public override EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IConditionHitConfigWithBullet> TargetBulletHitConfigs
	{
		get
		{
			if (_TargetBulletHitConfigsInited)
			{
				return _TargetBulletHitConfigsCache;
			}
			_TargetBulletHitConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionHitConfigWithBullet> targetBulletHitConfigs = FbInstance.TargetBulletHitConfigs;
				if (targetBulletHitConfigs != null)
				{
					_TargetBulletHitConfigsCache = new List<IConditionHitConfigWithBullet>(targetBulletHitConfigs.Count);
					for (int i = 0; i < targetBulletHitConfigs.Count; i++)
					{
						_TargetBulletHitConfigsCache.Add(IConditionHitConfigWithBullet.Create(targetBulletHitConfigs[i]));
					}
				}
			}
			else
			{
				_TargetBulletHitConfigsCache = PocoInterface?.TargetBulletHitConfigs;
			}
			return _TargetBulletHitConfigsCache;
		}
		set
		{
			GetOrCreatePoco().TargetBulletHitConfigs = value;
			_TargetBulletHitConfigsInited = false;
		}
	}

	public virtual List<IConditionHitConfig> OtherBulletsHitConfig
	{
		get
		{
			if (_OtherBulletsHitConfigInited)
			{
				return _OtherBulletsHitConfigCache;
			}
			_OtherBulletsHitConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionHitConfig> otherBulletsHitConfig = FbInstance.OtherBulletsHitConfig;
				if (otherBulletsHitConfig != null)
				{
					_OtherBulletsHitConfigCache = new List<IConditionHitConfig>(otherBulletsHitConfig.Count);
					for (int i = 0; i < otherBulletsHitConfig.Count; i++)
					{
						_OtherBulletsHitConfigCache.Add(IConditionHitConfig.Create(otherBulletsHitConfig[i]));
					}
				}
			}
			else
			{
				_OtherBulletsHitConfigCache = PocoInterface?.OtherBulletsHitConfig;
			}
			return _OtherBulletsHitConfigCache;
		}
		set
		{
			GetOrCreatePoco().OtherBulletsHitConfig = value;
			_OtherBulletsHitConfigInited = false;
		}
	}

	private IHitLogicChangeTargetState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeTargetState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeTargetState_SetValue());
	}

	public static IHitLogicChangeTargetState Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeTargetState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeTargetState
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeTargetState CreateFromSetValue(IHitLogicChangeTargetState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeTargetState
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeTargetState_SetValue ToSetValue()
	{
		return new IHitLogicChangeTargetState_SetValue
		{
			Type = Type,
			TargetBulletHitConfigs = TargetBulletHitConfigs,
			OtherBulletsHitConfig = OtherBulletsHitConfig
		};
	}
}
