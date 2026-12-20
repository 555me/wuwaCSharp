using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAbilityTransferProducer : IAbilityTransferRoleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferProducer Instance;

	private IBlackRockGunGameplay? _GameplayCache;

	private bool _GameplayInited;

	public override EAbilityTransferRole Type => (EAbilityTransferRole)Instance.Type;

	public virtual IBlackRockGunGameplay Gameplay
	{
		get
		{
			if (_GameplayInited)
			{
				return _GameplayCache;
			}
			_GameplayInited = true;
			_GameplayCache = IBlackRockGunGameplay.Create(Instance.Gameplay);
			return _GameplayCache;
		}
	}

	public static IAbilityTransferProducer Create(Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferProducer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAbilityTransferProducer
		{
			Instance = instance.Value
		};
	}
}
