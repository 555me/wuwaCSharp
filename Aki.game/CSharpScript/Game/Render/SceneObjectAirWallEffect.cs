using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneObjectAirWallEffect
{
	private const string PROFILE_KEY = "SceneObjectAirWallEffect_Update";

	private const int RADIUS = 1;

	public USceneComponent? ActorToAttach;

	public bool IsReady;

	public bool IsEnabled;

	private readonly Vector LastPosition = Vector.Create();

	private readonly Vector CurPosition = Vector.Create();

	private UTraceSphereElement? SphereTrace;

	private void InitTraceInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement val = new UTraceSphereElement();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).bIsSingle = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		val.Radius = 1f;
		TArray<TEnumAsByte<EObjectTypeQuery>> val2 = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStaticIgnoreBullet));
		((UTraceBaseElement)val).SetObjectTypesQuery(ref val2);
		if (EffectGlobal.Instance.SceneObjectAirWallEffectShowDebugTrace)
		{
			((UTraceBaseElement)val).DrawTime = 5f;
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)2);
			TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
			TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		}
		SphereTrace = val;
	}

	protected void GetActorLocation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector curPosition = CurPosition;
		FVectorDouble val = ActorToAttach.D_K2_GetComponentLocation();
		curPosition.FromUeVector(ref val);
	}

	public void Start(USceneComponent? actorToAttach)
	{
		if (actorToAttach != null)
		{
			ActorToAttach = actorToAttach;
			IsReady = true;
			InitTraceInfo();
		}
	}

	public void AfterRegistered()
	{
		if (IsReady)
		{
			GetActorLocation();
			LastPosition.DeepCopy(CurPosition);
			IsEnabled = true;
		}
	}

	public void BeforeUnregistered()
	{
		IsEnabled = false;
	}

	public void Update(double deltaTime)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled)
		{
			return;
		}
		USceneComponent? actorToAttach = ActorToAttach;
		if (actorToAttach == null || !((UnrealObject)actorToAttach).IsValid())
		{
			return;
		}
		GetActorLocation();
		UTraceSphereElement sphereTrace = SphereTrace;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)LastPosition);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)CurPosition);
		bool flag = TraceElementCommon.Instance.SphereTrace(sphereTrace, "SceneObjectAirWallEffect_Update");
		UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
		if (flag && hitResult != null && hitResult.bBlockingHit)
		{
			int hitCount = hitResult.GetHitCount();
			for (int i = 0; i < hitCount; i++)
			{
				AActor val = hitResult.Actors.Get(i).Get();
				if (val.Tags.FindIndex(ref RefCompAirWallController.AIR_WALL) != -1)
				{
					Vector val2 = Vector.Create();
					TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)val2);
					Vector val3 = Vector.Create();
					TraceElementCommon.Instance.GetImpactNormal(hitResult, i, (IVector)(object)val3);
					EventSystem.Instance.EmitWithTarget<AActor, Vector, Vector>(val, EEventName.BulletHitAirWall, val, val2, val3);
				}
			}
		}
		LastPosition.DeepCopy(CurPosition);
	}
}
