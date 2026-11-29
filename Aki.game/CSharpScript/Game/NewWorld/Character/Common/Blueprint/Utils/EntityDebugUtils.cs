using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.NPC.Animal;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Blueprint.Utils;

public class EntityDebugUtils : Singleton
{
	private TArray<string>? EntityNameList;

	private Dictionary<string, int>? EntityIdMap;

	private Dictionary<int, string>? EntityNameMap;

	private readonly Dictionary<int, int> EntityTimeScaleHandleIdMap = new Dictionary<int, int>();

	private static EntityDebugUtils? _instance;

	public static EntityDebugUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EntityDebugUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		EntityNameList = new TArray<string>();
		EntityIdMap = new Dictionary<string, int>();
		EntityNameMap = new Dictionary<int, string>();
		return true;
	}

	public TArray<string> GetDebugEntityNameList()
	{
		FindEntities();
		return EntityNameList;
	}

	private void FindEntities()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected I4, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		EntityNameList.Empty(true);
		EntityIdMap.Clear();
		EntityNameMap.Clear();
		List<(Entity, double)> list = new List<(Entity, double)>();
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || !instance.WorldDone)
		{
			return;
		}
		foreach (EntityHandle item2 in CreatureModel.Instance?.GetAllEntities())
		{
			if (item2 == null)
			{
				continue;
			}
			WorldEntity? entity = item2.Entity;
			if (entity == null || !((Entity)entity).Active || (object)item2.Entity == ((EntityComponent)characterActorComponent).Entity)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)item2.Entity).GetComponent<CreatureDataComponent>();
			Nullable val = component?.GetEntityType();
			if (val.HasValue)
			{
				switch (val)
				{
				case (EEntityType)0L:
				case (EEntityType)1L:
				case (EEntityType)4L:
				case (EEntityType)5L:
				case (EEntityType)7L:
				case (EEntityType)9L:
				{
					Vector val2 = Vector.Create();
					(CharacterController.Instance.GetActorComponent(item2)?.ActorLocationProxy ?? Vector.Create((IVector)(object)component.GetLocation())).Subtraction(characterActorComponent.ActorLocationProxy, val2);
					double item = val2.SizeSquared();
					list.Add(((Entity)(object)item2.Entity, item));
					break;
				}
				}
			}
		}
		list.Sort(((Entity Entity, double Distance) a, (Entity Entity, double Distance) b) => a.Distance.CompareTo(b.Distance));
		foreach (var item3 in list)
		{
			AddMatchEntity(item3.Item1);
		}
	}

	private void AddMatchEntity(Entity entity)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		CreatureDataComponent component2 = entity.GetComponent<CreatureDataComponent>();
		string obj = (component2?.GetPbDataId())?.ToString() ?? "?";
		object obj2;
		if (component == null)
		{
			obj2 = null;
		}
		else
		{
			AActor? owner = component.Owner;
			obj2 = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
		}
		if (obj2 == null)
		{
			obj2 = "?";
		}
		string text = "[" + obj + "] " + (string?)obj2;
		PawnInfoManageComponent component3 = entity.GetComponent<PawnInfoManageComponent>();
		string text2 = text;
		object obj3 = component3?.PawnName;
		if (obj3 == null)
		{
			if (component2 == null)
			{
				obj3 = null;
			}
			else
			{
				BaseInfoComponent? baseInfo = component2.GetBaseInfo();
				obj3 = ((baseInfo != null) ? baseInfo.TidName : null);
			}
			if (obj3 == null)
			{
				obj3 = "无名字";
			}
		}
		text = text2 + " (" + (string?)obj3 + ")";
		EntityNameList.Add(text);
		EntityIdMap[text] = ((ObjectBase)entity).Id;
		EntityNameMap[((ObjectBase)entity).Id] = text;
	}

	public int GetSelectedEntityId(string label)
	{
		if (string.IsNullOrEmpty(label))
		{
			return 0;
		}
		if (EntityIdMap == null)
		{
			return 0;
		}
		if (!EntityIdMap.TryGetValue(label, out var value))
		{
			return 0;
		}
		return value;
	}

	public string GetDebugBaseInfo(int entityId)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return "无";
		}
		if (val == null || !val.IsInit)
		{
			return "实体尚未完成Init";
		}
		BaseActorComponent component2 = val.GetComponent<BaseActorComponent>();
		PawnInfoManageComponent component3 = val.GetComponent<PawnInfoManageComponent>();
		string text = ((val.GameBudgetManagedToken != 0) ? UKuroGameBudgetAllocatorCSharpInterface.GetGameBudgetDebugString(val.GameBudgetManagedToken) : "Null");
		long ownerIncId = component.GetOwnerIncId();
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntity(ownerIncId);
		int? value = ((entityHandle == null) ? new int?(0) : CreatureModel.Instance?.GetPbDataIdByEntity(entityHandle));
		string text2 = "Name: " + (component3?.PawnName ?? "无名字");
		text2 += "\t\t";
		string text3 = text2;
		BaseInfoComponent? baseInfo = component.GetBaseInfo();
		text2 = text3 + "TidName: " + (((baseInfo != null) ? baseInfo.TidName : null) ?? "无名字");
		text2 += "\t\t";
		text2 += $"EntityId: {entityId}";
		text2 += "\t\t";
		text2 += $"PbDataId: {component.GetPbDataId()}";
		text2 += "\t\t";
		text2 += $"CreatureDataId: {component.GetCreatureDataId()}";
		text2 += "\t\t";
		text2 += $"ModelId: {component.GetModelId()}";
		text2 += "\t\t";
		text2 += $"OwnerPbDataId: {value}";
		text2 += "\t\t";
		if (component2 is SceneItemActorComponent sceneItemActorComponent)
		{
			text2 += $"SceneInteractActorState: {(sceneItemActorComponent.GetInteractionMainActor() as SceneInteractionActor)?.GetCurrentState()}";
		}
		text2 += "\n\n";
		text2 += $"GameBudgetToken: {val.GameBudgetManagedToken}\n";
		text2 = text2 + "GameBudgetInfo:\n" + text + " ";
		text2 += "\n\n";
		SceneItemPropertyComponent component4 = val.GetComponent<SceneItemPropertyComponent>();
		if (component4 != null)
		{
			text2 += $"SceneItemAttributeId:\n{component4.AttributeIdSet}";
			text2 += "\n\n";
		}
		text2 += "EntityTag: \n";
		text2 += GetEntityCommonTagDebugString(entityId);
		text2 += "\n\n";
		if (val.GetComponent<RangeComponent>() != null)
		{
			text2 += "范围组件内实体(客户端)列表: \n";
			text2 += GetInRangeLocalEntityListDebugString(entityId);
			text2 += "\n\n";
			text2 += "范围组件内Actor(客户端)列表: \n";
			text2 += GetInRangeActorListDebugString(entityId);
			text2 += "\n\n";
			text2 += "范围组件内实体(服务端)列表: \n";
			text2 += GetInRangeOnlineEntityListDebugString(entityId);
			text2 += "\n\n";
		}
		PawnSensoryInfoComponent component5 = val.GetComponent<PawnSensoryInfoComponent>();
		if (component5 != null)
		{
			text2 += $"进入逻辑范围: {component5.IsInLogicRange}";
			text2 += "\t\t";
			text2 += $"LogicRange: {component5.LogicRange}";
			text2 += "\t\t";
			text2 += $"PlayerDistance: {component5.PlayerDist}";
			text2 += "\n\n";
		}
		SceneItemPropertyComponent component6 = val.GetComponent<SceneItemPropertyComponent>();
		if (component6 != null)
		{
			text2 += "SceneItem属性:";
			text2 += "\t\t";
			text2 += $"IsLocked: {component6.IsLocked}";
			text2 += "\t\t";
			text2 += $"IsMoving: {component6.IsMoving}";
			text2 += "\n\n";
		}
		SceneItemManipulatableComponent component7 = val.GetComponent<SceneItemManipulatableComponent>();
		if (component7 != null)
		{
			text2 += "SceneItemManipulable属性:";
			text2 += "\t\t";
			text2 += $"State: {component7.GetState()}";
			text2 += "\n\n";
		}
		PawnInteractNewComponent component8 = val.GetComponent<PawnInteractNewComponent>();
		if (component8 != null)
		{
			text2 += $"启用交互: {component8.DebugInteractOpened}";
			text2 += "\t\t";
			text2 += $"定时器开启: {component8.DebugTimerRunning}";
			text2 += "\n\n";
		}
		DurabilityComponent component9 = val.GetComponent<DurabilityComponent>();
		if (component9 != null)
		{
			text2 += $"启用销毁: {component9.DeadActions != null}";
			text2 += "\t\t";
			text2 += $"耐久: {component.GetDurabilityValue()}";
			text2 += "\n\n";
		}
		AnimalStateMachineComponent component10 = val.GetComponent<AnimalStateMachineComponent>();
		if (component10 != null)
		{
			EAnimalEcologicalState eAnimalEcologicalState = component10.CurrentState();
			EAnimalPerformState tsState = AnimalStateMachineComponent.GetTsState(eAnimalEcologicalState);
			text2 += $"动物状态: {eAnimalEcologicalState}-{AnimalStateMachineComponent.GetStateName(tsState)}";
			text2 += "\n\n";
		}
		Vector initLocation = component.GetInitLocation();
		if (initLocation != null)
		{
			text2 += $"初始位置: [{initLocation.X:F2}, {initLocation.Y:F2}, {initLocation.Z:F2}]";
			text2 += "\n\n";
		}
		Vector val2 = component2?.ActorLocationProxy;
		if (val2 != null)
		{
			text2 += $"当前位置: [{val2.X:F2}, {val2.Y:F2}, {val2.Z:F2}]";
			text2 += "\n\n";
		}
		AActor val3 = component2?.Owner;
		if (val3 != null)
		{
			FVectorDouble val4 = val3.D_GetVelocity();
			text2 += $"Self Velocity: [{val4.X:F2}, {val4.Y:F2}, {val4.Z:F2}]";
			text2 += GetChildActorVelocity(val3);
			text2 += "\n\n";
		}
		SceneItemMoveComponent component11 = val.GetComponent<SceneItemMoveComponent>();
		if (component11 != null)
		{
			text2 += "SceneItemMove信息:\n";
			text2 += component11.GetDebugString();
			text2 += "\n\n";
		}
		SceneItemAiRacingMoveComponent component12 = val.GetComponent<SceneItemAiRacingMoveComponent>();
		if (component12 != null)
		{
			text2 += "Ai追逐信息:\n";
			text2 += component12.GetDebugString();
			text2 += "\n\n";
		}
		PawnTimeScaleComponent component13 = val.GetComponent<PawnTimeScaleComponent>();
		if (component13 != null)
		{
			text2 += "TimeScale信息:\n";
			text2 += component13.GetDebugString();
			text2 += "\n\n";
		}
		SceneItemSunSpiritGearComponent component14 = val.GetComponent<SceneItemSunSpiritGearComponent>();
		if (component14 != null)
		{
			text2 += "日灵机关信息:\n";
			text2 += component14.GetDebugString();
			text2 += "\n\n";
		}
		return text2;
	}

	private string GetChildActorVelocity(AActor actor, int tier = 1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i);
			FVectorDouble val3 = val2.D_GetVelocity();
			text += "\n";
			int num = tier;
			while (num-- > 0)
			{
				text += "\t\t";
			}
			text = text + "[" + UKismetSystemLibrary.GetDisplayName((UObject)(object)val2) + "] Velocity: ";
			text += $"[{val3.X}, {val3.Y}, {val3.Z}]";
			text += GetChildActorVelocity(val2, tier + 1);
		}
		return text;
	}

	public string GetInteractionDebugInfos(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		string text = "";
		PawnSensoryInfoComponent component = val.GetComponent<PawnSensoryInfoComponent>();
		if (component != null)
		{
			text += component.GetDebugString();
		}
		PawnPerceptionComponent component2 = val.GetComponent<PawnPerceptionComponent>();
		if (component2 != null)
		{
			text += component2.GetDebugString();
		}
		text += "\n";
		PawnInteractNewComponent component3 = val.GetComponent<PawnInteractNewComponent>();
		if (component3 == null)
		{
			return text;
		}
		PawnInteractController interactController = component3.GetInteractController();
		if (interactController == null)
		{
			return text;
		}
		return text + interactController.GetInteractionDebugInfos();
	}

	public string GetEntityCommonTagDebugString(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		string text = val.GetComponent<BaseTagComponent>()?.GetTagDebugStrings()?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			text = "无";
		}
		return text;
	}

	public string GetInRangeLocalEntityListDebugString(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		IEnumerable<KeyValuePair<int, EntityHandle>> enumerable = val.GetComponent<RangeComponent>()?.GetEntitiesInRangeLocal();
		string text = "";
		if (enumerable != null)
		{
			foreach (KeyValuePair<int, EntityHandle> item in enumerable)
			{
				item.Deconstruct(out var key, out var value);
				EntityHandle entityHandle = value;
				WorldEntity? entity = entityHandle.Entity;
				BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
				WorldEntity? entity2 = entityHandle.Entity;
				CreatureDataComponent creatureDataComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
				int? num = creatureDataComponent?.GetPbDataId();
				object obj;
				if (!num.HasValue)
				{
					obj = null;
				}
				else
				{
					key = num.GetValueOrDefault();
					obj = key.ToString();
				}
				if (obj == null)
				{
					obj = "?";
				}
				object obj2;
				if (baseActorComponent == null)
				{
					obj2 = null;
				}
				else
				{
					AActor? owner = baseActorComponent.Owner;
					obj2 = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
				}
				if (obj2 == null)
				{
					obj2 = "?";
				}
				string text2 = "[" + (string?)obj + "] " + (string?)obj2;
				PawnInfoManageComponent component = val.GetComponent<PawnInfoManageComponent>();
				string text3 = text2;
				object obj3 = component?.PawnName;
				if (obj3 == null)
				{
					if (creatureDataComponent == null)
					{
						obj3 = null;
					}
					else
					{
						BaseInfoComponent? baseInfo = creatureDataComponent.GetBaseInfo();
						obj3 = ((baseInfo != null) ? baseInfo.TidName : null);
					}
					if (obj3 == null)
					{
						obj3 = "无名字";
					}
				}
				text2 = text3 + " (" + (string?)obj3 + ")";
				text = text + text2 + "\n";
			}
			text = text.TrimEnd();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "无";
		}
		return text;
	}

	public string GetInRangeOnlineEntityListDebugString(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		IReadOnlyDictionary<int, EntityHandle> readOnlyDictionary = val.GetComponent<RangeComponent>()?.GetEntitiesInRangeOnline();
		string text = "";
		if (readOnlyDictionary != null && readOnlyDictionary.Count > 0)
		{
			foreach (KeyValuePair<int, EntityHandle> item in readOnlyDictionary)
			{
				WorldEntity? entity = item.Value.Entity;
				BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
				WorldEntity? entity2 = item.Value.Entity;
				CreatureDataComponent creatureDataComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
				string obj = (creatureDataComponent?.GetPbDataId())?.ToString() ?? "?";
				object obj2;
				if (baseActorComponent == null)
				{
					obj2 = null;
				}
				else
				{
					AActor? owner = baseActorComponent.Owner;
					obj2 = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
				}
				if (obj2 == null)
				{
					obj2 = "?";
				}
				string text2 = "[" + obj + "] " + (string?)obj2;
				PawnInfoManageComponent component = val.GetComponent<PawnInfoManageComponent>();
				string text3 = text2;
				object obj3 = component?.PawnName;
				if (obj3 == null)
				{
					if (creatureDataComponent == null)
					{
						obj3 = null;
					}
					else
					{
						BaseInfoComponent? baseInfo = creatureDataComponent.GetBaseInfo();
						obj3 = ((baseInfo != null) ? baseInfo.TidName : null);
					}
					if (obj3 == null)
					{
						obj3 = "无名字";
					}
				}
				text2 = text3 + " (" + (string?)obj3 + ")";
				text = text + text2 + "\n";
			}
			text = text.TrimEnd();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "无";
		}
		return text;
	}

	public string GetInRangeActorListDebugString(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return "无";
		}
		IEnumerable<AActor> enumerable = val.GetComponent<RangeComponent>()?.GetActorsInRangeLocal();
		string text = "";
		if (enumerable != null)
		{
			foreach (AActor item in enumerable)
			{
				if (item != null && ((UnrealObject)item).IsValid())
				{
					text = text + UKismetSystemLibrary.GetDisplayName((UObject)(object)item) + "\n";
				}
			}
			text = text.TrimEnd();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "无";
		}
		return text;
	}

	public AActor? GetDebugEntityActor(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<BaseActorComponent>()?.Owner;
	}

	public string? GetDebugEntityName(int entityId)
	{
		if (EntityNameMap == null)
		{
			GetDebugEntityNameList();
		}
		if (!EntityNameMap.TryGetValue(entityId, out string value))
		{
			return null;
		}
		return value;
	}

	public int GetEntityPbDataId(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return 0;
		}
		return val.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
	}

	public float GetEntityTimeScale(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return -1f;
		}
		return val.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? (-1f);
	}

	public void SetEntityTimeScale(int entityId, float timeScale)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return;
		}
		PawnTimeScaleComponent component = val.GetComponent<PawnTimeScaleComponent>();
		if (component != null)
		{
			if (EntityTimeScaleHandleIdMap.TryGetValue(entityId, out var value))
			{
				component.RemoveTimeScale(value);
				EntityTimeScaleHandleIdMap.Remove(entityId);
			}
			value = component.SetTimeScale(int.MaxValue, timeScale, null, float.PositiveInfinity, ETimeScaleSourceType.DefaultTimeScale);
			EntityTimeScaleHandleIdMap[entityId] = value;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EntityDebugUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EntityDebugUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
