using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class HotKeyUtilConfig : IStaticVariableResetter
{
	public static Dictionary<EHotKeyCacheKey, Type>? _cacheKey2CompMap;

	public static Dictionary<EHotKeyCacheKey, Type> CacheKey2CompMap => _cacheKey2CompMap;

	static HotKeyUtilConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_cacheKey2CompMap = new Dictionary<EHotKeyCacheKey, Type>
		{
			{
				EHotKeyCacheKey.RewardTakeDataCallback,
				typeof(RewardTakeComponent)
			},
			{
				EHotKeyCacheKey.PhonePetInteractCallback,
				typeof(PhonePetInteractComponent)
			},
			{
				EHotKeyCacheKey.FreeDrag2D,
				typeof(FreeDrag2DComponent)
			},
			{
				EHotKeyCacheKey.RouletteNavigationCallback,
				typeof(RouletteNavigationComponent)
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_cacheKey2CompMap = null;
	}
}
