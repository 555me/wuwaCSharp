using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;
using Aki.Game.LevelGamePlay.ConsciousnessManifest;
using Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;
using Aki.Game.LevelGamePlay.PathEffect;
using Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;
using Aki.Game.NewWorld.Player.Ability;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Jellyfish;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component.AiAlert;

namespace CSharpScript.Game.LevelEntityAbility;

public class LevelEntityAbilityCenter : Singleton
{
	private readonly Dictionary<ELevelEntityAbilityType, AbilityRegistration> Registrations = new Dictionary<ELevelEntityAbilityType, AbilityRegistration>();

	private readonly Dictionary<int, HashSet<ELevelEntityAbilityType>> BlockTagToAbilities = new Dictionary<int, HashSet<ELevelEntityAbilityType>>();

	private static LevelEntityAbilityCenter? _instance;

	public static LevelEntityAbilityCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LevelEntityAbilityCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		RegisterAllAbility();
	}

	public void Clear()
	{
		Registrations.Clear();
		BlockTagToAbilities.Clear();
	}

	private void RegisterAllAbility()
	{
		Register(ELevelEntityAbilityType.PlayerElementalField, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalFieldAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalFieldEffect, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalFieldEffectAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalFieldToggle, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalFieldToggleAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalDetectable, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalDetectableAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalReaction, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalReactionAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalFieldBlock, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalFieldBlockAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.PlayerElementalFieldRenderMask, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalFieldRenderMaskAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreDraw, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreDrawAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreHold, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreHoldAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreReturn, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreReturnAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreReset, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreResetAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreMatch, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreMatchAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreMismatch, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreMismatchAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerElementalCoreEffect, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerElementalCoreEffectAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickPhase = EAbilityTickPhase.AfterTick
		});
		Register(ELevelEntityAbilityType.PlayerSearchSceneInteractPoint, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSearchSceneInteractPointAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickOrder = 100
		});
		Register(ELevelEntityAbilityType.PlayerSceneInteractPointView, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSceneInteractPointViewAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickOrder = 300
		});
		Register(ELevelEntityAbilityType.PlayerSceneInteractTag, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSceneInteractTagAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickOrder = 210
		});
		Register(ELevelEntityAbilityType.PlayerSceneInteractPointState, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSceneInteractPointStateAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickOrder = 200
		});
		Register(ELevelEntityAbilityType.PlayerMechaRangedCollect, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerMechaRangedCollectAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true,
			TickOrder = 230
		});
		Register(ELevelEntityAbilityType.PlayerConditionalPerception, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerConditionalPerceptionAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.JellyfishChangeVisionBtnView, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new JellyfishChangeVisionBtnViewAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.JellyfishSenseDistanceBack, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new JellyfishSenseDistanceBackAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.JellyfishLightEmitting, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new JellyfishLightEmittingAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.JellyfishInteractMachine, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new JellyfishInteractMachineAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.JellyfishBarrierRipple, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new JellyfishBarrierRippleAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PathEffect, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PathEffectAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.SmartObjectAiAlertNotify, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new SmartObjectAiAlertNotifyAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerManifestStateGuard, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestStateGuardAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.PlayerManifestScanField, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestScanFieldAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 100
		});
		Register(ELevelEntityAbilityType.PlayerManifestBubbleColorConfig, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleColorConfigAbility(type, tickPhase, tickOrder, needTickActivate), null);
		(ELevelEntityAbilityType, BPE_BubbleColor)[] unlockAbilities = ConsciousnessManifestBubbleColorUtils.Instance.UnlockAbilities;
		int num;
		Span<EEventName> span;
		int index;
		for (num = 0; num < unlockAbilities.Length; num++)
		{
			(ELevelEntityAbilityType Type, BPE_BubbleColor Color) ability = unlockAbilities[num];
			ELevelEntityAbilityType item = ability.Type;
			Func<ELevelEntityAbilityType, EAbilityTickPhase, int, bool, PlayerManifestBubbleColorUnlockAbility> creator = (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleColorUnlockAbility(type, tickPhase, tickOrder, needTickActivate, ability.Color);
			LevelAbilityConfig levelAbilityConfig = new LevelAbilityConfig();
			int num2 = 1;
			List<EEventName> list = new List<EEventName>(num2);
			CollectionsMarshal.SetCount(list, num2);
			span = CollectionsMarshal.AsSpan(list);
			index = 0;
			span[index] = EEventName.ConsciousnessManifestBubbleColorEvaluate;
			levelAbilityConfig.Events = list;
			Register(item, creator, levelAbilityConfig);
		}
		Register(ELevelEntityAbilityType.PlayerManifestBubbleColorWeight, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleColorWeightAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.PlayerManifestBubbleCombo, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleComboAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Func<ELevelEntityAbilityType, EAbilityTickPhase, int, bool, PlayerManifestBubbleUniversalAbility> creator2 = (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleUniversalAbility(type, tickPhase, tickOrder, needTickActivate);
		LevelAbilityConfig levelAbilityConfig2 = new LevelAbilityConfig
		{
			TickOrder = 110
		};
		num = 1;
		List<EEventName> list2 = new List<EEventName>(num);
		CollectionsMarshal.SetCount(list2, num);
		span = CollectionsMarshal.AsSpan(list2);
		index = 0;
		span[index] = EEventName.ConsciousnessManifestBubbleColorEvaluate;
		levelAbilityConfig2.Events = list2;
		Register(ELevelEntityAbilityType.PlayerManifestBubbleUniversal, creator2, levelAbilityConfig2);
		Register(ELevelEntityAbilityType.PlayerManifestBubbleColorSelect, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleColorSelectAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 190
		});
		Register(ELevelEntityAbilityType.PlayerManifestBubbleShoot, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestBubbleShootAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 200
		});
		Register(ELevelEntityAbilityType.PlayerManifestFishAim, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestFishAimAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 200
		});
		Register(ELevelEntityAbilityType.PlayerManifestJellyfish, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerManifestJellyfishAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 200
		});
		Register(ELevelEntityAbilityType.ConsciousnessManifestReveal, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new ConsciousnessManifestRevealAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierRotation, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierRotationAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 100
		});
		Register(ELevelEntityAbilityType.BubbleBarrierAimPreview, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierAimPreviewAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 200
		});
		Register(ELevelEntityAbilityType.BubbleBarrierElimination, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierEliminationAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierCoreExposed, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierCoreExposedAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierCoreMaterial, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierCoreMaterialAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 300
		});
		Register(ELevelEntityAbilityType.BubbleBarrierCoreHit, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierCoreHitAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierCoreBurst, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierCoreBurstAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierManifest, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierManifestAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierConstantTick, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierConstantTickAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 0
		});
		Register(ELevelEntityAbilityType.BubbleBarrierGhost, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierGhostAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierBlink, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierBlinkAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 220
		});
		Register(ELevelEntityAbilityType.BubbleBarrierManifestReveal, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierManifestRevealAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 210
		});
		Register(ELevelEntityAbilityType.BubbleBarrierManifestConceal, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierManifestConcealAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			TickOrder = 210
		});
		Register(ELevelEntityAbilityType.BubbleBarrierExplosion, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierExplosionAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierPlayerOcclusion, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierPlayerOcclusionAbility(type, tickPhase, tickOrder, needTickActivate), null);
		Register(ELevelEntityAbilityType.BubbleBarrierAudio, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new BubbleBarrierAudioAbility(type, tickPhase, tickOrder, needTickActivate), null);
	}

	private void Register<T>(ELevelEntityAbilityType type, Func<ELevelEntityAbilityType, EAbilityTickPhase, int, bool, T> creator, LevelAbilityConfig? config) where T : LevelEntityAbilityBase
	{
		if (Registrations.ContainsKey(type))
		{
			return;
		}
		if (config == null)
		{
			Registrations[type] = new AbilityRegistration
			{
				Creator = creator,
				Config = new LevelAbilityConfig
				{
					TickPhase = EAbilityTickPhase.Tick,
					TickOrder = 100,
					NeedTickActivate = false,
					Events = null,
					BlockedTags = null
				}
			};
			return;
		}
		List<int> list = (config.BlockedTags = ExpandBlockedTags(config.BlockedTags));
		Registrations[type] = new AbilityRegistration
		{
			Creator = creator,
			Config = new LevelAbilityConfig
			{
				TickPhase = config.TickPhase.GetValueOrDefault(),
				TickOrder = (config.TickOrder ?? 100),
				NeedTickActivate = (config.NeedTickActivate == true),
				Events = config.Events,
				BlockedTags = config.BlockedTags
			}
		};
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			IndexBlockTag(item, type);
		}
	}

	private List<int>? ExpandBlockedTags(List<int>? blockedTags)
	{
		if (blockedTags == null || blockedTags.Count == 0)
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int blockedTag in blockedTags)
		{
			int? num = blockedTag;
			while (num.HasValue && !hashSet.Contains(num.Value))
			{
				hashSet.Add(num.Value);
				num = GameplayTagUtils.GetParentTag(num.Value);
			}
		}
		return new List<int>(hashSet);
	}

	private void IndexBlockTag(int tag, ELevelEntityAbilityType type)
	{
		HashSet<ELevelEntityAbilityType> hashSet = BlockTagToAbilities.GetValueOrDefault(tag);
		if (hashSet == null)
		{
			hashSet = new HashSet<ELevelEntityAbilityType>();
			BlockTagToAbilities[tag] = hashSet;
		}
		hashSet.Add(type);
	}

	public bool IsRegistered(ELevelEntityAbilityType type)
	{
		return Registrations.ContainsKey(type);
	}

	public LevelEntityAbilityBase? CreateAbility(ELevelEntityAbilityType type)
	{
		if (!Registrations.TryGetValue(type, out AbilityRegistration value))
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)49, "LevelEntityAbility 未注册，无法创建", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return null;
		}
		LevelAbilityConfig config = value.Config;
		return value.Creator(type, config.TickPhase.Value, config.TickOrder.Value, config.NeedTickActivate.Value);
	}

	public ILevelAbilityConfig? GetConfig(ELevelEntityAbilityType type)
	{
		return Registrations.GetValueOrDefault(type)?.Config;
	}

	public IReadOnlySet<ELevelEntityAbilityType>? GetAbilitiesByBlockTag(int tag)
	{
		return BlockTagToAbilities.GetValueOrDefault(tag);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LevelEntityAbilityCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LevelEntityAbilityCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
