using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AnimalComponent : IComponentBase
{
	private IAnimalComponent Instance;

	private List<string>? _InitGameplayTagsCache;

	private bool _InitGameplayTagsInited;

	private ICollectAnimalConfig? _SpecialAnimalConfigCache;

	private bool _SpecialAnimalConfigInited;

	private List<IAnimalEmotionBubbleEntry>? _EmotionBubbleMapCache;

	private bool _EmotionBubbleMapInited;

	private List<EExtraMovementAbility>? _ExtraMovementAbilitiesCache;

	private bool _ExtraMovementAbilitiesInited;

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

	public virtual bool IsStare => Instance.IsStare;

	public virtual List<string>? InitGameplayTags
	{
		get
		{
			if (_InitGameplayTagsInited)
			{
				return _InitGameplayTagsCache;
			}
			_InitGameplayTagsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int initGameplayTagsLength = Instance.InitGameplayTagsLength;
			_InitGameplayTagsCache = new List<string>(initGameplayTagsLength);
			for (int i = 0; i < initGameplayTagsLength; i++)
			{
				_InitGameplayTagsCache.Add(Instance.InitGameplayTags(i));
			}
			return _InitGameplayTagsCache;
		}
	}

	public virtual int? AnimalAttackRange
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.AnimalAttackRange;
		}
	}

	public virtual int? MoveRange
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.MoveRange;
		}
	}

	public virtual bool? UseRangeComponentAsMoveRange
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.UseRangeComponentAsMoveRange;
		}
	}

	public virtual bool? CanKillSelf
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.CanKillSelf;
		}
	}

	public virtual bool? PlayDeathAnimOnDestroy
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.PlayDeathAnimOnDestroy;
		}
	}

	public virtual ICollectAnimalConfig? SpecialAnimalConfig
	{
		get
		{
			if (_SpecialAnimalConfigInited)
			{
				return _SpecialAnimalConfigCache;
			}
			_SpecialAnimalConfigInited = true;
			_SpecialAnimalConfigCache = ICollectAnimalConfig.Create(Instance.SpecialAnimalConfig);
			return _SpecialAnimalConfigCache;
		}
	}

	public virtual List<IAnimalEmotionBubbleEntry>? EmotionBubbleMap
	{
		get
		{
			if (_EmotionBubbleMapInited)
			{
				return _EmotionBubbleMapCache;
			}
			_EmotionBubbleMapInited = true;
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			int emotionBubbleMapLength = Instance.EmotionBubbleMapLength;
			_EmotionBubbleMapCache = new List<IAnimalEmotionBubbleEntry>(emotionBubbleMapLength);
			for (int i = 0; i < emotionBubbleMapLength; i++)
			{
				_EmotionBubbleMapCache.Add(IAnimalEmotionBubbleEntry.Create(Instance.EmotionBubbleMap(i)));
			}
			return _EmotionBubbleMapCache;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (_ExtraMovementAbilitiesInited)
			{
				return _ExtraMovementAbilitiesCache;
			}
			_ExtraMovementAbilitiesInited = true;
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			int extraMovementAbilitiesLength = Instance.ExtraMovementAbilitiesLength;
			_ExtraMovementAbilitiesCache = new List<EExtraMovementAbility>(extraMovementAbilitiesLength);
			for (int i = 0; i < extraMovementAbilitiesLength; i++)
			{
				_ExtraMovementAbilitiesCache.Add((EExtraMovementAbility)Instance.ExtraMovementAbilities(i));
			}
			return _ExtraMovementAbilitiesCache;
		}
	}

	public static AnimalComponent Create(IAnimalComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AnimalComponent
		{
			Instance = instance.Value
		};
	}
}
