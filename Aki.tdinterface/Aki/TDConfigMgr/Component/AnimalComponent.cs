using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AnimalComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AnimalComponent? FbInstance;

	protected new AnimalComponent_SetValue? PocoInterface;

	private ICollectAnimalConfig _SpecialAnimalConfigCache;

	private bool _SpecialAnimalConfigInited;

	private List<IAnimalEmotionBubbleEntry>? _EmotionBubbleMapCache;

	private bool _EmotionBubbleMapInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual bool IsStare
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsStare;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsStare;
		}
		set
		{
			GetOrCreatePoco().IsStare = value;
		}
	}

	public virtual List<string>? InitGameplayTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitGameplayTags;
			}
			return PocoInterface?.InitGameplayTags;
		}
		set
		{
			GetOrCreatePoco().InitGameplayTags = value;
		}
	}

	public virtual int? AnimalAttackRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimalAttackRange;
			}
			return PocoInterface?.AnimalAttackRange;
		}
		set
		{
			GetOrCreatePoco().AnimalAttackRange = value;
		}
	}

	public virtual int? MoveRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveRange;
			}
			return PocoInterface?.MoveRange;
		}
		set
		{
			GetOrCreatePoco().MoveRange = value;
		}
	}

	public virtual bool? UseRangeComponentAsMoveRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseRangeComponentAsMoveRange;
			}
			return PocoInterface?.UseRangeComponentAsMoveRange;
		}
		set
		{
			GetOrCreatePoco().UseRangeComponentAsMoveRange = value;
		}
	}

	public virtual bool? CanKillSelf
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanKillSelf;
			}
			return PocoInterface?.CanKillSelf;
		}
		set
		{
			GetOrCreatePoco().CanKillSelf = value;
		}
	}

	public virtual bool? PlayDeathAnimOnDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayDeathAnimOnDestroy;
			}
			return PocoInterface?.PlayDeathAnimOnDestroy;
		}
		set
		{
			GetOrCreatePoco().PlayDeathAnimOnDestroy = value;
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
			if (FbInstance != null)
			{
				_SpecialAnimalConfigCache = ICollectAnimalConfig.Create(FbInstance.SpecialAnimalConfig);
			}
			else
			{
				_SpecialAnimalConfigCache = PocoInterface?.SpecialAnimalConfig;
			}
			return _SpecialAnimalConfigCache;
		}
		set
		{
			GetOrCreatePoco().SpecialAnimalConfig = value;
			_SpecialAnimalConfigInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IAnimalEmotionBubbleEntry> emotionBubbleMap = FbInstance.EmotionBubbleMap;
				if (emotionBubbleMap != null)
				{
					_EmotionBubbleMapCache = new List<IAnimalEmotionBubbleEntry>(emotionBubbleMap.Count);
					for (int i = 0; i < emotionBubbleMap.Count; i++)
					{
						_EmotionBubbleMapCache.Add(IAnimalEmotionBubbleEntry.Create(emotionBubbleMap[i]));
					}
				}
			}
			else
			{
				_EmotionBubbleMapCache = PocoInterface?.EmotionBubbleMap;
			}
			return _EmotionBubbleMapCache;
		}
		set
		{
			GetOrCreatePoco().EmotionBubbleMap = value;
			_EmotionBubbleMapInited = false;
		}
	}

	public virtual List<EExtraMovementAbility>? ExtraMovementAbilities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExtraMovementAbilities;
			}
			return PocoInterface?.ExtraMovementAbilities;
		}
		set
		{
			GetOrCreatePoco().ExtraMovementAbilities = value;
		}
	}

	private AnimalComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new AnimalComponent_SetValue());
	}

	public static AnimalComponent Create(Aki.TDConfigMgr.Component.Fb.AnimalComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AnimalComponent
		{
			FbInstance = instance
		};
	}

	public static AnimalComponent CreateFromSetValue(AnimalComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AnimalComponent
		{
			PocoInterface = value
		};
	}

	public new AnimalComponent_SetValue ToSetValue()
	{
		return new AnimalComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			IsStare = IsStare,
			InitGameplayTags = InitGameplayTags,
			AnimalAttackRange = AnimalAttackRange,
			MoveRange = MoveRange,
			UseRangeComponentAsMoveRange = UseRangeComponentAsMoveRange,
			CanKillSelf = CanKillSelf,
			PlayDeathAnimOnDestroy = PlayDeathAnimOnDestroy,
			SpecialAnimalConfig = SpecialAnimalConfig,
			EmotionBubbleMap = EmotionBubbleMap,
			ExtraMovementAbilities = ExtraMovementAbilities
		};
	}
}
