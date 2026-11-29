using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using AkiClient.Game.Aki.Render.RuntimeBP.StateMachineEffect;
using CSharpScript.Core.Extension;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemMultiInteractionActorComponent : EntityComponent
{
	private delegate void TDynamicAddFunc(JigsawIndex index, List<int> tagIds);

	private delegate void TDynamicRemoveFunc(JigsawIndex index);

	private class InteractionData
	{
		public TMap<EKuroSceneInteractionState, SSceneInteractionitem?>? States;

		public TMap<ESceneInteractionEffect, SScenePropertyEffect?>? Effects;

		public InteractionData(TMap<EKuroSceneInteractionState, SSceneInteractionitem?> states, TMap<ESceneInteractionEffect, SScenePropertyEffect?> effects)
		{
			States = states;
			Effects = effects;
		}
	}

	private class WaitQueueData
	{
		public OneOf<TDynamicAddFunc, TDynamicRemoveFunc> Func;

		public JigsawIndex Index;

		public List<int> TagIds;

		public WaitQueueData(TDynamicAddFunc func, JigsawIndex index, List<int> tagIds)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			Func = OneOf<TDynamicAddFunc, TDynamicRemoveFunc>.op_Implicit(func);
			Index = index;
			TagIds = tagIds;
		}

		public WaitQueueData(TDynamicRemoveFunc func, JigsawIndex index, List<int> tagIds)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			Func = OneOf<TDynamicAddFunc, TDynamicRemoveFunc>.op_Implicit(func);
			Index = index;
			TagIds = tagIds;
		}
	}

	private static readonly int DefaultTagId = GameplayTagDefine.EGameplayTagId["物体.表现.初始状态"];

	private const int MAX_GEN_TIME = 3;

	[StaticVariableRuleIgnore]
	private static readonly List<int> NeedForwardTagIds;

	private SceneItemActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private SModelConfig? ModelConfig;

	private Action? OnGeneratedFinish;

	private bool IsInit;

	private bool GenerateFinish;

	private SceneInteractionLevel? SceneInteractionInfo;

	private List<JigsawIndex>? GeneratedActorIndexArray;

	private readonly Dictionary<string, List<int>> CacheTagsMaps = new Dictionary<string, List<int>>();

	private Func<JigsawIndex, Vector>? GeneratedActorIndex2LocFunc;

	private readonly Dictionary<AActor, AActor> CacheActorMap = new Dictionary<AActor, AActor>();

	private readonly Dictionary<AActor, InteractionData> InteractionDataMap = new Dictionary<AActor, InteractionData>();

	private readonly Dictionary<string, SceneInteractionActor> GeneratedActorMap = new Dictionary<string, SceneInteractionActor>();

	private Dictionary<string, List<int>> GeneratedActorTagMap = new Dictionary<string, List<int>>();

	private readonly Dictionary<string, Dictionary<int, ESceneInteractionEffect>> SceneInteractionEffectMap = new Dictionary<string, Dictionary<int, ESceneInteractionEffect>>();

	private bool NeedGenWhenEnable;

	private readonly Queue<WaitQueueData> DynamicOperateWaitQueue = new Queue<WaitQueueData>(4);

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	private void AfterFinishGenerateActor()
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		GenerateFinish = true;
		while (!DynamicOperateWaitQueue.Empty)
		{
			WaitQueueData waitQueueData = DynamicOperateWaitQueue.Pop();
			if (waitQueueData.Func.IsT1)
			{
				waitQueueData.Func.AsT1(waitQueueData.Index, waitQueueData.TagIds);
			}
			else if (waitQueueData.Func.IsT2)
			{
				waitQueueData.Func.AsT2(waitQueueData.Index);
			}
		}
		if (OnGeneratedFinish != null)
		{
			OnGeneratedFinish();
		}
		SceneInteractionActor sceneInteractionActor = SceneInteractionInfo?.MainActor as SceneInteractionActor;
		int? num = sceneInteractionActor?.CollisionActors.Num();
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			return;
		}
		AActor val = sceneInteractionActor.CollisionActors.Get(0);
		AStaticMeshActor val2 = (AStaticMeshActor)(object)((val is AStaticMeshActor) ? val : null);
		if (val2 == null)
		{
			return;
		}
		UStaticMeshComponent staticMeshComponent = val2.StaticMeshComponent;
		if (((staticMeshComponent != null) ? staticMeshComponent.StaticMesh : null) == null)
		{
			return;
		}
		TArray<FTransform> val3 = new TArray<FTransform>();
		foreach (KeyValuePair<string, SceneInteractionActor> item in GeneratedActorMap)
		{
			SceneInteractionActor value = item.Value;
			Nullable val4 = ActorComp?.ActorTransform;
			FTransformDouble val5 = ((AActor)value).D_GetTransform();
			FTransformDouble value2 = val4.Value;
			FTransform val6 = UKismetMathLibrary.Conv_TransformDoubleToTransform(val5.GetRelativeTransform(ref value2));
			val3.Add(val6);
		}
		AActor val7 = ActorComp?.Owner;
		if (val7 != null)
		{
			UActorComponent componentByClass = val7.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
			UStaticMeshComponent val8 = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
			if (val8 != null)
			{
				UKuroStaticMeshLibrary.MergeSimpleCollisions(val2.StaticMeshComponent, ref val3);
				UStaticMeshComponent staticMeshComponent2 = val2.StaticMeshComponent;
				val8.SetStaticMesh((staticMeshComponent2 != null) ? staticMeshComponent2.StaticMesh : null);
			}
		}
		foreach (int needForwardTagId in NeedForwardTagIds)
		{
			TagComp.AddTagAddOrRemoveListener(needForwardTagId, OnGameplayTagChanged);
		}
	}

	protected override bool OnEnd()
	{
		foreach (int needForwardTagId in NeedForwardTagIds)
		{
			TagComp.RemoveTagAddOrRemoveListener(needForwardTagId, OnGameplayTagChanged);
		}
		foreach (KeyValuePair<string, SceneInteractionActor> item in GeneratedActorMap)
		{
			SceneInteractionActor value = item.Value;
			MultiInteractionActorController.Instance.AddWaitDestroyActor(value);
		}
		GeneratedActorMap.Clear();
		SceneInteractionLevel? sceneInteractionInfo = SceneInteractionInfo;
		if (sceneInteractionInfo != null)
		{
			AActor? mainActor = sceneInteractionInfo.MainActor;
			if (((mainActor != null) ? new bool?(((UnrealObject)mainActor).IsValid()) : ((bool?)null)) == true)
			{
				SceneInteractionActor actor = SceneInteractionInfo.MainActor as SceneInteractionActor;
				MultiInteractionActorController.Instance.AddWaitDestroyActor(actor);
			}
		}
		return true;
	}

	private void OnGameplayTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			foreach (KeyValuePair<string, SceneInteractionActor> item in GeneratedActorMap)
			{
				string key = item.Key;
				AddTagsByIndex(JigsawIndex.GenObjFromKey(key), tagId);
			}
			return;
		}
		foreach (KeyValuePair<string, SceneInteractionActor> item2 in GeneratedActorMap)
		{
			string key2 = item2.Key;
			RemoveTagsByIndex(JigsawIndex.GenObjFromKey(key2), tagId);
		}
	}

	private void GenerateActorInternal(JigsawIndex index, AActor actor)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		Vector val = GeneratedActorIndex2LocFunc(index);
		SceneInteractionActor newActor = UKuroStaticLibrary.SpawnActorFromAnother(actor, ActorComp.Owner) as SceneInteractionActor;
		SceneInteractionActor sceneInteractionActor = newActor;
		if (sceneInteractionActor == null || !((UnrealObject)sceneInteractionActor).IsValid())
		{
			return;
		}
		AttachToActorController.Instance.AttachToActor((AActor?)(object)newActor, ActorComp.Owner, EDetachType.DestroyExternal, "SceneItemMultiInteractionActorComponent.GenerateActorInternal", null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false, doAttach: false);
		FRotator val2 = actor.K2_GetActorRotation();
		FHitResult val3 = null;
		((AActor)newActor).D_K2_SetActorLocationAndRotation(val.ToUeVector(false), val2, false, ref val3, true);
		CacheActorMap.Clear();
		GenerateActorMap((AActor)(object)newActor);
		ProcessingNewActor(newActor);
		ResetActorOwner((AActor)(object)newActor, (AActor)(object)newActor);
		string indexKey = index.GetKey();
		GeneratedActorMap[indexKey] = newActor;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			UpdateSceneInteractionLevel(index);
			if (CacheTagsMaps.ContainsKey(indexKey))
			{
				List<int> collection = CacheTagsMaps[indexKey];
				CacheTagsMaps.Remove(indexKey);
				if (!GeneratedActorTagMap.TryGetValue(indexKey, out List<int> value))
				{
					value = new List<int>();
				}
				value.AddRange(collection);
				GeneratedActorTagMap[indexKey] = value;
			}
			if (GeneratedActorTagMap.TryGetValue(indexKey, out List<int> value2) && value2 != null)
			{
				foreach (int item in value2)
				{
					newActor.PlayExtraEffectOnTagsChange(GameplayTagUtils.GetGameplayTagById(item).Value);
					ChangeSceneInteractionEffectOnTagChanged(index, item, isAdd: true);
				}
			}
		}), (Stat)null, (string)null);
	}

	private EKuroSceneInteractionState GetCurrentState(IReadOnlyList<int> tags)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TMap<FGameplayTag, EKuroSceneInteractionState> 场景交互物状态列表 = ModelConfig.场景交互物状态列表;
		foreach (int tag in tags)
		{
			FGameplayTag value = GameplayTagUtils.GetGameplayTagById(tag).Value;
			if (场景交互物状态列表.Contains(value))
			{
				return 场景交互物状态列表.Get(value);
			}
		}
		return (EKuroSceneInteractionState)21;
	}

	private void GenerateActorMap(AActor actor)
	{
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			GenerateActorMap(val.Get(i));
		}
		if (actor.GetOwner() != null)
		{
			CacheActorMap[actor.GetOwner()] = actor;
		}
	}

	private void ProcessingNewActor(SceneInteractionActor actor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		List<EKuroSceneInteractionState> list = new List<EKuroSceneInteractionState>();
		Enumerator<EKuroSceneInteractionState, SSceneInteractionitem> enumerator = actor.States.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (item, _) = enumerator.Current;
				list.Add(item);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		foreach (EKuroSceneInteractionState item4 in list)
		{
			SSceneInteractionitem sSceneInteractionitem2 = actor.States.Get(item4);
			if ((UnrealScriptStructProxy)(object)sSceneInteractionitem2 == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			TArray<BP_EffectActor_C> effects = sSceneInteractionitem2.Effects;
			for (int i = 0; i < effects.Num(); i++)
			{
				BP_EffectActor_C bP_EffectActor_C = effects.Get(i);
				if (bP_EffectActor_C != null && CacheActorMap.TryGetValue((AActor)(object)bP_EffectActor_C, out AActor value))
				{
					BP_EffectActor_C bP_EffectActor_C2 = value as BP_EffectActor_C;
					effects.Set(i, ref bP_EffectActor_C2);
				}
			}
			TArray<AActor> actors = sSceneInteractionitem2.Actors;
			for (int j = 0; j < actors.Num(); j++)
			{
				AActor val2 = actors.Get(j);
				if (val2 != null && CacheActorMap.TryGetValue(val2, out AActor value2))
				{
					actors.Set(j, ref value2);
				}
			}
			TArray<AActor> hideActors = sSceneInteractionitem2.HideActors;
			for (int k = 0; k < hideActors.Num(); k++)
			{
				AActor val3 = hideActors.Get(k);
				if (val3 != null && CacheActorMap.TryGetValue(val3, out AActor value3))
				{
					hideActors.Set(k, ref value3);
				}
			}
			TArray<SSceneInteractionMaterialController> materialControllers = sSceneInteractionitem2.MaterialControllers;
			for (int l = 0; l < materialControllers.Num(); l++)
			{
				SSceneInteractionMaterialController sSceneInteractionMaterialController = materialControllers.Get(l);
				TArray<AActor> actors2 = sSceneInteractionMaterialController.Actors;
				for (int m = 0; m < actors2.Num(); m++)
				{
					AActor val4 = actors2.Get(m);
					if (val4 != null && CacheActorMap.TryGetValue(val4, out AActor value4))
					{
						actors2.Set(m, ref value4);
					}
				}
				materialControllers.Set(l, ref sSceneInteractionMaterialController);
			}
			TArray<SStateBasedEffect> stateBasedEffect = sSceneInteractionitem2.StateBasedEffect;
			for (int n = 0; n < stateBasedEffect.Num(); n++)
			{
				SStateBasedEffect sStateBasedEffect = stateBasedEffect.Get(n);
				BP_StateMachineEffectBase_C stateBasedEffect2 = sStateBasedEffect.StateBasedEffect;
				if (stateBasedEffect2 != null && CacheActorMap.TryGetValue((AActor)(object)stateBasedEffect2, out AActor value5))
				{
					BP_StateMachineEffectBase_C stateBasedEffect3 = value5 as BP_StateMachineEffectBase_C;
					sStateBasedEffect.StateBasedEffect = stateBasedEffect3;
				}
				stateBasedEffect.Set(n, ref sStateBasedEffect);
			}
			actor.States[item4] = sSceneInteractionitem2;
		}
		List<ESceneInteractionEffect> list2 = new List<ESceneInteractionEffect>();
		Enumerator<ESceneInteractionEffect, SScenePropertyEffect> enumerator3 = actor.Effects.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				var (item2, _) = enumerator3.Current;
				list2.Add(item2);
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		foreach (ESceneInteractionEffect item5 in list2)
		{
			SScenePropertyEffect sScenePropertyEffect2 = actor.Effects.Get(item5);
			if ((UnrealScriptStructProxy)(object)sScenePropertyEffect2 == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			TArray<AActor> actors3 = sScenePropertyEffect2.Material.Actors;
			for (int num = 0; num < actors3.Num(); num++)
			{
				AActor val5 = actors3.Get(num);
				if (val5 != null && CacheActorMap.TryGetValue(val5, out AActor value6))
				{
					actors3.Set(num, ref value6);
				}
			}
			if (sScenePropertyEffect2.Effect != null && CacheActorMap.TryGetValue((AActor)(object)sScenePropertyEffect2.Effect, out AActor value7))
			{
				BP_EffectActor_C effect = value7 as BP_EffectActor_C;
				sScenePropertyEffect2.Effect = effect;
			}
			actor.Effects[item5] = sScenePropertyEffect2;
		}
		List<FGameplayTag> list3 = new List<FGameplayTag>();
		Enumerator<FGameplayTag, SSceneInteractionTags> enumerator5 = actor.TagsAndCorrespondingEffects.GetEnumerator();
		try
		{
			while (enumerator5.MoveNext())
			{
				var (item3, _) = enumerator5.Current;
				list3.Add(item3);
			}
		}
		finally
		{
			((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
		}
		foreach (FGameplayTag item6 in list3)
		{
			SSceneInteractionTags sSceneInteractionTags2 = actor.TagsAndCorrespondingEffects.Get(item6);
			if ((UnrealScriptStructProxy)(object)sSceneInteractionTags2 == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			TArray<AActor> actors4 = sSceneInteractionTags2.Actors;
			for (int num2 = 0; num2 < actors4.Num(); num2++)
			{
				AActor val7 = actors4.Get(num2);
				if (val7 != null && CacheActorMap.TryGetValue(val7, out AActor value8))
				{
					actors4.Set(num2, ref value8);
				}
			}
			TArray<BP_EffectActor_C> effects2 = sSceneInteractionTags2.Effects;
			for (int num3 = 0; num3 < effects2.Num(); num3++)
			{
				BP_EffectActor_C bP_EffectActor_C3 = effects2.Get(num3);
				if (bP_EffectActor_C3 != null && CacheActorMap.TryGetValue((AActor)(object)bP_EffectActor_C3, out AActor value9))
				{
					BP_EffectActor_C bP_EffectActor_C4 = value9 as BP_EffectActor_C;
					effects2.Set(num3, ref bP_EffectActor_C4);
				}
			}
			TArray<AActor> hideActors2 = sSceneInteractionTags2.HideActors;
			for (int num4 = 0; num4 < hideActors2.Num(); num4++)
			{
				AActor val8 = hideActors2.Get(num4);
				if (val8 != null && CacheActorMap.TryGetValue(val8, out AActor value10))
				{
					hideActors2.Set(num4, ref value10);
				}
			}
			TArray<SSceneInteractionMaterialController> materialControllers2 = sSceneInteractionTags2.MaterialControllers;
			for (int num5 = 0; num5 < materialControllers2.Num(); num5++)
			{
				SSceneInteractionMaterialController sSceneInteractionMaterialController2 = materialControllers2.Get(num5);
				TArray<AActor> actors5 = sSceneInteractionMaterialController2.Actors;
				for (int num6 = 0; num6 < actors5.Num(); num6++)
				{
					AActor val9 = actors5.Get(num6);
					if (val9 != null && CacheActorMap.TryGetValue(val9, out AActor value11))
					{
						actors5.Set(num6, ref value11);
					}
				}
				materialControllers2.Set(num5, ref sSceneInteractionMaterialController2);
			}
			actor.TagsAndCorrespondingEffects[item6] = sSceneInteractionTags2;
		}
		InteractionDataMap[(AActor)(object)actor] = new InteractionData(actor.States, actor.Effects);
	}

	private void ResetActorOwner(AActor actor, AActor owner)
	{
		TArray<AActor> val = new TArray<AActor>();
		actor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			ResetActorOwner(val.Get(i), owner);
		}
		actor.Owner = owner;
	}

	public void InitGenerateInfo(string modelConfig, List<JigsawIndex> indexArray, Func<JigsawIndex, Vector> index2LocFunc, Dictionary<string, List<int>>? initTag = null, Action? onGeneratedFinish = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ModelConfig = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, modelConfig);
		OnGeneratedFinish = onGeneratedFinish;
		GeneratedActorIndexArray = indexArray;
		GeneratedActorIndex2LocFunc = index2LocFunc;
		if (initTag != null)
		{
			GeneratedActorTagMap = initTag;
		}
		InitLevelDynamic(ActorComp.ActorLocation, ActorComp.ActorRotation);
		IsInit = true;
	}

	public void InitLevelDynamic(FVectorDouble location, FRotator rotation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = GlobalData.World;
		string text = ((object)ModelConfig.场景交互物.AssetPathName/*cast due to constrained. prefix*/).ToString();
		if (text.Contains('.'))
		{
			text = text.Split('.')[0];
		}
		bool flag = false;
		ULevelStreamingDynamic val = ULevelStreamingDynamic.LoadLevelInstance((UObject)(object)world, text, location.ToVector(), rotation, ref flag, "", default(TSubclassOf<ULevelStreamingDynamic>));
		FGameplayTag value = GameplayTagUtils.GetGameplayTagById(DefaultTagId).Value;
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<FGameplayTag, EKuroSceneInteractionState>((IReadOnlyDictionary<FGameplayTag, EKuroSceneInteractionState>)ModelConfig.场景交互物状态列表, value);
		if (flag && val != null)
		{
			SceneInteractionInfo = new SceneInteractionLevel();
			SceneInteractionInfo.Init(val, text, location, rotation, -1, valueOrNull, SetupSceneInteractionWhenLoadCompleted, afterLoadVisible: true);
		}
	}

	private void SetupSceneInteractionWhenLoadCompleted()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionInfo.AttachToActor(ActorComp.Owner);
		TArray<AActor> allActorsInLevel = SceneInteractionInfo.GetAllActorsInLevel();
		if (allActorsInLevel != null)
		{
			Enumerator<AActor> enumerator = allActorsInLevel.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AActor current = enumerator.Current;
					AStaticMeshActor val = (AStaticMeshActor)(object)((current is AStaticMeshActor) ? current : null);
					if (val != null)
					{
						((AActor)val).Tags.Add(CharacterNameDefines.Instance.NO_SLIDE);
						UStaticMeshComponent staticMeshComponent = val.StaticMeshComponent;
						if (staticMeshComponent != null)
						{
							((UPrimitiveComponent)staticMeshComponent).SetReceivesDecals(false);
						}
						((AActor)val).SetActorHiddenInGame(true);
						((AActor)val).SetActorEnableCollision(false);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (!((EntityComponent)this).Active)
		{
			NeedGenWhenEnable = true;
		}
		else if (GeneratedActorIndexArray != null)
		{
			ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, SplitFrameGenerateActor);
		}
	}

	protected override void OnEnable()
	{
		if (NeedGenWhenEnable && GeneratedActorIndexArray != null)
		{
			ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, SplitFrameGenerateActor);
			NeedGenWhenEnable = false;
		}
	}

	private void SplitFrameGenerateActor(float delta)
	{
		int i = 0;
		if (GeneratedActorIndexArray == null)
		{
			ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
			return;
		}
		for (; i < 3; i++)
		{
			if (GeneratedActorIndexArray.Count <= 0)
			{
				AfterFinishGenerateActor();
				ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
				break;
			}
			JigsawIndex index = GeneratedActorIndexArray[0];
			GeneratedActorIndexArray.RemoveAt(0);
			GenerateActorInternal(index, SceneInteractionInfo.MainActor);
		}
	}

	public bool IsChildrenActor(AActor actor)
	{
		if (actor.Owner != null)
		{
			return InteractionDataMap.ContainsKey(actor.Owner);
		}
		return false;
	}

	public SceneInteractionActor? GetInteractionActorByIndex(JigsawIndex index)
	{
		if (!GeneratedActorMap.TryGetValue(index.GetKey(), out SceneInteractionActor value))
		{
			return null;
		}
		return value;
	}

	public void AddTagsByIndex(JigsawIndex index, List<int> tags)
	{
		AddTagsByIndexInternal(index, tags);
	}

	public void AddTagsByIndex(JigsawIndex index, int tags)
	{
		AddTagsByIndexInternal(index, tags);
	}

	private void AddTagsByIndexInternal(JigsawIndex index, object tags)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor sceneInteractionActor = (GeneratedActorMap.ContainsKey(index.GetKey()) ? GeneratedActorMap[index.GetKey()] : null);
		if ((sceneInteractionActor == null || !((UnrealObject)sceneInteractionActor).IsValid()) && GenerateFinish)
		{
			return;
		}
		Dictionary<string, List<int>> dictionary = (GenerateFinish ? GeneratedActorTagMap : CacheTagsMaps);
		if (!dictionary.TryGetValue(index.GetKey(), out var value))
		{
			value = new List<int>();
			dictionary[index.GetKey()] = value;
		}
		if (tags is IEnumerable<int> enumerable)
		{
			foreach (int item in enumerable)
			{
				if (!value.Contains(item))
				{
					value.Add(item);
					if (GenerateFinish)
					{
						sceneInteractionActor.PlayExtraEffectOnTagsChange(GameplayTagUtils.GetGameplayTagById(item).Value);
						ChangeSceneInteractionEffectOnTagChanged(index, item, isAdd: true);
					}
				}
			}
		}
		else if (tags is int num && !value.Contains(num))
		{
			value.Add(num);
			if (GenerateFinish)
			{
				sceneInteractionActor.PlayExtraEffectOnTagsChange(GameplayTagUtils.GetGameplayTagById(num).Value);
				ChangeSceneInteractionEffectOnTagChanged(index, num, isAdd: true);
			}
		}
		if (GenerateFinish)
		{
			UpdateSceneInteractionLevel(index);
		}
	}

	public void RemoveTagsByIndex(JigsawIndex index, List<int> tags)
	{
		RemoveTagsByIndexInternal(index, tags);
	}

	public void RemoveTagsByIndex(JigsawIndex index, int tags)
	{
		RemoveTagsByIndexInternal(index, tags);
	}

	private void RemoveTagsByIndexInternal(JigsawIndex index, object tags)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionActor sceneInteractionActor = (GeneratedActorMap.ContainsKey(index.GetKey()) ? GeneratedActorMap[index.GetKey()] : null);
		if ((sceneInteractionActor == null || !((UnrealObject)sceneInteractionActor).IsValid()) && GenerateFinish)
		{
			return;
		}
		Dictionary<string, List<int>> dictionary = (GenerateFinish ? GeneratedActorTagMap : CacheTagsMaps);
		if (!dictionary.TryGetValue(index.GetKey(), out var value))
		{
			value = new List<int>();
			dictionary[index.GetKey()] = value;
		}
		if (tags is IEnumerable<int> enumerable)
		{
			foreach (int item in enumerable)
			{
				if (value.Contains(item))
				{
					value.Remove(item);
					if (GenerateFinish)
					{
						sceneInteractionActor.StopExtraEffectOnTagsChange(GameplayTagUtils.GetGameplayTagById(item).Value);
						ChangeSceneInteractionEffectOnTagChanged(index, item, isAdd: false);
					}
				}
			}
		}
		else if (tags is int num && value.Contains(num))
		{
			value.Remove(num);
			if (GenerateFinish)
			{
				sceneInteractionActor.StopExtraEffectOnTagsChange(GameplayTagUtils.GetGameplayTagById(num).Value);
				ChangeSceneInteractionEffectOnTagChanged(index, num, isAdd: false);
			}
		}
		if (GenerateFinish)
		{
			UpdateSceneInteractionLevel(index);
		}
	}

	public bool HasTagByIndex(JigsawIndex index, int tag)
	{
		if (!(GenerateFinish ? GeneratedActorTagMap : CacheTagsMaps).TryGetValue(index.GetKey(), out List<int> value))
		{
			return false;
		}
		return value.Contains(tag);
	}

	private void ChangeSceneInteractionEffectOnTagChanged(JigsawIndex index, int tagId, bool isAdd)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, ESceneInteractionEffect> dictionary = SceneInteractionEffectMap.GetValueOrDefault(index.GetKey());
		SceneInteractionActor sceneInteractionActor = GeneratedActorMap[index.GetKey()];
		ESceneInteractionEffect value2;
		if (isAdd)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, ESceneInteractionEffect>();
				SceneInteractionEffectMap[index.GetKey()] = dictionary;
			}
			if (!dictionary.ContainsKey(tagId))
			{
				FGameplayTag value = GameplayTagUtils.GetGameplayTagById(tagId).Value;
				if (ModelConfig.场景交互物特效列表.Contains(value))
				{
					TEnumAsByte<ESceneInteractionEffect> val = ModelConfig.场景交互物特效列表.Get(value);
					sceneInteractionActor.PlayIndependentEffect(TEnumAsByte<ESceneInteractionEffect>.op_Implicit(val));
					dictionary[tagId] = TEnumAsByte<ESceneInteractionEffect>.op_Implicit(val);
				}
			}
		}
		else if (dictionary != null && dictionary.Count != 0 && dictionary.Remove(tagId, out value2))
		{
			sceneInteractionActor.EndIndependentEffect(value2);
			sceneInteractionActor.PlayIndependentEndEffect(value2);
		}
	}

	private void UpdateSceneInteractionLevel(JigsawIndex index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		string key = index.GetKey();
		SceneInteractionActor sceneInteractionActor = GeneratedActorMap[key];
		IReadOnlyList<int> readOnlyList = Array.Empty<int>();
		EKuroSceneInteractionState val = (EKuroSceneInteractionState)21;
		if (GeneratedActorTagMap.TryGetValue(key, out List<int> value))
		{
			readOnlyList = value;
		}
		if (readOnlyList.Count > 0)
		{
			val = GetCurrentState(readOnlyList);
		}
		if ((int)val == 21)
		{
			FGameplayTag value2 = GameplayTagUtils.GetGameplayTagById(DefaultTagId).Value;
			val = (EKuroSceneInteractionState)(((Nullable)DictionaryExtension.GetValueOrNull<FGameplayTag, EKuroSceneInteractionState>((IReadOnlyDictionary<FGameplayTag, EKuroSceneInteractionState>)ModelConfig.场景交互物状态列表, value2)) ?? 21);
		}
		sceneInteractionActor.SetState(val, needTransition: true, jumpToEnd: false);
	}

	public void DynamicRemoveActorByIndex(JigsawIndex index)
	{
		if (!GenerateFinish)
		{
			DynamicOperateWaitQueue.Push(new WaitQueueData(DynamicRemoveActorByIndex, index, new List<int>()));
			return;
		}
		string key = index.GetKey();
		SceneInteractionActor valueOrDefault = GeneratedActorMap.GetValueOrDefault(key);
		if (valueOrDefault != null)
		{
			GeneratedActorMap.Remove(key);
			valueOrDefault.DestroySelf();
		}
	}

	public void DynamicAddActorByIndex(JigsawIndex index, List<int> tagIds)
	{
		if (!GenerateFinish)
		{
			DynamicOperateWaitQueue.Push(new WaitQueueData(DynamicAddActorByIndex, index, tagIds));
			return;
		}
		string key = index.GetKey();
		if (!GeneratedActorTagMap.TryGetValue(key, out List<int> value))
		{
			value = new List<int>();
		}
		value.AddRange(tagIds);
		GeneratedActorTagMap[key] = value;
		GenerateActorInternal(index, SceneInteractionInfo.MainActor);
	}

	public bool GetIsInit()
	{
		return IsInit;
	}

	public bool GetIsFinish()
	{
		return GenerateFinish;
	}

	public void SetIsFinish(bool value)
	{
		GenerateFinish = value;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemMultiInteractionActorComponent sceneItemMultiInteractionActorComponent = (SceneItemMultiInteractionActorComponent)(object)componentTemplate;
		if (sceneItemMultiInteractionActorComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)sceneItemMultiInteractionActorComponent.ModelConfig == (UnrealScriptStructProxy)null)
		{
			ModelConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ModelConfig), "ModelConfig"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.OnGeneratedFinish == null)
		{
			OnGeneratedFinish = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnGeneratedFinish), "OnGeneratedFinish"))
		{
			return false;
		}
		IsInit = sceneItemMultiInteractionActorComponent.IsInit;
		GenerateFinish = sceneItemMultiInteractionActorComponent.GenerateFinish;
		if (sceneItemMultiInteractionActorComponent.SceneInteractionInfo == null)
		{
			SceneInteractionInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneInteractionInfo), "SceneInteractionInfo"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.GeneratedActorIndexArray == null)
		{
			GeneratedActorIndexArray = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GeneratedActorIndexArray), "GeneratedActorIndexArray"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.CacheTagsMaps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheTagsMaps), "CacheTagsMaps"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.GeneratedActorIndex2LocFunc == null)
		{
			GeneratedActorIndex2LocFunc = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GeneratedActorIndex2LocFunc), "GeneratedActorIndex2LocFunc"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.CacheActorMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheActorMap), "CacheActorMap"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.InteractionDataMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractionDataMap), "InteractionDataMap"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.GeneratedActorMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GeneratedActorMap), "GeneratedActorMap"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.GeneratedActorTagMap == null)
		{
			GeneratedActorTagMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GeneratedActorTagMap), "GeneratedActorTagMap"))
		{
			return false;
		}
		if (sceneItemMultiInteractionActorComponent.SceneInteractionEffectMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneInteractionEffectMap), "SceneInteractionEffectMap"))
		{
			return false;
		}
		NeedGenWhenEnable = sceneItemMultiInteractionActorComponent.NeedGenWhenEnable;
		if (sceneItemMultiInteractionActorComponent.DynamicOperateWaitQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DynamicOperateWaitQueue), "DynamicOperateWaitQueue"))
		{
			return false;
		}
		return true;
	}

	static SceneItemMultiInteractionActorComponent()
	{
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物.被控中表现"];
		num2++;
		span[num2] = GameplayTagDefine.EGameplayTagId["关卡.Common.状态.销毁"];
		NeedForwardTagIds = list;
	}
}
