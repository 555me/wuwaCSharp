using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpecialItemProjectileTriggerConfig : ITeleCtrlTriggerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpecialItemProjectileTriggerConfig Instance;

	private INotMatchedDestroyConfig? _NotMatchedDestroyConfigCache;

	private bool _NotMatchedDestroyConfigInited;

	public override ETeleCtrlTriggerType Type => (ETeleCtrlTriggerType)Instance.Type;

	public virtual ESpecialItemProjectileType ProjectileType => (ESpecialItemProjectileType)Instance.ProjectileType;

	public virtual INotMatchedDestroyConfig? NotMatchedDestroyConfig
	{
		get
		{
			if (_NotMatchedDestroyConfigInited)
			{
				return _NotMatchedDestroyConfigCache;
			}
			_NotMatchedDestroyConfigInited = true;
			_NotMatchedDestroyConfigCache = INotMatchedDestroyConfig.Create(Instance.NotMatchedDestroyConfig);
			return _NotMatchedDestroyConfigCache;
		}
	}

	public static ISpecialItemProjectileTriggerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpecialItemProjectileTriggerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialItemProjectileTriggerConfig
		{
			Instance = instance.Value
		};
	}
}
