using System;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Module;

public class SceneBattleInteractEffect
{
	private enum EShapeType
	{
		None = -1,
		Sphere,
		Capsule,
		LineDown
	}

	public int Id;

	private bool Enable;

	private int EntityId;

	private float EnableLimitTime;

	private float NextTickTime = -1f;

	private int TickInterval;

	private bool WeaponEventEnable;

	private BP_SceneBattleInteract_C? DataAsset;

	private float Radius;

	private float HalfHeight;

	private ESceneBattleInteractLocation LocationUpdateType;

	private AActor? Actor;

	private UMeshComponent? MeshComp;

	private FName SocketName = FNameUtil.EMPTY;

	private UTraceBaseElement? TraceElement;

	private EShapeType ShapeType;

	private bool ZeroOffset = true;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector DownVector = Vector.Create(0.0, 0.0, -1.0);

	private bool IsFinish;

	private readonly Vector CurLocation = Vector.Create();

	private readonly Vector LastLocation = Vector.Create();

	private Action<Vector, Nullable>? UpdateLocationFunc;

	private bool NeedTrace;

	private bool TraceNeedLastLocation;

	private double TraceFrame;

	private double TraceIndex;

	private FAsyncTraceDelegate? TraceDelegate;

	private bool IgnoreCommonWeapon;

	private bool IsCommonWeapon;

	private const string PROFILE_BATLLE_INTERACT_WATER_TRACE = "BattleInteractWaterTrace";

	public void Init(BP_SceneBattleInteract_C dataAsset, float radius = 0f, float halfHeight = 0f)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		DataAsset = dataAsset;
		Radius = ((DataAsset.CollisionRadius > 0f) ? DataAsset.CollisionRadius : radius);
		HalfHeight = ((DataAsset.CollisionHalfHeight > 0f) ? DataAsset.CollisionHalfHeight : halfHeight);
		FVectorDouble collisionOffset = DataAsset.CollisionOffset;
		ZeroOffset = collisionOffset.IsZero();
		TickInterval = DataAsset.Interval;
		WeaponEventEnable = DataAsset.SendWeaponEvent;
		InitTraceInfo();
	}

	public void SetDispatchWeaponEventEnable(bool enable)
	{
		BP_SceneBattleInteract_C? dataAsset = DataAsset;
		if (dataAsset == null || !dataAsset.SendWeaponEvent)
		{
			WeaponEventEnable = enable;
		}
	}

	public void BindEntityId(int entityId)
	{
		EntityId = entityId;
	}

	public void SetUpdateLocationFunc(Action<Vector, Nullable> updateLocationFunc)
	{
		LocationUpdateType = ESceneBattleInteractLocation.Default;
		UpdateLocationFunc = updateLocationFunc;
	}

	public void SetUpdateLocationActor(AActor actor)
	{
		LocationUpdateType = ESceneBattleInteractLocation.Actor;
		Actor = actor;
	}

	public void SetUpdateLocationSocket(UMeshComponent meshComp, FName socketName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		LocationUpdateType = ESceneBattleInteractLocation.Socket;
		MeshComp = meshComp;
		SocketName = socketName;
	}

	public void SetDownVector(Vector downVector)
	{
		DownVector.FromUeVector(downVector);
	}

	public void SetIsCommonWeapon(bool isCommonWeapon)
	{
		IsCommonWeapon = isCommonWeapon;
	}

	private void InitTraceInfo()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		ShapeType = (EShapeType)DataAsset.ShapeType;
		NeedTrace = true;
		TraceNeedLastLocation = true;
		switch (ShapeType)
		{
		case EShapeType.Sphere:
			TraceElement = (UTraceBaseElement?)(object)SceneBattleInteractPool.GetTraceSphereElement(KuroTraceTypeQuery.Water);
			((UTraceSphereElement)TraceElement).Radius = Radius;
			break;
		case EShapeType.Capsule:
			TraceElement = (UTraceBaseElement?)(object)SceneBattleInteractPool.GetTraceCapsuleElement(KuroTraceTypeQuery.Water);
			((UTraceCapsuleElement)TraceElement).Radius = Radius;
			((UTraceCapsuleElement)TraceElement).HalfHeight = HalfHeight;
			break;
		case EShapeType.LineDown:
			TraceElement = (UTraceBaseElement?)(object)SceneBattleInteractPool.GetTraceLineElement(KuroTraceTypeQuery.Water);
			TraceNeedLastLocation = false;
			break;
		default:
			NeedTrace = false;
			TraceNeedLastLocation = false;
			break;
		}
		if (NeedTrace)
		{
			TraceDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(TraceHitResultHandle));
			SetDebug(SceneBattleInteractModel.Instance.Debug);
		}
	}

	public void OnTick(float delta)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		if (IsFinish || !Enable || (IsCommonWeapon && SceneBattleInteractModel.Instance.IgnoreCommonWeapon) || (EntityId > 0 && EntityId != Global.BaseCharacter?.GetEntityIdNoBlueprint()))
		{
			return;
		}
		if (EnableLimitTime > 0f)
		{
			EnableLimitTime -= delta;
			if (EnableLimitTime <= 0f)
			{
				Enable = false;
				return;
			}
		}
		GetLocation(CurLocation);
		if (NextTickTime == -1f)
		{
			LastLocation.FromUeVector(CurLocation);
			NextTickTime = 0f;
			if (TraceNeedLastLocation)
			{
				return;
			}
		}
		NextTickTime -= delta;
		if (NextTickTime > 0f)
		{
			return;
		}
		NextTickTime = 0f;
		if (WeaponEventEnable)
		{
			GlobalData.BpEventManager?.武器交互场景时.Broadcast(CurLocation.ToUeVector(false), DataAsset, Id);
		}
		if (!NeedTrace)
		{
			if (!LastLocation.Equals(CurLocation, 9.999999747378752E-05))
			{
				GlobalData.BpEventManager?.子弹撞到水面时.Broadcast(Vector.ZeroVectorDouble, DataAsset, CurLocation.ToUeVector(false), Id);
				DrawDebugPoint(CurLocation, ColorUtils.LinearRed);
				NextTickTime = TickInterval;
				LastLocation.FromUeVector(CurLocation);
			}
		}
		else if (TraceDelegate != null && TraceElement != null)
		{
			switch (ShapeType)
			{
			case EShapeType.Sphere:
				TraceElementCommon.Instance.SetStartLocation(TraceElement, (IVector)(object)LastLocation);
				TraceElementCommon.Instance.SetEndLocation(TraceElement, (IVector)(object)CurLocation);
				TraceElementCommon.Instance.AsyncSphereTrace((UTraceSphereElement)TraceElement, "BattleInteractWaterTrace", TraceDelegate);
				break;
			case EShapeType.Capsule:
				TraceElementCommon.Instance.SetStartLocation(TraceElement, (IVector)(object)LastLocation);
				TraceElementCommon.Instance.SetEndLocation(TraceElement, (IVector)(object)CurLocation);
				TraceElementCommon.Instance.AsyncCapsuleTrace((UTraceCapsuleElement)TraceElement, "BattleInteractWaterTrace", TraceDelegate);
				break;
			case EShapeType.LineDown:
			{
				Vector curLocation = CurLocation;
				curLocation.Z += (double)HalfHeight;
				TempVector.X = CurLocation.X + DownVector.X * (double)Radius;
				TempVector.Y = CurLocation.Y + DownVector.Y * (double)Radius;
				TempVector.Z = CurLocation.Z + DownVector.Z * (double)Radius;
				TraceElementCommon.Instance.SetStartLocation(TraceElement, (IVector)(object)CurLocation);
				TraceElementCommon.Instance.SetEndLocation(TraceElement, (IVector)(object)TempVector);
				TraceElementCommon.Instance.AsyncLineTrace((UTraceLineElement)TraceElement, "BattleInteractWaterTrace", TraceDelegate);
				break;
			}
			}
			LastLocation.FromUeVector(CurLocation);
		}
	}

	private void TraceHitResultHandle(bool result, UTraceBaseElement element, double frame, double index)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (DataAsset == null || frame < TraceFrame || (frame == TraceFrame && index < TraceIndex) || NextTickTime != 0f || IsFinish || !result)
		{
			return;
		}
		UKuroHitResult hitResult = element.HitResult;
		bool flag = false;
		Vector tempVector = TempVector;
		if (hitResult != null && hitResult.bBlockingHit)
		{
			int hitCount = hitResult.GetHitCount();
			TArray<int> itemArray = hitResult.ItemArray;
			for (int i = 0; i < hitCount; i++)
			{
				TWeakObjectPtr<UPrimitiveComponent> val = hitResult.Components.Get(i);
				int num = itemArray.Get(i);
				FName collisionProfileName = UKuroCollisionLibrary.GetCollisionProfileName(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val), num);
				if (RenderConfig.WaterCollisionProfileName == collisionProfileName)
				{
					tempVector.X = hitResult.ImpactPointX_Array.Get(i);
					tempVector.Y = hitResult.ImpactPointY_Array.Get(i);
					tempVector.Z = hitResult.ImpactPointZ_Array.Get(i);
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			TraceFrame = frame;
			TraceIndex = index;
			GlobalData.BpEventManager?.子弹撞到水面时.Broadcast(tempVector.ToUeVector(false), DataAsset, LastLocation.ToUeVector(false), Id);
			if (TickInterval <= 0)
			{
				IsFinish = true;
			}
			else
			{
				NextTickTime = TickInterval;
			}
		}
	}

	private void GetLocation(Vector @out)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		switch (LocationUpdateType)
		{
		case ESceneBattleInteractLocation.Default:
			if (ZeroOffset)
			{
				UpdateLocationFunc?.Invoke(@out, null);
			}
			else
			{
				UpdateLocationFunc?.Invoke(@out, DataAsset.CollisionOffset);
			}
			break;
		case ESceneBattleInteractLocation.Actor:
			if (Actor != null)
			{
				FVectorDouble val;
				if (ZeroOffset)
				{
					val = Actor.D_K2_GetActorLocation();
					@out.FromUeVector(ref val);
					break;
				}
				FTransformDouble val4 = Actor.D_GetTransform();
				val = DataAsset.CollisionOffset;
				FVectorDouble val3 = val4.TransformPosition(ref val);
				@out.FromUeVector(ref val3);
			}
			break;
		case ESceneBattleInteractLocation.Socket:
			if (MeshComp != null)
			{
				FVectorDouble val;
				if (ZeroOffset)
				{
					val = ((USceneComponent)MeshComp).D_GetSocketLocation(SocketName);
					@out.FromUeVector(ref val);
					break;
				}
				FTransformDouble val2 = ((USceneComponent)MeshComp).D_GetSocketTransform(SocketName, (ERelativeTransformSpace)0);
				val = DataAsset.CollisionOffset;
				FVectorDouble val3 = val2.TransformPosition(ref val);
				@out.FromUeVector(ref val3);
			}
			break;
		}
	}

	public void SetEnable(bool enable, float limitTime = 0f)
	{
		EnableLimitTime = limitTime;
		if (Enable != enable)
		{
			Enable = enable;
			NextTickTime = -1f;
		}
	}

	public void SetIgnoreCommonWeapon(bool ignoreCommonWeapon)
	{
		if (IgnoreCommonWeapon != ignoreCommonWeapon)
		{
			IgnoreCommonWeapon = ignoreCommonWeapon;
			SceneBattleInteractModel.Instance.RefreshIgnoreCommonWeapon(ignoreCommonWeapon);
		}
	}

	public bool GetIgnoreCommonWeapon()
	{
		return IgnoreCommonWeapon;
	}

	public void SetDebug(int debugMode)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement != null)
		{
			switch (debugMode)
			{
			case 0:
				TraceElement.SetDrawDebugTrace((EDrawDebugTrace)0);
				break;
			case 1:
				TraceElementCommon.Instance.SetTraceColor(TraceElement, ColorUtils.LinearGreen);
				TraceElementCommon.Instance.SetTraceHitColor(TraceElement, ColorUtils.LinearRed);
				TraceElement.SetDrawDebugTrace((EDrawDebugTrace)1);
				break;
			case 2:
				TraceElement.DrawTime = 3f;
				TraceElementCommon.Instance.SetTraceColor(TraceElement, ColorUtils.LinearGreen);
				TraceElementCommon.Instance.SetTraceHitColor(TraceElement, ColorUtils.LinearRed);
				TraceElement.SetDrawDebugTrace((EDrawDebugTrace)2);
				break;
			}
		}
	}

	private void DrawDebugPoint(Vector point, FLinearColor color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (SceneBattleInteractModel.Instance.Debug > 0)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.GameInstance, point.ToUeVector(false), 5f, 12, (Nullable)color, 1f, 0f);
		}
	}

	public void Destroy()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		SetIgnoreCommonWeapon(ignoreCommonWeapon: false);
		DataAsset = null;
		UpdateLocationFunc = null;
		Actor = null;
		MeshComp = null;
		if (TraceDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(TraceHitResultHandle));
			TraceDelegate = null;
		}
		if (TraceElement != null)
		{
			switch (ShapeType)
			{
			case EShapeType.Sphere:
				SceneBattleInteractPool.RecycleTraceSphereElement((UTraceSphereElement)TraceElement);
				break;
			case EShapeType.Capsule:
				SceneBattleInteractPool.RecycleTraceCapsuleElement((UTraceCapsuleElement)TraceElement);
				break;
			case EShapeType.LineDown:
				SceneBattleInteractPool.RecycleTraceLineElement((UTraceLineElement)TraceElement);
				break;
			}
			TraceElement = null;
		}
	}

	public SceneBattleInteractEffect()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
