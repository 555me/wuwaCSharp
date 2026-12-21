using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.GamePlay.Portal;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Portal;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[Controller(0)]
public class PortalController : ControllerBase
{
	public class PortalPairParams(FTransformDouble trans, FTransformDouble pairTrans, AActor owner, AActor pairOwner, Vector portalBounds, Vector pairPortalBounds)
	{
		public BP_KuroPortalCapture_C? ACapture;

		public BP_KuroPortalCapture_C? BCapture;

		public readonly FTransformDouble Trans = trans;

		public FTransformDouble PairTrans = pairTrans;

		public AActor Owner = owner;

		public AActor PairOwner = pairOwner;

		public Vector PortalBounds = portalBounds;

		public Vector PairPortalBounds = pairPortalBounds;
	}

	private const string PORTAL_DEBUG_KEY = "Portal";

	private readonly List<long?> DynamicCreatureDataIds = new List<long?>();

	private readonly Dictionary<long, PortalPairParams> StaticPortalPairsCache = new Dictionary<long, PortalPairParams>();

	private readonly Stack<long> StaticPortalPairsStack = new Stack<long>();

	private long? CurrentActivatedPortalId;

	private bool HasDynamicPortal;

	private static PortalController? _Instance;

	public static PortalController Instance => _Instance;

	public void RegisterPair(long entityId, PortalPairParams paramsObj, bool isDynamic = false, bool isAddToCache = true)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		if (PortalModel.Instance.GetPortal(entityId) != null || (isDynamic && HasDynamicPortal))
		{
			return;
		}
		EntityHandle? entity = CreatureModel.Instance.GetEntity(entityId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
		}
		SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
		EntityHandle? entity3 = CreatureModel.Instance.GetEntity(sceneItemPortalComponent?.GetPairCreatureDataId() ?? 0);
		object obj2;
		if (entity3 == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity4 = entity3.Entity;
			obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<SceneItemPortalComponent>() : null);
		}
		SceneItemPortalComponent sceneItemPortalComponent2 = (SceneItemPortalComponent)obj2;
		if (sceneItemPortalComponent == null || sceneItemPortalComponent2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("IsDynamic", isDynamic);
			buffer[2] = ("IsAddToCache", isAddToCache);
			buffer[3] = ("APortalComp Valid", sceneItemPortalComponent != null);
			buffer[4] = ("BPortalComp Valid", sceneItemPortalComponent2 != null);
			instance.Error((ELogModule)76, (ELogAuthor)40, "传送门: RegisterPair出错，PortalComp找不到", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!HasDynamicPortal)
		{
			long? currentActivatedPortalId = CurrentActivatedPortalId;
			if (currentActivatedPortalId.HasValue && currentActivatedPortalId.GetValueOrDefault() != 0L)
			{
				UnRegisterPair(CurrentActivatedPortalId.Value, isDynamic: false, isRemoveFromCache: false);
			}
		}
		if (!isDynamic & isAddToCache)
		{
			StaticPortalPairsCache[entityId] = paramsObj;
			StaticPortalPairsStack.Delete(entityId);
			StaticPortalPairsStack.Push(entityId);
		}
		if (isDynamic || !HasDynamicPortal)
		{
			if (isDynamic)
			{
				HasDynamicPortal = true;
			}
			CurrentActivatedPortalId = entityId;
			FTransformDouble val = new FTransformDouble();
			FVectorDouble location = paramsObj.Trans.GetLocation();
			val.SetLocation(ref location);
			BP_Portal_C bpPortalActor = PortalModel.Instance.GetBpPortalActor();
			((AActor)bpPortalActor).D_K2_SetActorLocation(val.GetLocation(), false, ref WorldGlobal.SweepHitResult, true);
			bpPortalActor.SetPortal1Transform(paramsObj.Trans, paramsObj.Owner.D_GetTransform());
			bpPortalActor.SetPortal2Transform(paramsObj.PairTrans, paramsObj.PairOwner.D_GetTransform());
			bpPortalActor.SetPortal1Bounds(paramsObj.PortalBounds.ToUeVectorOld());
			bpPortalActor.SetPortal2Bounds(paramsObj.PairPortalBounds.ToUeVectorOld());
			TArray<AActor> val2 = new TArray<AActor>();
			TArray<AActor> ForceShowActors = sceneItemPortalComponent2.GetPairCaptureForceShowActors() ?? val2;
			TArray<AActor> ForceShowActors2 = sceneItemPortalComponent.GetPairCaptureForceShowActors() ?? val2;
			TArray<AActor> HiddenActors = sceneItemPortalComponent2.GetPairCaptureIgnoredActors() ?? val2;
			TArray<AActor> HiddenActors2 = sceneItemPortalComponent.GetPairCaptureIgnoredActors() ?? val2;
			bpPortalActor.SetCaptureShowingActors(IsCapture1: true, ref HiddenActors, ref ForceShowActors);
			bpPortalActor.SetCaptureShowingActors(IsCapture1: false, ref HiddenActors2, ref ForceShowActors2);
			bpPortalActor.SetCaptureMaxViewDistance(IsCapture1: true, sceneItemPortalComponent2.GetPairCaptureMaxViewDistance());
			bpPortalActor.SetCaptureMaxViewDistance(IsCapture1: false, sceneItemPortalComponent.GetPairCaptureMaxViewDistance());
			bpPortalActor.SetCaptureShowFlags(IsCapture1: true, sceneItemPortalComponent2.GetPairCaptureShowFlags() ?? new TMap<string, bool>());
			bpPortalActor.SetCaptureShowFlags(IsCapture1: false, sceneItemPortalComponent.GetPairCaptureShowFlags() ?? new TMap<string, bool>());
			bpPortalActor.EnablePortal1Rendering();
			bpPortalActor.EnablePortal2Rendering();
			sceneItemPortalComponent.PortalCapture?.SetPair((AActor?)(object)sceneItemPortalComponent2.PortalCapture);
			sceneItemPortalComponent2.PortalCapture?.SetPair((AActor?)(object)sceneItemPortalComponent.PortalCapture);
			PortalModel.Instance.AddPortalPair(entityId, bpPortalActor);
			sceneItemPortalComponent.AfterRegisterPair();
			sceneItemPortalComponent2.AfterRegisterPair();
			if (SundryModel.Instance.GetModuleDebugLevel("Portal") > 0)
			{
				bpPortalActor.EnableDebugCamera1 = true;
				bpPortalActor.EnableDebugCamera2 = true;
			}
		}
	}

	public void UnRegisterPair(long entityId, bool isDynamic = false, bool isRemoveFromCache = true, bool registerNewFromCache = false)
	{
		BP_Portal_C portal = PortalModel.Instance.GetPortal(entityId);
		if (portal != null)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(entityId);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
			}
			SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
			EntityHandle? entity3 = CreatureModel.Instance.GetEntity(sceneItemPortalComponent?.GetPairCreatureDataId() ?? 0);
			object obj2;
			if (entity3 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity4 = entity3.Entity;
				obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<SceneItemPortalComponent>() : null);
			}
			portal.DisablePortal1Rendering();
			portal.DisablePortal2Rendering();
			TArray<AActor> HiddenActors = new TArray<AActor>();
			portal.SetCaptureShowingActors(IsCapture1: true, ref HiddenActors, ref HiddenActors);
			portal.SetCaptureShowingActors(IsCapture1: false, ref HiddenActors, ref HiddenActors);
			portal.SetCaptureMaxViewDistance(IsCapture1: true, 0f);
			portal.SetCaptureMaxViewDistance(IsCapture1: false, 0f);
			PortalModel.Instance.RemovePortalPair(entityId);
			sceneItemPortalComponent?.PortalCapture?.SetPair(null);
			((SceneItemPortalComponent)obj2)?.PortalCapture?.SetPair(null);
			sceneItemPortalComponent?.AfterUnRegisterPair();
			((SceneItemPortalComponent)obj2)?.AfterUnRegisterPair();
			if (isDynamic)
			{
				HasDynamicPortal = false;
			}
			CurrentActivatedPortalId = null;
			if (isRemoveFromCache && !isDynamic)
			{
				RemoveStaticPortalCache(entityId);
			}
			if (registerNewFromCache)
			{
				TryRegisterStaticPortalFromCache();
			}
		}
	}

	public void RemoveStaticPortalCache(long entityId)
	{
		if (entityId != 0L)
		{
			StaticPortalPairsCache.Remove(entityId);
			StaticPortalPairsStack.Delete(entityId);
		}
	}

	private void TryRegisterStaticPortalFromCache()
	{
		while (!StaticPortalPairsStack.Empty)
		{
			long num = StaticPortalPairsStack.Peek();
			if (num == 0L)
			{
				StaticPortalPairsStack.Pop();
				continue;
			}
			if (!StaticPortalPairsCache.TryGetValue(num, out PortalPairParams value))
			{
				StaticPortalPairsStack.Delete(num);
				continue;
			}
			EntityHandle? entity = CreatureModel.Instance.GetEntity(num);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
			}
			SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
			EntityHandle? entity3 = CreatureModel.Instance.GetEntity(sceneItemPortalComponent?.GetPairCreatureDataId() ?? 0);
			object obj2;
			if (entity3 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity4 = entity3.Entity;
				obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<SceneItemPortalComponent>() : null);
			}
			SceneItemPortalComponent sceneItemPortalComponent2 = (SceneItemPortalComponent)obj2;
			if (sceneItemPortalComponent != null && ((EntityComponent)sceneItemPortalComponent).Active && sceneItemPortalComponent2 != null && ((EntityComponent)sceneItemPortalComponent2).Active && sceneItemPortalComponent.CanRegisterPortal() && sceneItemPortalComponent2.CanRegisterPortal())
			{
				AActor owner = value.Owner;
				if (owner != null && ((UnrealObject)owner).IsValid())
				{
					AActor pairOwner = value.PairOwner;
					if (pairOwner != null && ((UnrealObject)pairOwner).IsValid())
					{
						RegisterPair(num, value, isDynamic: false, isAddToCache: false);
						break;
					}
				}
			}
			RemoveStaticPortalCache(num);
		}
	}

	public void RegisterDynamicPortals()
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		if (DynamicCreatureDataIds.Count < 2)
		{
			return;
		}
		long? num = DynamicCreatureDataIds[0];
		if (!num.HasValue || num.GetValueOrDefault() == 0L)
		{
			return;
		}
		num = DynamicCreatureDataIds[1];
		if (!num.HasValue || num.GetValueOrDefault() == 0L)
		{
			return;
		}
		if (HasDynamicPortal)
		{
			num = CurrentActivatedPortalId;
			if (num.HasValue && num.GetValueOrDefault() != 0L)
			{
				EntityHandle? entity = CreatureModel.Instance.GetEntity(CurrentActivatedPortalId.Value);
				object obj;
				if (entity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity2 = entity.Entity;
					obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
				}
				SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
				if (CurrentActivatedPortalId == DynamicCreatureDataIds[0] && sceneItemPortalComponent?.GetPairCreatureDataId() == DynamicCreatureDataIds[1])
				{
					return;
				}
				UnRegisterDynamicPortals();
			}
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(DynamicCreatureDataIds[0].Value)?.Entity;
		SceneItemPortalComponent sceneItemPortalComponent2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemPortalComponent>() : null);
		WorldEntity worldEntity2 = CreatureModel.Instance.GetEntity(DynamicCreatureDataIds[1].Value)?.Entity;
		SceneItemPortalComponent sceneItemPortalComponent3 = ((worldEntity2 != null) ? ((Entity)worldEntity2).GetComponent<SceneItemPortalComponent>() : null);
		if (sceneItemPortalComponent2 != null && sceneItemPortalComponent2.CanRegisterPortal() && sceneItemPortalComponent3 != null && sceneItemPortalComponent3.CanRegisterPortal())
		{
			PortalPairParams paramsObj = new PortalPairParams(((USceneComponent)sceneItemPortalComponent2.PortalCapture.Plane).D_K2_GetComponentToWorld(), ((USceneComponent)sceneItemPortalComponent3.PortalCapture.Plane).D_K2_GetComponentToWorld(), ((Entity)worldEntity).GetComponent<BaseActorComponent>().Owner, ((Entity)worldEntity2).GetComponent<BaseActorComponent>().Owner, sceneItemPortalComponent2.PortalBounds, sceneItemPortalComponent3.PortalBounds);
			sceneItemPortalComponent2.SetPairCreatureDataId(DynamicCreatureDataIds[1].Value);
			sceneItemPortalComponent3.SetPairCreatureDataId(DynamicCreatureDataIds[0].Value);
			RegisterPair(DynamicCreatureDataIds[0].Value, paramsObj, isDynamic: true, isAddToCache: false);
		}
	}

	public void UnRegisterDynamicPortals(bool registerNewFromCache = false)
	{
		if (!HasDynamicPortal)
		{
			return;
		}
		long? currentActivatedPortalId = CurrentActivatedPortalId;
		if (currentActivatedPortalId.HasValue && currentActivatedPortalId.GetValueOrDefault() != 0L)
		{
			long value = CurrentActivatedPortalId.Value;
			EntityHandle? entity = CreatureModel.Instance.GetEntity(value);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
			}
			SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
			EntityHandle? entity3 = CreatureModel.Instance.GetEntity(sceneItemPortalComponent?.GetPairCreatureDataId() ?? 0);
			object obj2;
			if (entity3 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity4 = entity3.Entity;
				obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<SceneItemPortalComponent>() : null);
			}
			UnRegisterPair(value, isDynamic: true, isRemoveFromCache: false, registerNewFromCache);
			sceneItemPortalComponent?.SetPairCreatureDataId(0L);
			((SceneItemPortalComponent)obj2)?.SetPairCreatureDataId(0L);
		}
	}

	public SceneItemPortalComponent? GetPairDynamicPortal(SceneItemPortalComponent portal)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		long creatureDataId = portal.GetCreatureDataId();
		EPortalModel portalModel = portal.GetPortalModel();
		if ((int)portalModel != 0)
		{
			if ((int)portalModel == 1)
			{
				bool flag = DynamicCreatureDataIds.Count < 2 || DynamicCreatureDataIds[1] != creatureDataId;
				if (!flag)
				{
					long? num = DynamicCreatureDataIds[0];
					bool flag2 = ((!num.HasValue || num.GetValueOrDefault() == 0L) ? true : false);
					flag = flag2;
				}
				if (!flag)
				{
					EntityHandle? entity = CreatureModel.Instance.GetEntity(DynamicCreatureDataIds[0].Value);
					if (entity == null)
					{
						return null;
					}
					WorldEntity? entity2 = entity.Entity;
					if (entity2 == null)
					{
						return null;
					}
					return ((Entity)entity2).GetComponent<SceneItemPortalComponent>();
				}
			}
		}
		else
		{
			bool flag = DynamicCreatureDataIds.Count < 2 || DynamicCreatureDataIds[0] != creatureDataId;
			if (!flag)
			{
				long? num = DynamicCreatureDataIds[1];
				bool flag2 = ((!num.HasValue || num.GetValueOrDefault() == 0L) ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				EntityHandle? entity3 = CreatureModel.Instance.GetEntity(DynamicCreatureDataIds[1].Value);
				if (entity3 == null)
				{
					return null;
				}
				WorldEntity? entity4 = entity3.Entity;
				if (entity4 == null)
				{
					return null;
				}
				return ((Entity)entity4).GetComponent<SceneItemPortalComponent>();
			}
		}
		return null;
	}

	public void AfterGenerateDynamicPortal(SceneItemPortalComponent portal)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		long creatureDataId = portal.GetCreatureDataId();
		EPortalModel portalModel = portal.GetPortalModel();
		if ((int)portalModel != 0)
		{
			if ((int)portalModel == 1 && (DynamicCreatureDataIds.Count <= 1 || DynamicCreatureDataIds[1] != creatureDataId))
			{
				while (DynamicCreatureDataIds.Count < 2)
				{
					DynamicCreatureDataIds.Add(null);
				}
				DynamicCreatureDataIds[1] = creatureDataId;
			}
		}
		else if (DynamicCreatureDataIds.Count <= 0 || DynamicCreatureDataIds[0] != creatureDataId)
		{
			if (DynamicCreatureDataIds.Count == 0)
			{
				DynamicCreatureDataIds.Add(creatureDataId);
			}
			else
			{
				DynamicCreatureDataIds[0] = creatureDataId;
			}
		}
	}

	public void AfterDeleteDynamicPortal(SceneItemPortalComponent portal)
	{
		long creatureDataId = portal.GetCreatureDataId();
		if (DynamicCreatureDataIds.Count > 0 && DynamicCreatureDataIds[0] == creatureDataId)
		{
			DynamicCreatureDataIds[0] = null;
		}
		else if (DynamicCreatureDataIds.Count > 1 && DynamicCreatureDataIds[1] == creatureDataId)
		{
			DynamicCreatureDataIds[1] = null;
		}
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
		StaticPortalPairsCache.Clear();
		StaticPortalPairsStack.Clear();
		DynamicCreatureDataIds.Clear();
		CurrentActivatedPortalId = 0L;
		HasDynamicPortal = false;
		return true;
	}

	public void OnChangeModuleDebugLevel(string key, int level)
	{
		if (key != "Portal")
		{
			return;
		}
		foreach (BP_Portal_C value in PortalModel.Instance.GetPortals().Values)
		{
			value.EnableDebugCamera1 = level > 0;
			value.EnableDebugCamera2 = level > 0;
		}
	}

	public static PortalController GetOrCreateInstance()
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
		_Instance = new PortalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PortalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
