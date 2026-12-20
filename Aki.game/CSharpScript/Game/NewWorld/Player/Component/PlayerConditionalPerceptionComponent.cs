using System.Collections.Generic;
using Aki.Game.NewWorld.Player.Define;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Utils.Priority;

namespace CSharpScript.Game.NewWorld.Player.Component;

public class PlayerConditionalPerceptionComponent : EntityComponent
{
	private LevelEntityAbilityContainer? AbilityContainer;

	private bool IsAbilityAdded;

	private readonly CustomPriorityManager<EConditionalPerceptionEnableType> EnablePriorityManager = new CustomPriorityManager<EConditionalPerceptionEnableType>("PlayerConditionalPerceptionComponent");

	private readonly HashSet<EConditionalPerceptionEnableType> RegisteredEnableTypes = new HashSet<EConditionalPerceptionEnableType>();

	private readonly Dictionary<EConditionalPerceptionEnableType, HashSet<int>> PerceptionEntityIdsMap = new Dictionary<EConditionalPerceptionEnableType, HashSet<int>>();

	private readonly Dictionary<EConditionalPerceptionEnableType, HashSet<int>> MarkPerceptionEntityIds = new Dictionary<EConditionalPerceptionEnableType, HashSet<int>>();

	public EConditionalPerceptionEnableType ActiveEnableType = EConditionalPerceptionEnableType.Invalid;

	private static readonly IReadOnlySet<int> EmptyEntityIds = new HashSet<int>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void AddPerceptionEntity(int entityId, ENearbyTrackingType trackingType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (key, targetTrackingTypes) in PlayerConditionalPerceptionDefine.ConditionalPerceptionEntityTagsMap)
		{
			if (IsPerceptionEntityMatch(trackingType, targetTrackingTypes))
			{
				if (!PerceptionEntityIdsMap.TryGetValue(key, out HashSet<int> value))
				{
					value = new HashSet<int>();
					PerceptionEntityIdsMap[key] = value;
				}
				value.Add(entityId);
			}
		}
	}

	public void RemovePerceptionEntity(int entityId, ENearbyTrackingType trackingType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (eConditionalPerceptionEnableType2, targetTrackingTypes) in PlayerConditionalPerceptionDefine.ConditionalPerceptionEntityTagsMap)
		{
			if (IsPerceptionEntityMatch(trackingType, targetTrackingTypes))
			{
				PerceptionEntityIdsMap.GetValueOrDefault(eConditionalPerceptionEnableType2)?.Remove(entityId);
				RemoveMarkPerceptionEntity(eConditionalPerceptionEnableType2, entityId);
			}
		}
	}

	public bool HasPerceptionEntities()
	{
		HashSet<int>? valueOrDefault = PerceptionEntityIdsMap.GetValueOrDefault(ActiveEnableType);
		if (valueOrDefault == null)
		{
			return false;
		}
		return valueOrDefault.Count > 0;
	}

	public IReadOnlySet<int> GetPerceptionEntityIds(EConditionalPerceptionEnableType enableType)
	{
		IReadOnlySet<int> valueOrDefault = PerceptionEntityIdsMap.GetValueOrDefault(enableType);
		return valueOrDefault ?? EmptyEntityIds;
	}

	public void AddMarkPerceptionEntity(EConditionalPerceptionEnableType enableType, int entityId)
	{
		if (!MarkPerceptionEntityIds.TryGetValue(enableType, out HashSet<int> value))
		{
			value = new HashSet<int>();
			MarkPerceptionEntityIds[enableType] = value;
		}
		value.Add(entityId);
	}

	public void RemoveMarkPerceptionEntity(EConditionalPerceptionEnableType enableType, int entityId)
	{
		if (MarkPerceptionEntityIds.TryGetValue(enableType, out HashSet<int> value))
		{
			value.Remove(entityId);
			if (value.Count == 0)
			{
				MarkPerceptionEntityIds.Remove(enableType);
			}
		}
	}

	public bool HasMarkPerceptionEntity(EConditionalPerceptionEnableType enableType, int entityId)
	{
		return MarkPerceptionEntityIds.GetValueOrDefault(enableType)?.Contains(entityId) ?? false;
	}

	public EConditionalPerceptionEnableType GetActivePerceptionEnableType()
	{
		return ActiveEnableType;
	}

	public void EnableConditionalPerceptionAbility(EConditionalPerceptionEnableType enableType)
	{
		if (EnsureEnableTypeRegistered(enableType))
		{
			EnablePriorityManager.TryEnter(enableType);
			TryAddConditionalPerceptionAbility();
		}
	}

	public void DisableConditionalPerceptionAbility(EConditionalPerceptionEnableType enableType)
	{
		if (enableType != EConditionalPerceptionEnableType.Invalid && RegisteredEnableTypes.Contains(enableType))
		{
			EnablePriorityManager.TryExit(enableType);
			if (ActiveEnableType == EConditionalPerceptionEnableType.Invalid && IsAbilityAdded)
			{
				AbilityContainer?.RemoveAbility(ELevelEntityAbilityType.PlayerConditionalPerception);
				IsAbilityAdded = false;
			}
		}
	}

	protected override bool OnStart()
	{
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() != PlayerInfoModel.Instance.GetId())
		{
			return true;
		}
		AbilityContainer = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
		TryAddConditionalPerceptionAbility();
		return true;
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		AbilityContainer?.Tick(deltaMilliseconds);
	}

	protected override bool OnEnd()
	{
		AbilityContainer?.Destroy();
		IsAbilityAdded = false;
		EnablePriorityManager.ClearObject();
		RegisteredEnableTypes.Clear();
		PerceptionEntityIdsMap.Clear();
		ActiveEnableType = EConditionalPerceptionEnableType.Invalid;
		return true;
	}

	private static bool IsPerceptionEntityMatch(ENearbyTrackingType trackingType, HashSet<ENearbyTrackingType> targetTrackingTypes)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (targetTrackingTypes.Count > 0)
		{
			return targetTrackingTypes.Contains(trackingType);
		}
		return false;
	}

	private bool EnsureEnableTypeRegistered(EConditionalPerceptionEnableType enableType)
	{
		if (enableType == EConditionalPerceptionEnableType.Invalid)
		{
			return false;
		}
		if (RegisteredEnableTypes.Contains(enableType))
		{
			return true;
		}
		bool flag = EnablePriorityManager.Register(enableType, new CustomPriorityConfig<EConditionalPerceptionEnableType>
		{
			Enable = false,
			EnterCallback = (ICustomPriorityCallbackParam _) =>
			{
				ActiveEnableType = enableType;
				return true;
			},
			ExitCallback = (ICustomPriorityCallbackParam _) =>
			{
				if (ActiveEnableType == enableType)
				{
					ActiveEnableType = EConditionalPerceptionEnableType.Invalid;
				}
				return true;
			}
		});
		if (flag)
		{
			RegisteredEnableTypes.Add(enableType);
		}
		return flag;
	}

	private void TryAddConditionalPerceptionAbility()
	{
		if (AbilityContainer != null && !IsAbilityAdded && ActiveEnableType != EConditionalPerceptionEnableType.Invalid)
		{
			IsAbilityAdded = AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerConditionalPerception);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerConditionalPerceptionComponent playerConditionalPerceptionComponent = (PlayerConditionalPerceptionComponent)(object)componentTemplate;
		if (playerConditionalPerceptionComponent.AbilityContainer == null)
		{
			AbilityContainer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityContainer), "AbilityContainer"))
		{
			return false;
		}
		IsAbilityAdded = playerConditionalPerceptionComponent.IsAbilityAdded;
		if (playerConditionalPerceptionComponent.EnablePriorityManager != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnablePriorityManager), "EnablePriorityManager"))
		{
			return false;
		}
		if (playerConditionalPerceptionComponent.RegisteredEnableTypes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EConditionalPerceptionEnableType>(RegisteredEnableTypes), "RegisteredEnableTypes"))
		{
			return false;
		}
		if (playerConditionalPerceptionComponent.PerceptionEntityIdsMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerceptionEntityIdsMap), "PerceptionEntityIdsMap"))
		{
			return false;
		}
		if (playerConditionalPerceptionComponent.MarkPerceptionEntityIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MarkPerceptionEntityIds), "MarkPerceptionEntityIds"))
		{
			return false;
		}
		ActiveEnableType = playerConditionalPerceptionComponent.ActiveEnableType;
		return true;
	}
}
