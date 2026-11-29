using System;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.PathEffect;

public class PathEffectComponent : EntityComponent
{
	private LevelEntityAbilityContainer? _internalAbilityContainer;

	public IPathEffectLogicConfigBase? PathEffectConfig;

	private LevelEntityAbilityContainer AbilityContainer
	{
		get
		{
			if (_internalAbilityContainer == null)
			{
				_internalAbilityContainer = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
			}
			return _internalAbilityContainer;
		}
	}

	public bool IsPathEffectEnabled => PathEffectConfig != null;

	public bool IsPathEffectConnected
	{
		get
		{
			LevelEntityAbilityContainer? internalAbilityContainer = _internalAbilityContainer;
			if (internalAbilityContainer != null && internalAbilityContainer.IsAbilityActivated(ELevelEntityAbilityType.PathEffect))
			{
				return _internalAbilityContainer.GetAbility<PathEffectAbility>(ELevelEntityAbilityType.PathEffect)?.IsConnected ?? false;
			}
			return false;
		}
	}

	public static bool IsPlayerPathEffectEnabled => GetPlayerPathEffectComponent()?.IsPathEffectEnabled ?? false;

	public static bool IsPlayerPathEffectConnected => GetPlayerPathEffectComponent()?.IsPathEffectConnected ?? false;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	public bool EnablePathEffect(IPathEffectLogicConfigBase config)
	{
		if (IsPathEffectEnabled)
		{
			DisablePathEffect();
		}
		PathEffectConfig = config;
		if (AbilityContainer.AddAbility(ELevelEntityAbilityType.PathEffect))
		{
			PathEffectAbility? ability = AbilityContainer.GetAbility<PathEffectAbility>(ELevelEntityAbilityType.PathEffect);
			if (ability != null && ability.IsStarted)
			{
				return true;
			}
		}
		AbilityContainer.RemoveAbility(ELevelEntityAbilityType.PathEffect);
		PathEffectConfig = null;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("LogicType", config.LogicType);
		instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectComponent] 添加路径效果能力失败", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public void DisablePathEffect()
	{
		_internalAbilityContainer?.RemoveAbility(ELevelEntityAbilityType.PathEffect);
		PathEffectConfig = null;
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		_internalAbilityContainer?.Tick(deltaMilliseconds);
	}

	protected override void OnAfterTick(float deltaMilliseconds)
	{
		_internalAbilityContainer?.AfterTick(deltaMilliseconds);
	}

	protected override bool OnEnd()
	{
		_internalAbilityContainer?.Destroy();
		_internalAbilityContainer = null;
		PathEffectConfig = null;
		return true;
	}

	public static PathEffectComponent? GetPlayerPathEffectComponent()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity != null)
		{
			return ((Entity)playerEntity).GetComponent<PathEffectComponent>();
		}
		Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectComponent] 玩家实体不存在", new ReadOnlySpan<(string, object)>(("playerId", (object)playerId)));
		return null;
	}

	public static bool EnablePlayerPathEffect(IPathEffectLogicConfigBase config)
	{
		PathEffectComponent playerPathEffectComponent = GetPlayerPathEffectComponent();
		if (playerPathEffectComponent != null)
		{
			return playerPathEffectComponent.EnablePathEffect(config);
		}
		Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectComponent] 玩家实体缺少 PathEffectComponent，开启失败", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public static void DisablePlayerPathEffect()
	{
		GetPlayerPathEffectComponent()?.DisablePathEffect();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PathEffectComponent pathEffectComponent = (PathEffectComponent)(object)componentTemplate;
		if (pathEffectComponent._internalAbilityContainer == null)
		{
			_internalAbilityContainer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_internalAbilityContainer), "_internalAbilityContainer"))
		{
			return false;
		}
		if (pathEffectComponent.PathEffectConfig == null)
		{
			PathEffectConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PathEffectConfig), "PathEffectConfig"))
		{
			return false;
		}
		return true;
	}
}
