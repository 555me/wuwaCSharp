using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemProceduralMaterialComponent : EntityComponent
{
	[EnumExtensions]
	public enum ECustomPrimitiveDataSceneItemType
	{
		Chair
	}

	private class CustomPrimitiveDataConfig
	{
		public ECustomPrimitiveDataSceneItemType Type;

		public List<int> IndexList = new List<int>();

		public List<AActor> ReferenceActors = new List<AActor>();

		public CustomPrimitiveDataConfig(ECustomPrimitiveDataSceneItemType type)
		{
			Type = type;
		}
	}

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private ProceduralMaterialComponent? Config;

	private WaitEntityTask? ChildEntityWaitTask;

	private EntityHandle? MainEntityHandle;

	private readonly Dictionary<ECustomPrimitiveDataSceneItemType, CustomPrimitiveDataConfig> CustomPrimitiveDataConfigs = new Dictionary<ECustomPrimitiveDataSceneItemType, CustomPrimitiveDataConfig>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public bool HasCustomType(ECustomPrimitiveDataSceneItemType type)
	{
		return CustomPrimitiveDataConfigs.ContainsKey(type);
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemProceduralMaterialComponent>();
		ProceduralMaterialComponent val = (ProceduralMaterialComponent)((param is ProceduralMaterialComponent) ? param : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)94, "[ProceduralMaterialComp] 组件配置缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Config = val;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (!ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		}
		else
		{
			OnSceneInteractionLoadCompleted();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (ChildEntityWaitTask != null)
		{
			ChildEntityWaitTask.Cancel();
		}
		ChildEntityWaitTask = null;
		if (MainEntityHandle != null && EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(MainEntityHandle, EEventName.RemoveEntity, OnMainEntityRemove))
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(MainEntityHandle, EEventName.RemoveEntity, OnMainEntityRemove);
		}
		MainEntityHandle = null;
		CustomPrimitiveDataConfigs.Clear();
		return true;
	}

	private void OnSceneInteractionLoadCompleted()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!(ActorComp.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor))
		{
			return;
		}
		TMap<string, AActor> allActor = sceneInteractionActor.GetAllActor();
		if (allActor == null || allActor.Num() == 0)
		{
			return;
		}
		foreach (ICustomPrimitiveDataConfig proceduralMaterialConfig in Config.ProceduralMaterialConfigs)
		{
			if ((int)((IProceduralMaterialType)proceduralMaterialConfig).Type == 0)
			{
				ICustomPrimitiveDataConfig primitiveDataConfig = proceduralMaterialConfig;
				ConstructCustomPrimitiveDataConfig(primitiveDataConfig, allActor);
			}
		}
	}

	private void ConstructCustomPrimitiveDataConfig(ICustomPrimitiveDataConfig primitiveDataConfig, TMap<string, AActor> allRefActors, bool fromOutside = false)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		foreach (ICustomPrimitiveMapping primitiveConfig in primitiveDataConfig.PrimitiveConfigs)
		{
			ECustomPrimitiveDataSceneItemType? eCustomPrimitiveDataSceneItemType = null;
			if (primitiveConfig.KeyPrefix == ECustomPrimitiveDataSceneItemType.Chair.ToEnumString())
			{
				eCustomPrimitiveDataSceneItemType = ECustomPrimitiveDataSceneItemType.Chair;
			}
			if (!eCustomPrimitiveDataSceneItemType.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("KeyPrefix", primitiveConfig.KeyPrefix);
				instance.Error((ELogModule)76, (ELogAuthor)94, "[ProceduralMaterialComp] 不存在的交互物类型，请检查配置", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (!CustomPrimitiveDataConfigs.ContainsKey(eCustomPrimitiveDataSceneItemType.Value))
			{
				CustomPrimitiveDataConfigs[eCustomPrimitiveDataSceneItemType.Value] = new CustomPrimitiveDataConfig(eCustomPrimitiveDataSceneItemType.Value);
			}
			CustomPrimitiveDataConfig customPrimitiveDataConfig = CustomPrimitiveDataConfigs[eCustomPrimitiveDataSceneItemType.Value];
			if (!customPrimitiveDataConfig.IndexList.Contains(primitiveConfig.Index))
			{
				customPrimitiveDataConfig.IndexList.Add(primitiveConfig.Index);
			}
			Enumerator<string, AActor> enumerator2 = allRefActors.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					var (text2, val2) = enumerator2.Current;
					if (val2 != null && text2.StartsWith(primitiveConfig.KeyPrefix) && !customPrimitiveDataConfig.ReferenceActors.Contains(val2))
					{
						customPrimitiveDataConfig.ReferenceActors.Add(val2);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (primitiveDataConfig.IsChildEffective == true && !fromOutside)
		{
			ConnectChildEntity();
		}
	}

	private void ConnectChildEntity()
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		object obj;
		if (creatureDataComp == null)
		{
			obj = null;
		}
		else
		{
			BaseInfoComponent? baseInfo = creatureDataComp.GetBaseInfo();
			obj = ((baseInfo != null) ? baseInfo.ChildEntityIds : null);
		}
		List<int> childEntityIds = (List<int>)obj;
		if (childEntityIds == null)
		{
			return;
		}
		if (ChildEntityWaitTask != null)
		{
			ChildEntityWaitTask.Cancel();
			ChildEntityWaitTask = null;
		}
		ChildEntityWaitTask = WaitEntityTask.CreateWithPbDataId("LevelConditionListenerCheckEntityHasSceneItemAttributeTag", childEntityIds, (bool? result) =>
		{
			if (result != true)
			{
				return;
			}
			ChildEntityWaitTask = null;
			foreach (int item in childEntityIds)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
				if (entityByPbDataId == null || entityByPbDataId.Entity == null)
				{
					break;
				}
				SceneItemProceduralMaterialComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemProceduralMaterialComponent>();
				if (component == null)
				{
					break;
				}
				component.ConstructCustomPrimitiveDataConfigByMainEntity(CreatureDataComp.GetPbDataId());
			}
		});
	}

	public void SetCustomPrimitiveData(ECustomPrimitiveDataSceneItemType type, float value)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		CustomPrimitiveDataConfigs.TryGetValue(type, out CustomPrimitiveDataConfig value2);
		if (value2 == null)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)94, "[ProceduralMaterialComp] 没有记录该类型交互物的数据，请检查配置", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		foreach (AActor referenceActor in value2.ReferenceActors)
		{
			if (referenceActor == null || !((UnrealObject)referenceActor).IsValid())
			{
				continue;
			}
			TArray<UActorComponent> val = referenceActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
			if (val.Num() == 0)
			{
				continue;
			}
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				UStaticMeshComponent val3 = (UStaticMeshComponent)(object)((val2 is UStaticMeshComponent) ? val2 : null);
				if (val3 == null)
				{
					continue;
				}
				foreach (int index in value2.IndexList)
				{
					((UPrimitiveComponent)val3).SetDefaultCustomPrimitiveDataFloat(index, value);
				}
			}
		}
	}

	public void ConstructCustomPrimitiveDataConfigByMainEntity(int mainEntityId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(mainEntityId);
		if (entityByPbDataId == null || entityByPbDataId.Entity == null)
		{
			return;
		}
		MainEntityHandle = entityByPbDataId;
		SceneItemActorComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>();
		if (component == null || !(component.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor))
		{
			return;
		}
		TMap<string, AActor> allActor = sceneInteractionActor.GetAllActor();
		if (allActor == null)
		{
			return;
		}
		foreach (ICustomPrimitiveDataConfig proceduralMaterialConfig in Config.ProceduralMaterialConfigs)
		{
			if ((int)((IProceduralMaterialType)proceduralMaterialConfig).Type == 0)
			{
				ICustomPrimitiveDataConfig primitiveDataConfig = proceduralMaterialConfig;
				ConstructCustomPrimitiveDataConfig(primitiveDataConfig, allActor);
			}
		}
		if (!EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnMainEntityRemove))
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnMainEntityRemove);
		}
	}

	private void OnMainEntityRemove(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (handle == MainEntityHandle)
		{
			MainEntityHandle = null;
			CustomPrimitiveDataConfigs.Clear();
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnMainEntityRemove);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemProceduralMaterialComponent sceneItemProceduralMaterialComponent = (SceneItemProceduralMaterialComponent)(object)componentTemplate;
		if (sceneItemProceduralMaterialComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemProceduralMaterialComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemProceduralMaterialComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemProceduralMaterialComponent.ChildEntityWaitTask == null)
		{
			ChildEntityWaitTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChildEntityWaitTask), "ChildEntityWaitTask"))
		{
			return false;
		}
		if (sceneItemProceduralMaterialComponent.MainEntityHandle == null)
		{
			MainEntityHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainEntityHandle), "MainEntityHandle"))
		{
			return false;
		}
		if (sceneItemProceduralMaterialComponent.CustomPrimitiveDataConfigs != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CustomPrimitiveDataConfigs), "CustomPrimitiveDataConfigs"))
		{
			return false;
		}
		return true;
	}
}
