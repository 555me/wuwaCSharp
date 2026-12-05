using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueTraceRay : GameplayCueEffect
{
	private enum ETraceType
	{
		Ray,
		Sphere,
		MAX
	}

	private enum ETraceObjectType
	{
		World,
		Player,
		Monster,
		MAX
	}

	private enum EEffectScaleAxis
	{
		X,
		Y,
		Z,
		MAX
	}

	private class HitResultDistance
	{
		public int Index;

		public float Distance;
	}

	private const float DEFAULT_TRACE_LENGTH = 1000f;

	private const float DEFAULT_TRACE_RADIUS = 10f;

	private const string PROFILE_GAMEPLAY_CUE_TRACE_RAY = "ProfileGameplayCueTraceRay";

	private UTraceBaseElement? TraceElement;

	private ETraceType TraceType;

	private float TraceLength = 1000f;

	private float TraceRadius = 10f;

	private Vector TraceStartPoint = Vector.Create();

	private Vector TraceEndPoint = Vector.Create();

	private Vector TraceForward = Vector.Create();

	private Transform TraceTransform = Transform.Create();

	private Quat TraceQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private OneOf<KuroEffectActorHandle, AActor> EffectActor;

	private GameplayCueEffectCommonItem? HitEffectItem;

	private bool HasSocket;

	private Vector HitResultLocation = Vector.Create();

	private List<HitResultDistance>? HitResultDistanceList;

	private EEffectScaleAxis EffectScaleAxis;

	private Vector EffectScale = Vector.Create(1.0, 1.0, 1.0);

	private double TraceFrame;

	private double TraceIndex;

	private FAsyncTraceDelegate? TraceDelegate;

	private bool IsEnable = true;

	protected override void OnInit()
	{
		base.OnInit();
		InitTrace();
		HitResultDistanceList = new List<HitResultDistance>();
	}

	protected override void OnCreate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.OnCreate();
		if (TargetSocket != FName.op_Implicit((string)null))
		{
			HasSocket = TargetSocket != FName.NAME_None;
		}
		EffectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		if (CueConfig.ResourcesLength > 0)
		{
			Vector val = Vector.Create();
			HitEffectItem = GameplayCueEffectCommonItem.Spawn(ActorInternal, val.ToUeVector(false), CueConfig.Resources());
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UTraceBaseElement? traceElement = TraceElement;
		if (traceElement != null)
		{
			traceElement.Dispose();
		}
		TraceElement = null;
		EffectActor.Clear();
		HitEffectItem?.Destroy();
		HitEffectItem = null;
		if (TraceDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(TraceHitResultHandle));
			TraceDelegate = null;
		}
	}

	public override void OnEnable()
	{
		base.OnEnable();
		IsEnable = true;
		HitEffectItem?.SetVisible(visible: true);
	}

	public override void OnDisable()
	{
		base.OnDisable();
		IsEnable = false;
		HitEffectItem?.SetVisible(visible: false);
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (IsEnable)
		{
			Trace();
		}
	}

	private void InitTrace()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		int parametersLength = CueConfig.ParametersLength;
		if (parametersLength > 0)
		{
			TraceType = (ETraceType)Math.Min(int.Parse(CueConfig.Parameters(0)), 1);
		}
		List<EObjectTypeQuery> list = new List<EObjectTypeQuery>();
		if (parametersLength > 1)
		{
			string text = CueConfig.Parameters(1);
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == '1')
				{
					switch (i)
					{
					case 0:
						list.Add(KuroObjectTypeQuery.WorldStatic);
						list.Add(KuroObjectTypeQuery.WorldDynamic);
						break;
					case 1:
						list.Add(KuroObjectTypeQuery.PawnPlayer);
						break;
					case 2:
						list.Add(KuroObjectTypeQuery.PawnMonster);
						break;
					}
				}
			}
		}
		if (parametersLength > 2)
		{
			TraceLength = float.Parse(CueConfig.Parameters(2));
		}
		if (parametersLength > 3)
		{
			EffectScaleAxis = (EEffectScaleAxis)Math.Min(int.Parse(CueConfig.Parameters(3)), 2);
		}
		if (parametersLength > 4 && TraceType == ETraceType.Sphere)
		{
			TraceRadius = float.Parse(CueConfig.Parameters(4));
		}
		UTraceBaseElement val = ((TraceType != ETraceType.Sphere) ? ((UTraceBaseElement)new UTraceLineElement()) : ((UTraceBaseElement)new UTraceSphereElement
		{
			Radius = TraceRadius
		}));
		val.WorldContextObject = (UObject)(object)GlobalData.World;
		val.bIsSingle = true;
		val.bTraceComplex = false;
		val.bIgnoreSelf = true;
		val.SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		foreach (EObjectTypeQuery item in list)
		{
			val.AddObjectTypeQuery(item);
		}
		TraceElement = val;
		TraceDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(TraceHitResultHandle));
	}

	private void Trace()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (TraceElement != null)
		{
			ABaseCharacter actorInternal = ActorInternal;
			Vector traceStartPoint = TraceStartPoint;
			Vector traceEndPoint = TraceEndPoint;
			FTransform val2;
			if (HasSocket)
			{
				FTransformDouble val = ((USceneComponent)((ACharacter)actorInternal).Mesh).D_GetSocketTransform(TargetSocket, (ERelativeTransformSpace)0);
				val2 = val.ToTransform();
			}
			else
			{
				val2 = ((AActor)actorInternal).GetTransform();
			}
			TraceTransform.FromUeTransform(ref val2);
			FVector location = val2.GetLocation();
			traceStartPoint.FromUeVector(ref location);
			TraceQuat.FromUeQuat(val2.GetRotation());
			TraceQuat.RotateVector(Vector.ForwardVectorProxy, TraceForward);
			traceEndPoint.FromUeVector(TraceForward);
			traceEndPoint.MultiplyEqual((double)TraceLength);
			traceEndPoint.AdditionEqual(traceStartPoint);
			TraceElementCommon.Instance.SetStartLocation(TraceElement, (IVector)(object)traceStartPoint);
			TraceElementCommon.Instance.SetEndLocation(TraceElement, (IVector)(object)traceEndPoint);
			TraceHandle val3 = ((TraceType != ETraceType.Sphere) ? TraceElementCommon.Instance.AsyncLineTrace((UTraceLineElement)TraceElement, "ProfileGameplayCueTraceRay", TraceDelegate) : TraceElementCommon.Instance.AsyncSphereTrace((UTraceSphereElement)TraceElement, "ProfileGameplayCueTraceRay", TraceDelegate));
			TraceFrame = val3.Frame;
			TraceIndex = val3.Index;
		}
	}

	private void TraceHitResultHandle(bool result, UTraceBaseElement? element, double frame, double index)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive || !IsEnable || frame < TraceFrame || (frame == TraceFrame && index < TraceIndex))
		{
			return;
		}
		TraceFrame = frame;
		TraceIndex = index;
		UKuroHitResult hitResult = element.HitResult;
		int? num = ((hitResult != null) ? new int?(hitResult.GetHitCount()) : ((int?)null));
		if (num != 0)
		{
			HitResultDistanceList.Clear();
			for (int i = 0; i < num; i++)
			{
				HitResultDistanceList.Add(new HitResultDistance
				{
					Distance = element.HitResult.DistanceArray.Get(i),
					Index = i
				});
			}
			if (HitResultDistanceList.Count > 0)
			{
				HitResultDistanceList.Sort((HitResultDistance a, HitResultDistance b) => a.Distance.CompareTo(b.Distance));
				if (EffectScaleAxis == EEffectScaleAxis.X)
				{
					EffectScale.X = HitResultDistanceList[0].Distance / TraceLength;
				}
				else if (EffectScaleAxis == EEffectScaleAxis.Y)
				{
					EffectScale.Y = HitResultDistanceList[0].Distance / TraceLength;
				}
				else
				{
					EffectScale.Z = HitResultDistanceList[0].Distance / TraceLength;
				}
				EffectActor.D_SetActorScale3D(EffectScale.ToUeVector(false));
				int index2 = HitResultDistanceList[0].Index;
				UKuroHitResult hitResult2 = element.HitResult;
				TArray<float> val = ((hitResult2 != null) ? hitResult2.LocationX_Array : null);
				UKuroHitResult hitResult3 = element.HitResult;
				TArray<float> val2 = ((hitResult3 != null) ? hitResult3.LocationY_Array : null);
				UKuroHitResult hitResult4 = element.HitResult;
				TArray<float> val3 = ((hitResult4 != null) ? hitResult4.LocationZ_Array : null);
				HitResultLocation.X = ((val != null && index2 < val.Num()) ? ((double)val.Get(index2)) : HitResultLocation.X);
				HitResultLocation.Y = ((val2 != null && index2 < val2.Num()) ? ((double)val2.Get(index2)) : HitResultLocation.Y);
				HitResultLocation.Z = ((val3 != null && index2 < val3.Num()) ? ((double)val3.Get(index2)) : HitResultLocation.Z);
				HitEffectItem?.Refresh(visible: true, HitResultLocation, TraceTransform.GetRotation().Rotator((Rotator)null));
			}
		}
		else
		{
			HitEffectItem?.Refresh(visible: false);
		}
	}
}
