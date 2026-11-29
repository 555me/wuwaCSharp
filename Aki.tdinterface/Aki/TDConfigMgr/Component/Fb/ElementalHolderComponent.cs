using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ElementalHolderComponent : IComponentBase
{
	private IElementalHolderComponent Instance;

	private IElementalAbilityConfig? _AbilityConfigCache;

	private bool _AbilityConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IElementalAbilityConfig AbilityConfig
	{
		get
		{
			if (_AbilityConfigInited)
			{
				return _AbilityConfigCache;
			}
			_AbilityConfigInited = true;
			_AbilityConfigCache = IElementalAbilityConfig.Create(Instance.AbilityConfig);
			return _AbilityConfigCache;
		}
	}

	public static ElementalHolderComponent Create(IElementalHolderComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ElementalHolderComponent
		{
			Instance = instance.Value
		};
	}
}
