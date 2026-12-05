using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.PilotThrow;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
[TickController(0)]
public class PilotThrowController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__1_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__21_0;

		internal void _003CEnterInteractHookPoint_003Eb__1_0(float _)
		{
			UiManager.Instance.OpenView(EUiViewName.PilotThrowView);
		}

		internal void _003CRequestChangePilotState_003Eb__21_0(IMessage? response, CallbackStatus? _)
		{
		}
	}

	public bool NeedKeepCameraAndUi = true;

	private TArray<FVectorDouble>? PathPositions;

	private int? CacheProjectileEffectHandle;

	private AActor? CacheProjectileActor;

	private USplineComponent? CacheProjectileSplineComp;

	private int? FinalDestinationEffectHandle;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? TraceObjectTypes;

	private FPredictProjectilePathParams? ProjectilePathParams;

	private FPredictProjectilePathResult? ProjectilePathResult;

	private readonly Vector LauncherVelocity = Vector.Create();

	private readonly Rotator CameraRot = Rotator.Create();

	private Rotator? OffsetRot;

	private const int PILOT_AUTO_THROW_SKILL_ID = 210043;

	private static PilotThrowController? _Instance;

	public USplineComponent? ProjectileSpline => CacheProjectileSplineComp;

	public static PilotThrowController Instance => _Instance;

	public void EnterInteractHookPoint(int hookPointPbDataId, int titanEntityId, List<IPilotThrowTarget> pilotThrowTarget)
	{
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected Obj, but got Unknown
		NeedKeepCameraAndUi = true;
		PilotThrowModel.Instance.InitInteractInfo(hookPointPbDataId, titanEntityId, pilotThrowTarget);
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(hookPointPbDataId)?.Entity;
		if (worldEntity != null)
		{
			IHookInteractType? obj = ((Entity)worldEntity).GetComponent<GrapplingHookPointComponent>()?.GetHookInteractConfig();
			IPilotThrow val = (IPilotThrow)(object)((obj is IPilotThrow) ? obj : null);
			if (val != null)
			{
				Nullable autoThrowType = val.AutoThrowType;
				List<IPilotThrowTarget> targetList = val.TargetList;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("autoLaunchType", autoThrowType);
				buffer[1] = ("targetList.length", targetList.Count);
				instance.Info((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] EnterInteractHookPoint ", (ReadOnlySpan<(string, object)>)buffer);
				if (autoThrowType.HasValue && targetList.Count == 1)
				{
					Vector val2 = Vector.Create((double)targetList[0].Position.X.GetValueOrDefault(), (double)targetList[0].Position.Y.GetValueOrDefault(), (double)targetList[0].Position.Z.GetValueOrDefault());
					Vector val3 = Vector.Create((IVector)(object)((Entity)worldEntity).GetComponent<BaseActorComponent>()?.ActorLocationProxy);
					float flySpeed = val.FlySpeed;
					float num = val.Gravity ?? PilotThrowModel.Instance.Setting.重力加速度;
					Vector val4 = CalculateLaunchAngle(val3, val2, num, flySpeed, autoThrowType.Value);
					if (val4 != null)
					{
						PilotThrowModel.Instance.LaunchDirection.DeepCopy(val4);
						PilotThrowModel.Instance.LaunchSpeed = flySpeed;
						PilotThrowModel.Instance.LaunchGravity = num;
						PilotThrowModel.Instance.NeedMotorRide = val.IsAutoRide == true;
						PilotThrowModel.Instance.DisableInterrupt = val.DisableInterrupt == true;
						Vector val5 = Vector.Create();
						val5.DeepCopy(val2);
						val5.SubtractionEqual(val3);
						val5.Normalize(9.99999993922529E-09);
						PilotThrowModel.Instance.ForceLookDir = val5;
						EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
						if (getCurrentEntity == null || getCurrentEntity.Entity == null)
						{
							Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "PilotThrowController.EnterInteractHookPoint:当前编队实体为空", default(ReadOnlySpan<(string, object)>));
							return;
						}
						UniTaskExtensions.Forget<bool>(((Entity)getCurrentEntity.Entity).GetComponent<CharacterSkillComponent>().BeginSkillAsync(210043));
						TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							RequestChangePilotState(isLaunch: true);
						}), PilotThrowModel.Instance.Setting.自动投掷转状态延迟 * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
						NeedKeepCameraAndUi = false;
					}
					else
					{
						Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] EnterInteractHookPoint CalculateLaunchAngle result is null", default(ReadOnlySpan<(string, object)>));
					}
				}
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] EnterInteractHookPoint hookPointConfig is null", default(ReadOnlySpan<(string, object)>));
		}
		PilotThrowModel.Instance.CurrentInRangePoint = null;
		if (!NeedKeepCameraAndUi)
		{
			return;
		}
		TimerSystemInstance instance2 = TimerSystem.Instance;
		TTimerAction val6 = _003C_003Ec._003C_003E9__1_0;
		if (val6 == null)
		{
			TTimerAction val7 = (float _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.PilotThrowView);
			};
			_003C_003Ec._003C_003E9__1_0 = val7;
			val6 = val7;
		}
		instance2.Delay(val6, 1000f, (Stat)null, (string)null, true, 1f);
	}

	public void GenerateProjectilePoints()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (PathPositions == null)
		{
			PathPositions = new TArray<FVectorDouble>();
		}
		BP_PilotThrowGameplaySetting_C setting = PilotThrowModel.Instance.Setting;
		if (setting == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] GenerateProjectilePoints setting is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IGuideEffectSpline guideEffectSpline = GameSplineUtils.GenerateGuideEffect(CameraController.Instance.MainModel.CameraLocation, PathPositions, ((FSoftObjectPtr)setting.样条特效).ToAssetPathName());
		if (guideEffectSpline == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] GenerateProjectilePoints projectileSpine is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] GenerateProjectilePoints currentEntity is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CacheProjectileEffectHandle = guideEffectSpline.EffectHandle;
		CacheProjectileActor = guideEffectSpline.SplineActor;
		CacheProjectileSplineComp = guideEffectSpline.SplineComp;
		FinalDestinationEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), ((FSoftObjectPtr)setting.终点特效).ToAssetPathName(), "[PilotThrowController] FinalDestinationEffectHandle", new EffectContext(((ObjectBase)getCurrentEntity.Entity).Id));
		EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PilotThrowModel.Instance.GetCurrentInteractHookPoint());
		object obj;
		if (entityByPbDataId == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<GrapplingHookPointComponent>()?.GetHookInteractConfig());
		}
		IPilotThrow val = (IPilotThrow)((obj is IPilotThrow) ? obj : null);
		PilotThrowModel.Instance.LaunchSpeed = ((val != null) ? val.FlySpeed : setting.初速度);
		PilotThrowModel.Instance.LaunchGravity = ((val != null) ? val.Gravity : ((float?)null)) ?? setting.重力加速度;
		PilotThrowModel.Instance.NeedMotorRide = ((val != null) ? val.IsAutoRide : ((bool?)null)) == true;
		PilotThrowModel.Instance.DisableInterrupt = ((val != null) ? val.DisableInterrupt : ((bool?)null)) == true;
		((ControllerBase)this).ResumeTick();
	}

	public void ClearProjectilePoints()
	{
		if (CacheProjectileEffectHandle.HasValue && EffectSystem.Instance.IsValid(CacheProjectileEffectHandle.Value))
		{
			EffectSystem.Instance.StopEffectById(CacheProjectileEffectHandle.Value, "[PortalController] ClearProjectilePoints", immediately: true);
			CacheProjectileEffectHandle = null;
		}
		if (FinalDestinationEffectHandle.HasValue && EffectSystem.Instance.IsValid(FinalDestinationEffectHandle.Value))
		{
			EffectSystem.Instance.StopEffectById(FinalDestinationEffectHandle.Value, "[PortalController] ClearProjectilePoints", immediately: true);
			FinalDestinationEffectHandle = null;
		}
		if (CacheProjectileActor != null && ((UnrealObject)CacheProjectileActor).IsValid())
		{
			ActorSystem.Instance.Put("PilotThrowController.ClearProjectilePoints", CacheProjectileActor, (TClearFunction)null);
			CacheProjectileActor = null;
			CacheProjectileSplineComp = null;
		}
		((ControllerBase)this).PauseTick();
	}

	private void UpdateProjectileSpline()
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected Obj, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Expected Obj, but got Unknown
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Expected Obj, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Expected Obj, but got Unknown
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		if (CacheProjectileSplineComp == null)
		{
			return;
		}
		BP_PilotThrowGameplaySetting_C setting = PilotThrowModel.Instance.Setting;
		if (setting == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] UpdateProjectileSpline setting is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] UpdateProjectileSpline curEntity is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component == null || component.Owner == null || !((UnrealObject)component.Owner).IsValid())
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] UpdateProjectileSpline actorComp is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int currentInteractHookPoint = PilotThrowModel.Instance.GetCurrentInteractHookPoint();
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(currentInteractHookPoint)?.Entity;
		IHookInteractType? obj = ((worldEntity == null) ? null : ((Entity)worldEntity).GetComponent<GrapplingHookPointComponent>()?.GetHookInteractConfig());
		IPilotThrow val = (IPilotThrow)(object)((obj is IPilotThrow) ? obj : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] UpdateProjectileSpline hookPointConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float overrideGravityZ = val.Gravity ?? setting.重力加速度;
		float flySpeed = val.FlySpeed;
		Vector val2 = Vector.Create((IVector)(object)CameraController.Instance.MainModel.CameraLocation);
		Vector val3 = Vector.Create();
		Rotator val4 = Rotator.Create(CameraController.Instance.MainModel.CameraRotator.Pitch, CameraController.Instance.MainModel.CameraRotator.Yaw, 0f);
		FTransformDouble val5 = new FTransformDouble();
		FVectorDouble val6 = val2.ToUeVector(false);
		val5.SetLocation(ref val6);
		FRotator val7 = val4.ToUeRotator();
		FQuat val8 = val7.Quaternion();
		val5.SetRotation(ref val8);
		val6 = setting.抛物线起点偏移;
		FVectorDouble val9 = val5.TransformVector(ref val6);
		val3.FromUeVector(ref val9);
		val2.AdditionEqual(val3);
		LauncherVelocity.Set(0.0, 0.0, 0.0);
		CameraRot.DeepCopy(CameraController.Instance.MainModel.CameraRotator);
		if (OffsetRot == null)
		{
			OffsetRot = Rotator.Create(setting.初速度仰角, 0f, 0f);
		}
		MathUtils.Instance.ComposeRotator(OffsetRot, CameraRot, (object)MathUtils.Instance.CommonTempRotator);
		MathUtils.Instance.CommonTempRotator.Vector(LauncherVelocity);
		LauncherVelocity.Normalize(9.99999993922529E-09);
		PilotThrowModel.Instance.LaunchDirection.DeepCopy(LauncherVelocity);
		LauncherVelocity.MultiplyEqual((double)flySpeed);
		if (TraceObjectTypes == null)
		{
			TraceObjectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>();
			TraceObjectTypes.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
			TraceObjectTypes.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.Destructible));
			TraceObjectTypes.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStaticIgnoreBullet));
		}
		if ((UnrealScriptStructProxy)(object)ProjectilePathParams == (UnrealScriptStructProxy)null)
		{
			ProjectilePathParams = new FPredictProjectilePathParams();
		}
		FVector startLocation = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, val2.ToUeVector(false));
		ProjectilePathParams.StartLocation = startLocation;
		ProjectilePathParams.LaunchVelocity = LauncherVelocity.ToUeVectorOld();
		ProjectilePathParams.bTraceWithCollision = true;
		ProjectilePathParams.ProjectileRadius = setting.射线检测半径;
		ProjectilePathParams.ObjectTypes = TraceObjectTypes;
		ProjectilePathParams.bTraceComplex = false;
		ProjectilePathParams.DrawDebugType = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)(setting.DebugMode ? 2 : 0));
		ProjectilePathParams.DrawDebugTime = 0.1f;
		ProjectilePathParams.MaxSimTime = 40f;
		ProjectilePathParams.SimFrequency = 3f;
		ProjectilePathParams.OverrideGravityZ = overrideGravityZ;
		TArray<AActor> val10 = new TArray<AActor>();
		val10.Add(component.Owner);
		ProjectilePathParams.ActorsToIgnore = val10;
		FPredictProjectilePathResult projectilePathResult = new FPredictProjectilePathResult();
		bool flag = UGameplayStatics.Blueprint_PredictProjectilePath_Advanced((UObject)(object)GlobalData.World, ref ProjectilePathParams, ref projectilePathResult);
		ProjectilePathResult = projectilePathResult;
		TArray<FPredictProjectilePathPointData> pathData = ProjectilePathResult.PathData;
		if (PathPositions == null)
		{
			PathPositions = new TArray<FVectorDouble>();
		}
		else
		{
			PathPositions.Empty(true);
		}
		FVectorDouble val11 = new FVectorDouble(ref startLocation);
		for (int i = 0; i < pathData.Num(); i++)
		{
			FVector location = pathData[i].Location;
			FVectorDouble val12 = new FVectorDouble(ref location);
			val12 = (ref val12) - (ref val11);
			PathPositions.Add(val12);
		}
		CacheProjectileSplineComp.D_SetSplinePoints(ref PathPositions, (ESplineCoordinateSpace)0, true);
		FHitResult val13 = new FHitResult();
		CacheProjectileActor.D_K2_SetActorLocation(val2.ToUeVector(false), false, ref val13, true);
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		val6 = PathPositions[PathPositions.Num() - 1];
		commonTempVector.FromUeVector(ref val6);
		MathUtils.Instance.CommonTempVector.AdditionEqual(val2);
		PilotThrowModel.Instance.ProjectileSplineLastPoint.DeepCopy(MathUtils.Instance.CommonTempVector);
		if (flag)
		{
			if (FinalDestinationEffectHandle.HasValue && EffectSystem.Instance.IsValid(FinalDestinationEffectHandle.Value))
			{
				FHitResult sweepHitResult = new FHitResult();
				EffectSystem.Instance.GetEffectActor(FinalDestinationEffectHandle.Value).D_K2_SetActorLocation(MathUtils.Instance.CommonTempVector.ToUeVector(false), bSweep: false, ref sweepHitResult, bTeleport: true);
			}
			else
			{
				EntityHandle getCurrentEntity2 = SceneTeamModel.Instance.GetCurrentEntity;
				FinalDestinationEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), ((FSoftObjectPtr)setting.终点特效).ToAssetPathName(), "[PilotThrowController] FinalDestinationEffectHandle", new EffectContext(((ObjectBase)getCurrentEntity2.Entity).Id));
			}
		}
		else if (FinalDestinationEffectHandle.HasValue && EffectSystem.Instance.IsValid(FinalDestinationEffectHandle.Value))
		{
			EffectSystem.Instance.StopEffectById(FinalDestinationEffectHandle.Value, "[PortalController] ClearProjectilePoints", immediately: true);
			FinalDestinationEffectHandle = null;
		}
	}

	protected override void OnTick(float delta)
	{
		UpdateProjectileSpline();
	}

	protected override bool OnInit()
	{
		((ControllerBase)this).PauseTick();
		return true;
	}

	private Vector? CalculateLaunchAngle(Vector startPos, Vector targetPos, float gravity, float v0, EPilotThrowAutoThrowType launchType)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Invalid comparison between Unknown and I4
		Vector val = Vector.Create();
		val.DeepCopy(targetPos);
		val.SubtractionEqual(startPos);
		float num = (float)Math.Sqrt(val.X * val.X + val.Y * val.Y);
		double z = val.Z;
		if (num < 0.001f)
		{
			if (z > 0.0 && (double)(v0 * v0) >= (double)(2f * Math.Abs(gravity)) * z)
			{
				return Vector.Create(0.0, 0.0, 1.0);
			}
			return null;
		}
		float num2 = num;
		double num3 = z;
		float num4 = Math.Abs(gravity);
		float num5 = v0 * v0;
		double num6 = (double)(num5 * num5) - (double)num4 * ((double)(num4 * num2 * num2) + (double)(2f * num5) * num3);
		if (num6 < 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("距离", num2);
			buffer[1] = ("高度差", num3);
			buffer[2] = ("初速度", v0);
			buffer[3] = ("重力", num4);
			instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowController] CalculateLaunchAngle 初速度不足或参数设置错误", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		float num7 = (float)Math.Sqrt(num6);
		float num8 = (num5 + num7) / (num4 * num2);
		float num9 = (num5 - num7) / (num4 * num2);
		float num10 = (float)Math.Atan(((((int)launchType == 1) ? new Func<float, float, float>(Math.Max) : new Func<float, float, float>(Math.Min))(Math.Abs(num8), Math.Abs(num9)) == Math.Abs(num8)) ? num8 : num9);
		float num11 = (float)Math.Atan2(val.Y, val.X);
		Rotator val2 = Rotator.Create(num10, num11, 0f);
		Vector val3 = Vector.Create();
		val2.Vector(val3);
		Vector val4 = Vector.Create();
		val4.X = (float)(Math.Cos(num10) * Math.Cos(num11));
		val4.Y = (float)(Math.Cos(num10) * Math.Sin(num11));
		val4.Z = (float)Math.Sin(num10);
		val4.Normalize(9.99999993922529E-09);
		return val4;
	}

	public void RequestChangePilotState(bool isLaunch)
	{
		PilotThrowOperationRequest val = PilotThrowOperationRequest.Create();
		val.OpType = (PilotThrowOperationType)(!isLaunch);
		Net.Instance.Call((ERequestMessageId)20827, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	public static PilotThrowController GetOrCreateInstance()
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
		_Instance = new PilotThrowController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PilotThrowController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
