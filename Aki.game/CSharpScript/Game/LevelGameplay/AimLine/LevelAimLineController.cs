using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.PathLine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.AimLine;

[Controller(0)]
public class LevelAimLineController : ControllerBase
{
	private const int UPDATE_MESH_INTERVAL = 1000;

	private const string DATA_PATH = "/Game/Aki/Effect/MaterialController/ItemMaterial/DA_Fx_ActorItem_Scanning.DA_Fx_ActorItem_Scanning";

	private readonly FName sightingTag = new FName("Manipulate_Targeted");

	private BP_Miaozhunxian_C? Actor;

	private USplineComponent? SplineComp;

	private int? InstructionEffect;

	private bool IsPlaying;

	private bool IsShowMesh;

	private double LastTraceTime;

	private BP_Miaozhunxian_Bullet_C? BulletActor;

	private List<AActor> ModifyMatActors = new List<AActor>();

	private List<AActor> NeedModifyMatActors = new List<AActor>();

	private readonly Dictionary<AActor, int> ActorMatDataHandleMap = new Dictionary<AActor, int>();

	private List<EntityHandle> AddTagEntities = new List<EntityHandle>();

	private List<EntityHandle> NeedAddTagEntities = new List<EntityHandle>();

	private ItemMaterialControllerActorData? MatData;

	private static LevelAimLineController? _Instance;

	public static LevelAimLineController Instance => _Instance;

	protected override bool OnInit()
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_Miaozhunxian_C", (Action)(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			Actor = ActorSystem.Instance.Get(BP_Miaozhunxian_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Miaozhunxian_C;
			if (Actor != null && ((UnrealObject)Actor).IsValid())
			{
				UActorComponent componentByClass = ((AActor)Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
				SplineComp = (USplineComponent?)(object)((componentByClass is USplineComponent) ? componentByClass : null);
				Actor.Init();
			}
		}), "js_undefined");
		ResourceSystem.Instance.LoadTypeAsync("BP_Miaozhunxian_Bullet_C", (Action)(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			BulletActor = ActorSystem.Instance.Get(BP_Miaozhunxian_Bullet_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Miaozhunxian_Bullet_C;
			if (BulletActor != null && ((UnrealObject)BulletActor).IsValid())
			{
				((AActor)BulletActor).OnActorBeginOverlap.Add((Action<AActor, AActor>)BeginOverlap);
			}
		}), "js_undefined");
		ResourceSystem.Instance.LoadAsync<ItemMaterialControllerActorData>("/Game/Aki/Effect/MaterialController/ItemMaterial/DA_Fx_ActorItem_Scanning.DA_Fx_ActorItem_Scanning", (Action<ItemMaterialControllerActorData, string>)((ItemMaterialControllerActorData? asset, string _) =>
		{
			MatData = asset;
		}), 100, "js_undefined");
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnClear()
	{
		StopInstructionEffect();
		if (Actor != null && ((UnrealObject)Actor).IsValid())
		{
			ActorSystem.Instance.Put("LevelAimLineController.OnClear1", (AActor)(object)Actor, (TClearFunction)null);
		}
		if (BulletActor != null && ((UnrealObject)BulletActor).IsValid())
		{
			ActorSystem.Instance.Put("LevelAimLineController.OnClear2", (AActor)(object)BulletActor, (TClearFunction)null);
		}
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		return true;
	}

	public bool PlayEffect(string? effectPath = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying)
		{
			return false;
		}
		IsPlaying = true;
		if (string.IsNullOrEmpty(effectPath))
		{
			IsShowMesh = true;
			Actor.ShowMesh();
		}
		else
		{
			IsShowMesh = false;
			InstructionEffect = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), effectPath, "[LevelAimLineController.PlayEffect]", new EffectContext(null, (UObject?)(object)Actor));
			if (!EffectSystem.Instance.IsValid(InstructionEffect.GetValueOrDefault()))
			{
				return false;
			}
			EffectSystem.Instance.GetEffectActor(InstructionEffect.Value).K2_AttachToActor((AActor?)(object)Actor, (Nullable)null, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
		}
		return true;
	}

	public bool StopEffect()
	{
		if (!IsPlaying)
		{
			return false;
		}
		IsPlaying = false;
		if (IsShowMesh)
		{
			Actor.HideMesh();
		}
		else
		{
			StopInstructionEffect();
		}
		ClearTagOrMat();
		return true;
	}

	private void StopInstructionEffect()
	{
		int? instructionEffect = InstructionEffect;
		if (instructionEffect.HasValue)
		{
			int valueOrDefault = instructionEffect.GetValueOrDefault();
			EffectSystem.Instance.StopEffectById(valueOrDefault, "[LevelAimLineController.StopEffect]", immediately: true);
			InstructionEffect = null;
		}
	}

	public bool UpdatePoints(List<Vector> points, EAimLineType type)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		if (points == null || points.Count <= 0)
		{
			return false;
		}
		Vector val = points[0];
		Vector val2 = Vector.Create();
		((AActor)Actor).D_K2_SetActorLocation(val.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, true);
		TArray<FSplinePoint> val3 = new TArray<FSplinePoint>();
		ESplinePointType val4 = (ESplinePointType)5;
		val4 = ((type != EAimLineType.Line) ? ((ESplinePointType)1) : ((ESplinePointType)0));
		for (int i = 0; i < points.Count; i++)
		{
			points[i].Subtraction(val, val2);
			FSplinePoint val5 = new FSplinePoint
			{
				InputKey = i,
				Position = val2.ToUeVectorOld(),
				ArriveTangent = points[(i == 0) ? i : (i - 1)].ToUeVectorOld(),
				LeaveTangent = points[(i == points.Count - 1) ? i : (i + 1)].ToUeVectorOld(),
				Scale = Vector.OneVector,
				Type = TEnumAsByte<ESplinePointType>.op_Implicit(val4)
			};
			val3.Add(val5);
		}
		SplineComp.ClearSplinePoints(true);
		SplineComp.AddPoints(ref val3, true);
		SplineComp.UpdateSpline();
		Actor.UpdateMesh();
		if (Time.Instance.WorldTime - LastTraceTime > 1000.0)
		{
			LastTraceTime = Time.Instance.WorldTime;
			CheckCollision();
		}
		return true;
	}

	private void BeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (otherActor.Tags.Contains(sightingTag))
		{
			if (!NeedModifyMatActors.Contains(otherActor))
			{
				NeedModifyMatActors.Add(otherActor);
			}
			return;
		}
		EntityHandle entityByActor = SceneInteractionModel.Instance.GetEntityByActor(otherActor);
		if (entityByActor != null)
		{
			SceneItemHitComponent component = ((Entity)entityByActor.Entity).GetComponent<SceneItemHitComponent>();
			if (component != null && ((EntityComponent)component).Valid && !NeedAddTagEntities.Contains(entityByActor))
			{
				NeedAddTagEntities.Add(entityByActor);
			}
		}
	}

	private void CheckCollision()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		((AActor)BulletActor).D_K2_SetActorLocation(((AActor)Actor).D_K2_GetActorLocation(), true, ref WorldGlobal.SweepHitResult, false);
		float num = SplineComp.GetSplineLength() / (Actor.SamplingNum - 1f);
		for (int i = 0; (float)i < Actor.SamplingNum; i++)
		{
			FVectorDouble val = SplineComp.D_GetLocationAtDistanceAlongSpline((float)(i + 1) * num, (ESplineCoordinateSpace)1);
			((AActor)BulletActor).D_K2_SetActorLocation(val, true, ref WorldGlobal.SweepHitResult, false);
		}
		List<AActor> list = new List<AActor>();
		foreach (AActor modifyMatActor in ModifyMatActors)
		{
			if (!NeedModifyMatActors.Contains(modifyMatActor))
			{
				list.Add(modifyMatActor);
			}
		}
		foreach (AActor item in list)
		{
			if (ActorMatDataHandleMap.TryGetValue(item, out var value))
			{
				ItemMaterialManager.Instance.DisableActorData(value);
				ActorMatDataHandleMap.Remove(item);
			}
		}
		List<AActor> list2 = new List<AActor>();
		foreach (AActor needModifyMatActor in NeedModifyMatActors)
		{
			if (!ModifyMatActors.Contains(needModifyMatActor))
			{
				list2.Add(needModifyMatActor);
			}
		}
		foreach (AActor item2 in list2)
		{
			int value2 = ItemMaterialManager.Instance.AddMaterialData(item2, MatData);
			ActorMatDataHandleMap[item2] = value2;
		}
		ModifyMatActors = NeedModifyMatActors;
		NeedModifyMatActors = new List<AActor>();
		List<EntityHandle> list3 = new List<EntityHandle>();
		foreach (EntityHandle addTagEntity in AddTagEntities)
		{
			if (!NeedAddTagEntities.Contains(addTagEntity))
			{
				list3.Add(addTagEntity);
			}
		}
		foreach (EntityHandle item3 in list3)
		{
			if (item3 != null && item3.Valid)
			{
				((Entity)item3.Entity).GetComponent<SceneItemPropertyComponent>().SetIsBeingTargeted(value: false);
			}
		}
		List<EntityHandle> list4 = new List<EntityHandle>();
		foreach (EntityHandle needAddTagEntity in NeedAddTagEntities)
		{
			if (!AddTagEntities.Contains(needAddTagEntity))
			{
				list4.Add(needAddTagEntity);
			}
		}
		foreach (EntityHandle item4 in list4)
		{
			if (item4 != null && item4.Valid)
			{
				((Entity)item4.Entity).GetComponent<SceneItemPropertyComponent>().SetIsBeingTargeted(value: true);
			}
		}
		AddTagEntities = NeedAddTagEntities;
		NeedAddTagEntities = new List<EntityHandle>();
	}

	private void ClearTagOrMat()
	{
		foreach (EntityHandle addTagEntity in AddTagEntities)
		{
			if (addTagEntity != null && addTagEntity.Valid)
			{
				((Entity)addTagEntity.Entity).GetComponent<SceneItemPropertyComponent>().SetIsBeingTargeted(value: false);
			}
		}
		foreach (AActor modifyMatActor in ModifyMatActors)
		{
			if (ActorMatDataHandleMap.TryGetValue(modifyMatActor, out var value))
			{
				ItemMaterialManager.Instance.DisableActorData(value);
				ActorMatDataHandleMap.Remove(modifyMatActor);
			}
		}
	}

	private void OnWorldDone()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null || !((UnrealObject)Actor).IsValid())
		{
			Actor = ActorSystem.Instance.Get(BP_Miaozhunxian_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Miaozhunxian_C;
			UActorComponent componentByClass = ((AActor)Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
			SplineComp = (USplineComponent?)(object)((componentByClass is USplineComponent) ? componentByClass : null);
			Actor.Init();
		}
		if (BulletActor == null || !((UnrealObject)BulletActor).IsValid())
		{
			BulletActor = ActorSystem.Instance.Get(BP_Miaozhunxian_Bullet_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Miaozhunxian_Bullet_C;
			((AActor)BulletActor).OnActorBeginOverlap.Add((Action<AActor, AActor>)BeginOverlap);
		}
	}

	public static LevelAimLineController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LevelAimLineController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelAimLineController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LevelAimLineController()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
