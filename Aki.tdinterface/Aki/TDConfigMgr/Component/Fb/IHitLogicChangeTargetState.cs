using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeTargetState : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeTargetState Instance;

	private List<IConditionHitConfigWithBullet> _TargetBulletHitConfigsCache;

	private bool _TargetBulletHitConfigsInited;

	private List<IConditionHitConfig> _OtherBulletsHitConfigCache;

	private bool _OtherBulletsHitConfigInited;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public virtual List<IConditionHitConfigWithBullet> TargetBulletHitConfigs
	{
		get
		{
			if (_TargetBulletHitConfigsInited)
			{
				return _TargetBulletHitConfigsCache;
			}
			_TargetBulletHitConfigsInited = true;
			int targetBulletHitConfigsLength = Instance.TargetBulletHitConfigsLength;
			_TargetBulletHitConfigsCache = new List<IConditionHitConfigWithBullet>(targetBulletHitConfigsLength);
			for (int i = 0; i < targetBulletHitConfigsLength; i++)
			{
				_TargetBulletHitConfigsCache.Add(IConditionHitConfigWithBullet.Create(Instance.TargetBulletHitConfigs(i)));
			}
			return _TargetBulletHitConfigsCache;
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
			int otherBulletsHitConfigLength = Instance.OtherBulletsHitConfigLength;
			_OtherBulletsHitConfigCache = new List<IConditionHitConfig>(otherBulletsHitConfigLength);
			for (int i = 0; i < otherBulletsHitConfigLength; i++)
			{
				_OtherBulletsHitConfigCache.Add(IConditionHitConfig.Create(Instance.OtherBulletsHitConfig(i)));
			}
			return _OtherBulletsHitConfigCache;
		}
	}

	public static IHitLogicChangeTargetState Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeTargetState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeTargetState
		{
			Instance = instance.Value
		};
	}
}
