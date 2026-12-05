using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.NewWorld.Player.Ability;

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
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerSceneInteractPointView, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSceneInteractPointViewAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
		Register(ELevelEntityAbilityType.PlayerSceneInteractTag, (ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) => new PlayerSceneInteractTagAbility(type, tickPhase, tickOrder, needTickActivate), new LevelAbilityConfig
		{
			NeedTickActivate = true
		});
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

	public LevelEntityAbilityBase? CreateAbility(ELevelEntityAbilityType type)
	{
		if (!Registrations.TryGetValue(type, out AbilityRegistration value))
		{
			Log.Instance.Error((ELogModule)343, (ELogAuthor)49, "LevelEntityAbility 未注册，无法创建", new ReadOnlySpan<(string, object)>(("type", (object)type)));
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
