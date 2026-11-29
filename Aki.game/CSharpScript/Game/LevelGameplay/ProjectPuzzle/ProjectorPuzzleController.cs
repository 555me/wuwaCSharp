using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ProjectPuzzle;

public class ProjectorPuzzleController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartGameplayAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProjectorComponent projectorComponent;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = projectorComponent.WaitForMeshReady().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartGameplayAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				ProjectorModel instance = ProjectorModel.Instance;
				if (instance != null && instance.IsActive)
				{
					if (!result)
					{
						CloseGameplay(callFinishCallback: true);
					}
					else
					{
						AActor attachActor = projectorComponent.AttachActor;
						if (attachActor == null || !((UnrealObject)attachActor).IsValid())
						{
							Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle启动失败，挂点Actor无效", default(ReadOnlySpan<(string, object)>));
							CloseGameplay(callFinishCallback: true);
						}
						else
						{
							instance.AttachActor = attachActor;
							CacheInitialAttachRelativeRotation(attachActor, instance.InitialAttachRelativeRotator);
							if (!SetupShadowCompensationActor(projectorComponent, instance))
							{
								CloseGameplay(callFinishCallback: true);
							}
							else if (!SetupBackgroundDecal(projectorComponent.BackgroundEntityId, projectorComponent.BackgroundDecalPath))
							{
								CloseGameplay(callFinishCallback: true);
							}
							else if (ProjectorModel.Instance != null && ProjectorModel.Instance.IsActive)
							{
								UiManager.Instance.OpenView(EUiViewName.ProjectorPuzzleView);
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string BACKGROUND_DECAL_ATTACH_ACTOR_KEY = "ProjectorDecalAttachActor";

	private const string SPOT_LIGHT_KEY = "SpotLight";

	private const float SHADOW_COMPENSATION_SCALE = 3.3f;

	private const string SHADOW_COMPENSATION_MATERIAL_PATH = "/Game/Aki/Render/Shaders/Scene/Interaction/MaterialInstance/MI_SceneInteraction_PlaneShadow.MI_SceneInteraction_PlaneShadow";

	private static readonly FName SHADOW_COMPENSATION_LIGHT_POINT_POS_NAME = new FName("LightPointPos");

	private const string ROTATION_LOOP_AUDIO_EVENT = "play_sfx_gp_projectorpuzzle_stonerotate_loop";

	private const string ROTATION_RTPC_NAME = "projectorpuzzle_rotation";

	private const float DRAG_RTPC_MAX_ANGULAR_VELOCITY = (float)Math.PI * 2f;

	public static void StartProjectorPuzzle(int entityId, Action<bool> finishCallback)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ProjectorComponent projectorComponent = ValidateAndGetProjectorComponent(entityId, finishCallback);
		if (projectorComponent != null)
		{
			CloseGameplay(callFinishCallback: false, closeView: false);
			ProjectorComponent projectorConfig = projectorComponent.ProjectorConfig;
			Rotator[] targetRotators = projectorComponent.TargetRotators;
			ProjectorModel instance = ProjectorModel.Instance;
			instance.Reset();
			instance.InitFromComponent(dragRotationCoefficient: projectorConfig.DragRotationCoefficient.GetValueOrDefault(), entityId: entityId, rotationSpeed: projectorConfig.RotationSpeed, matchTolerance: projectorConfig.MatchTolerance, targetRotators: targetRotators, finishCallback: finishCallback);
			StartGameplayAsync(projectorComponent);
		}
	}

	[AsyncStateMachine(typeof(_003CStartGameplayAsync_003Ed__9))]
	private static UniTask StartGameplayAsync(ProjectorComponent projectorComponent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartGameplayAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.projectorComponent = projectorComponent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartGameplayAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static ProjectorComponent? ValidateAndGetProjectorComponent(int entityId, Action<bool> finishCallback)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return Fail("ProjectorPuzzle启动失败，实体不存在", default);
		}
		ProjectorComponent component = val.GetComponent<ProjectorComponent>();
		if (component == null)
		{
			return Fail("ProjectorPuzzle启动失败，缺少ProjectorComponent组件", default);
		}
		ProjectorComponent projectorConfig = component.ProjectorConfig;
		if (projectorConfig == null)
		{
			return Fail("ProjectorPuzzle启动失败，缺少ProjectorComponent配置", default);
		}
		if (!component.Pattern.HasValue)
		{
			return Fail("ProjectorPuzzle启动失败，找不到投影仪玩法配置", new ReadOnlySpan<(string, object)>(("ProjectorPatternId", (object)projectorConfig.ProjectorPatternId)));
		}
		if (component.TargetRotators.Length == 0)
		{
			return Fail("ProjectorPuzzle启动失败，RotationTargetAngles为空", default);
		}
		if (string.IsNullOrEmpty(component.MeshPath))
		{
			return Fail("ProjectorPuzzle启动失败，被投影物mesh为空", default);
		}
		int backgroundEntityId = component.BackgroundEntityId;
		string backgroundDecalPath = component.BackgroundDecalPath;
		if (backgroundEntityId == 0 || string.IsNullOrEmpty(backgroundDecalPath))
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BackgroundEntityId", backgroundEntityId);
			buffer[1] = ("BackgroundDecalPath", backgroundDecalPath);
			return Fail("ProjectorPuzzle启动失败，背景板配置缺失", buffer);
		}
		return component;
		ProjectorComponent? Fail(string message, scoped ReadOnlySpan<(string, object?)> pairs)
		{
			Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, message, pairs);
			finishCallback(obj: false);
			return null;
		}
	}

	public static void CloseGameplay(bool callFinishCallback = false, bool closeView = true, bool result = false)
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && instance.IsActive)
		{
			Action<bool>? obj = (callFinishCallback ? instance.FinishCallback : null);
			int backgroundDecalEffectId = instance.BackgroundDecalEffectId;
			if (EffectSystem.Instance.IsValid(backgroundDecalEffectId))
			{
				EffectSystem.Instance.StopEffectById(backgroundDecalEffectId, "[ProjectorPuzzleController] DelayStopBackgroundDecal", immediately: false, false);
			}
			StopRotationAudio();
			ReleaseShadowCompensationActor(instance);
			instance.Reset();
			if (closeView)
			{
				UiManager.Instance.CloseView(EUiViewName.ProjectorPuzzleView);
			}
			obj?.Invoke(result);
		}
	}

	public static void ResetGameplay()
	{
		ProjectorModel instance = ProjectorModel.Instance;
		AActor val = instance?.AttachActor;
		if (instance != null && instance.IsActive && val != null && ((UnrealObject)val).IsValid())
		{
			instance.IsCompleted = false;
			StopRotationAudio();
			instance.ResetInputState();
			ResetAttachActorRotation(val, instance.InitialAttachRelativeRotator);
		}
	}

	public static void BeginInput(float localX, float localY, double width, double height)
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && instance.IsActive && !instance.IsCompleted)
		{
			instance.DragCenterX = localX;
			instance.DragCenterY = localY;
			GetArcballVector(localX, localY, width, height, instance.DragCenterX, instance.DragCenterY, instance.LastArcballVector);
			instance.HasLastArcballVector = true;
		}
	}

	public static void UpdateInput(float localX, float localY, double width, double height)
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance == null || !instance.IsActive || instance.IsCompleted)
		{
			return;
		}
		if (!instance.HasLastArcballVector)
		{
			BeginInput(localX, localY, width, height);
			return;
		}
		GetArcballVector(localX, localY, width, height, instance.DragCenterX, instance.DragCenterY, instance.TempArcballVector);
		if (ShouldRecenterArcball(localX, localY, width, height, instance.DragCenterX, instance.DragCenterY))
		{
			instance.DragCenterX = localX;
			instance.DragCenterY = localY;
			GetArcballVector(localX, localY, width, height, instance.DragCenterX, instance.DragCenterY, instance.TempArcballVector);
			instance.LastArcballVector.DeepCopy(instance.TempArcballVector);
		}
		else
		{
			ApplyArcballRotation(instance.LastArcballVector, instance.TempArcballVector);
			instance.LastArcballVector.DeepCopy(instance.TempArcballVector);
		}
	}

	public static void EndInput()
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && instance.IsActive)
		{
			instance.HasLastArcballVector = false;
		}
	}

	public static void Update(float delta, float rollInput = 0f)
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && instance.IsActive && !instance.IsCompleted)
		{
			if ((double)Math.Abs(rollInput) > 1E-08)
			{
				ApplyRollRotation(rollInput, delta);
			}
			CheckRotationMatch();
			UpdateShadowCompensation();
			UpdateRotationAudio(delta);
		}
	}

	public static void UpdateStickRotation(float inputX, float inputY, float delta)
	{
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		AActor val = instance?.AttachActor;
		if (instance == null || instance.IsCompleted || val == null || !((UnrealObject)val).IsValid() || ((double)Math.Abs(inputX) <= 1E-08 && (double)Math.Abs(inputY) <= 1E-08))
		{
			return;
		}
		float num = delta * 0.001f;
		if (num <= 0f)
		{
			return;
		}
		float rotationSpeed = instance.RotationSpeed;
		if (rotationSpeed <= 0f)
		{
			return;
		}
		float num2 = (0f - inputX) * rotationSpeed * ((float)Math.PI / 180f) * num;
		float num3 = inputY * rotationSpeed * ((float)Math.PI / 180f) * num;
		if (!((double)Math.Abs(num2) <= 1E-08) || !((double)Math.Abs(num3) <= 1E-08))
		{
			if (TryGetReferenceRotation(instance.TempRotator))
			{
				instance.TempRotator.Quaternion(instance.TempQuat2);
				instance.TempAxis.Set(0.0, 0.0, 1.0);
				instance.TempQuat2.RotateVector(instance.TempAxis, instance.TempWorldAxis);
				instance.TempAxis.Set(1.0, 0.0, 0.0);
				instance.TempQuat2.RotateVector(instance.TempAxis, instance.TempArcballVector);
			}
			else
			{
				instance.TempWorldAxis.Set(0.0, 0.0, 1.0);
				instance.TempArcballVector.Set(1.0, 0.0, 0.0);
			}
			if ((double)Math.Abs(num2) > 1E-08 && !instance.TempWorldAxis.IsNearlyZero(1E-08))
			{
				instance.TempWorldAxis.Normalize(9.99999993922529E-09);
				Quat.ConstructorByAxisAngle(instance.TempWorldAxis, num2, instance.TempQuat);
				instance.TempQuat2.FromUeQuat(val.K2_GetActorQuaternion());
				instance.TempQuat.Multiply(instance.TempQuat2, instance.TempQuat2);
				instance.TempQuat2.Rotator(instance.TempRotator);
				val.K2_SetActorRotation(instance.TempRotator.ToUeRotator(), false);
				instance.FrameStickAngle += Math.Abs(num2);
			}
			if ((double)Math.Abs(num3) > 1E-08 && !instance.TempArcballVector.IsNearlyZero(1E-08))
			{
				instance.TempArcballVector.Normalize(9.99999993922529E-09);
				Quat.ConstructorByAxisAngle(instance.TempArcballVector, num3, instance.TempQuat);
				instance.TempQuat2.FromUeQuat(val.K2_GetActorQuaternion());
				instance.TempQuat.Multiply(instance.TempQuat2, instance.TempQuat2);
				instance.TempQuat2.Rotator(instance.TempRotator);
				val.K2_SetActorRotation(instance.TempRotator.ToUeRotator(), false);
				instance.FrameStickAngle += Math.Abs(num3);
			}
		}
	}

	private static bool SetupBackgroundDecal(int backgroundEntityId, string decalPath)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance == null || !instance.IsActive)
		{
			return false;
		}
		WorldEntity worldEntity = (CreatureModel.Instance?.GetEntityByPbDataId(backgroundEntityId))?.Entity;
		if (worldEntity == null || !((Entity)worldEntity).IsInit)
		{
			Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle背景板实体无效", new ReadOnlySpan<(string, object)>(("BackgroundEntityId", (object)backgroundEntityId)));
			return false;
		}
		SceneItemActorComponent component = ((Entity)worldEntity).GetComponent<SceneItemActorComponent>();
		AActor val = component?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle背景板Actor无效", new ReadOnlySpan<(string, object)>(("BackgroundEntityId", (object)backgroundEntityId)));
			return false;
		}
		AActor val2 = component?.GetActorInSceneInteraction("ProjectorDecalAttachActor");
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BackgroundEntityId", backgroundEntityId);
			buffer[1] = ("AttachActorKey", "ProjectorDecalAttachActor");
			instance2.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle背景贴花挂点Actor无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val3 = val2.D_K2_GetActorLocation();
		value.SetLocation(ref val3);
		FQuat val4 = val2.K2_GetActorQuaternion();
		value.SetRotation(ref val4);
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), decalPath, "[ProjectorPuzzleController] SpawnBackgroundDecal");
		if (!EffectSystem.Instance.IsValid(num))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("decalPath", decalPath);
			buffer2[1] = ("BackgroundEntityId", backgroundEntityId);
			instance3.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle背景贴花加载失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		EffectSystem.Instance.GetEffectActor(num).K2_AttachToActor(val2, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		instance.BackgroundDecalEffectId = num;
		instance.BackgroundActor = val;
		return true;
	}

	private static void CheckRotationMatch()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		AActor val = instance?.AttachActor;
		if (instance == null || instance.IsCompleted || val == null || !((UnrealObject)val).IsValid() || instance.TargetRotators.Length == 0)
		{
			return;
		}
		Rotator tempRotator = instance.TempRotator;
		FRotator val2 = val.K2_GetActorRotation();
		tempRotator.FromUeRotator(ref val2);
		float matchTolerance = instance.MatchTolerance;
		Rotator[] targetRotators = instance.TargetRotators;
		foreach (Rotator val3 in targetRotators)
		{
			if (instance.TempRotator.Equals(val3, matchTolerance))
			{
				OnRotationCompleted();
				break;
			}
		}
	}

	private static void OnRotationCompleted()
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && !instance.IsCompleted)
		{
			instance.IsCompleted = true;
			FinishGameplay();
		}
	}

	private static void FinishGameplay()
	{
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null && instance.IsActive)
		{
			CloseGameplay(callFinishCallback: true, closeView: true, result: true);
		}
	}

	private static void ApplyArcballRotation(Vector from, Vector to)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		AActor val = instance?.AttachActor;
		if (instance == null || instance.IsCompleted || val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		to.CrossProduct(from, instance.TempAxis);
		if (instance.TempAxis.IsNearlyZero(1E-08))
		{
			return;
		}
		float num = (float)Math.Acos(MathUtils.Instance.Clamp(from.DotProduct(to), -1.0, 1.0));
		if (!((double)num <= 1E-08))
		{
			float dragRotationCoefficient = instance.DragRotationCoefficient;
			if (dragRotationCoefficient > 0f)
			{
				num *= dragRotationCoefficient;
			}
			double x = instance.TempAxis.X;
			instance.TempAxis.X = instance.TempAxis.Y;
			instance.TempAxis.Y = x;
			instance.TempAxis.Normalize(9.99999993922529E-09);
			if (TryGetReferenceRotation(instance.TempRotator))
			{
				instance.TempRotator.Quaternion(instance.TempQuat2);
				instance.TempQuat2.RotateVector(instance.TempAxis, instance.TempWorldAxis);
			}
			else
			{
				instance.TempWorldAxis.DeepCopy(instance.TempAxis);
			}
			Quat.ConstructorByAxisAngle(instance.TempWorldAxis, num, instance.TempQuat);
			instance.TempQuat2.FromUeQuat(val.K2_GetActorQuaternion());
			instance.TempQuat.Multiply(instance.TempQuat2, instance.TempQuat2);
			instance.TempQuat2.Rotator(instance.TempRotator);
			val.K2_SetActorRotation(instance.TempRotator.ToUeRotator(), false);
			instance.FrameDragAngle += Math.Abs(num);
		}
	}

	private static void ApplyRollRotation(float rollInput, float delta)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		AActor val = instance?.AttachActor;
		if (instance == null || instance.IsCompleted || val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		float num = delta * 0.001f;
		if (num <= 0f)
		{
			return;
		}
		float rotationSpeed = instance.RotationSpeed;
		if (rotationSpeed <= 0f)
		{
			return;
		}
		float num2 = rollInput * rotationSpeed * ((float)Math.PI / 180f) * num;
		if (!((double)Math.Abs(num2) <= 1E-08))
		{
			instance.TempAxis.Set(0.0, 1.0, 0.0);
			if (TryGetReferenceRotation(instance.TempRotator))
			{
				instance.TempRotator.Quaternion(instance.TempQuat2);
				instance.TempQuat2.RotateVector(instance.TempAxis, instance.TempWorldAxis);
			}
			else
			{
				instance.TempWorldAxis.Set(0.0, 1.0, 0.0);
			}
			if (!instance.TempWorldAxis.IsNearlyZero(1E-08))
			{
				instance.TempWorldAxis.Normalize(9.99999993922529E-09);
				Quat.ConstructorByAxisAngle(instance.TempWorldAxis, num2, instance.TempQuat);
				instance.TempQuat2.FromUeQuat(val.K2_GetActorQuaternion());
				instance.TempQuat.Multiply(instance.TempQuat2, instance.TempQuat2);
				instance.TempQuat2.Rotator(instance.TempRotator);
				val.K2_SetActorRotation(instance.TempRotator.ToUeRotator(), false);
				instance.FrameStickAngle += Math.Abs(num2);
			}
		}
	}

	private static void GetArcballVector(float localX, float localY, double width, double height, float centerX, float centerY, Vector outValue)
	{
		double num = width * 0.5;
		double num2 = height * 0.5;
		if (num <= 0.0 || num2 <= 0.0)
		{
			outValue.Reset();
			return;
		}
		double num3 = MathUtils.Instance.Clamp((double)(localX - centerX) / num, -1.0, 1.0);
		double num4 = MathUtils.Instance.Clamp((double)(localY - centerY) / num2, -1.0, 1.0);
		double num5 = num3 * num3 + num4 * num4;
		double num6 = 0.0;
		if (num5 <= 1.0)
		{
			num6 = Math.Sqrt(1.0 - num5);
		}
		else if (num5 > 1E-08)
		{
			double num7 = Math.Sqrt(num5);
			num3 /= num7;
			num4 /= num7;
			num6 = 0.0;
		}
		outValue.Set(num6, num3, num4);
	}

	private static bool ShouldRecenterArcball(float localX, float localY, double width, double height, float centerX, float centerY)
	{
		double num = width * 0.5;
		double num2 = height * 0.5;
		if (num <= 0.0 || num2 <= 0.0)
		{
			return false;
		}
		double num3 = (double)(localX - centerX) / num;
		double num4 = (double)(localY - centerY) / num2;
		return num3 * num3 + num4 * num4 >= 1.0;
	}

	private static bool TryGetReferenceRotation(Rotator outValue)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ProjectorModel.Instance?.BackgroundActor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			FRotator val2 = val.K2_GetActorRotation();
			outValue.FromUeRotator(ref val2);
			return true;
		}
		return false;
	}

	private static void CacheInitialAttachRelativeRotation(AActor actor, Rotator outValue)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		USceneComponent val = actor.K2_GetRootComponent();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			FRotator relativeRotation = val.RelativeRotation;
			outValue.FromUeRotator(ref relativeRotation);
		}
		else
		{
			outValue.Set(0f, 0f, 0f);
			Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle缓存挂点初始相对旋转失败，RootComponent无效", default(ReadOnlySpan<(string, object)>));
		}
	}

	private static void ResetAttachActorRotation(AActor actor, Rotator initialRotator)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = new FHitResult();
		actor.K2_SetActorRelativeRotation(initialRotator.ToUeRotator(), false, ref val, false);
	}

	private static void UpdateRotationAudio(float delta)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance == null || !instance.IsActive)
		{
			return;
		}
		AActor attachActor = instance.AttachActor;
		if (attachActor != null && ((UnrealObject)attachActor).IsValid())
		{
			float frameDragAngle = instance.FrameDragAngle;
			float frameStickAngle = instance.FrameStickAngle;
			instance.FrameDragAngle = 0f;
			instance.FrameStickAngle = 0f;
			float num = delta * 0.001f;
			bool flag = (double)(frameDragAngle + frameStickAngle) > 1E-08 && num > 0f;
			if (flag && instance.RotationAudioHandle <= 0)
			{
				instance.RotationAudioHandle = AudioSystem.Instance.PostEvent("play_sfx_gp_projectorpuzzle_stonerotate_loop", attachActor, (Nullable)null);
			}
			else if (!flag && instance.RotationAudioHandle > 0)
			{
				AudioSystem.Instance.ExecuteAction(instance.RotationAudioHandle, (EAudioActionType)0, (Nullable)null);
				instance.RotationAudioHandle = 0;
			}
			if (num > 0f)
			{
				float num2 = instance.RotationSpeed * ((float)Math.PI / 180f);
				float val = (((double)num2 > 1E-08) ? MathUtils.Instance.Clamp(frameStickAngle / num / num2, 0f, 1f) : 0f);
				float val2 = MathUtils.Instance.Clamp(frameDragAngle / num / ((float)Math.PI * 2f), 0f, 1f);
				float num3 = Math.Max(val, val2);
				AudioSystem.Instance.SetRtpcValue("projectorpuzzle_rotation", num3, (Nullable)new SetRtpcValueArgs
				{
					Actor = attachActor
				});
			}
		}
	}

	private static void StopRotationAudio()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance != null)
		{
			if (instance.RotationAudioHandle > 0)
			{
				AudioSystem.Instance.ExecuteAction(instance.RotationAudioHandle, (EAudioActionType)0, (Nullable)null);
				instance.RotationAudioHandle = 0;
			}
			instance.FrameDragAngle = 0f;
			instance.FrameStickAngle = 0f;
			AActor attachActor = instance.AttachActor;
			if (attachActor != null && ((UnrealObject)attachActor).IsValid())
			{
				AudioSystem.Instance.SetRtpcValue("projectorpuzzle_rotation", 0f, (Nullable)new SetRtpcValueArgs
				{
					Actor = attachActor
				});
			}
		}
	}

	private static bool SetupShadowCompensationActor(ProjectorComponent projectorComponent, ProjectorModel model)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		AStaticMeshActor projectedActor = projectorComponent.ProjectedActor;
		if (projectedActor == null || !((UnrealObject)projectedActor).IsValid())
		{
			return false;
		}
		UStaticMeshComponent staticMeshComponent = projectedActor.StaticMeshComponent;
		UStaticMesh val = ((staticMeshComponent != null) ? staticMeshComponent.StaticMesh : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		AActor val2 = ActorSystem.Instance.Get(AStaticMeshActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		AStaticMeshActor shadowActor = (AStaticMeshActor)(object)((val2 is AStaticMeshActor) ? val2 : null);
		if (shadowActor == null || !((UnrealObject)shadowActor).IsValid())
		{
			Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle阴影补偿Actor创建失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UStaticMeshComponent shadowMeshComp = shadowActor.StaticMeshComponent;
		if (shadowMeshComp == null)
		{
			ActorSystem.Instance.Put("[ProjectorPuzzleController] ShadowActorNoMeshComp", (AActor)(object)shadowActor, (TClearFunction)null);
			return false;
		}
		((USceneComponent)shadowMeshComp).SetMobility((EComponentMobility)2);
		shadowMeshComp.SetStaticMesh(val);
		((UPrimitiveComponent)shadowMeshComp).SetCastShadow(false);
		((UPrimitiveComponent)shadowMeshComp).MobileCastShadow = false;
		if (!string.IsNullOrEmpty("/Game/Aki/Render/Shaders/Scene/Interaction/MaterialInstance/MI_SceneInteraction_PlaneShadow.MI_SceneInteraction_PlaneShadow"))
		{
			ResourceSystem.Instance.LoadAsync<UMaterialInterface>("/Game/Aki/Render/Shaders/Scene/Interaction/MaterialInstance/MI_SceneInteraction_PlaneShadow.MI_SceneInteraction_PlaneShadow", (Action<UMaterialInterface, string>)((UMaterialInterface? mat, string _) =>
			{
				//IL_0138: Unknown result type (might be due to invalid IL or missing references)
				//IL_013e: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0206: Unknown result type (might be due to invalid IL or missing references)
				//IL_020d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0240: Unknown result type (might be due to invalid IL or missing references)
				ProjectorModel instance = ProjectorModel.Instance;
				if (instance != null && instance.IsActive)
				{
					if (!((UnrealObject)shadowActor).IsValid() || !((UnrealObject)shadowMeshComp).IsValid())
					{
						instance.ShadowCompensationActor = null;
					}
					else if (mat == null || !((UnrealObject)mat).IsValid())
					{
						Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle阴影补偿材质加载失败", new ReadOnlySpan<(string, object)>(("MaterialPath", (object)"/Game/Aki/Render/Shaders/Scene/Interaction/MaterialInstance/MI_SceneInteraction_PlaneShadow.MI_SceneInteraction_PlaneShadow")));
						ReleaseShadowCompensationActor(instance);
					}
					else if (!((EntityComponent)projectorComponent).Valid)
					{
						Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle阴影补偿材质回调时ProjectorComponent已失效", default(ReadOnlySpan<(string, object)>));
						ReleaseShadowCompensationActor(instance);
					}
					else
					{
						SceneItemActorComponent component = ((EntityComponent)projectorComponent).Entity.GetComponent<SceneItemActorComponent>();
						if (component == null)
						{
							Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorComponent找不到SceneItemActorComponent组件", default(ReadOnlySpan<(string, object)>));
							ReleaseShadowCompensationActor(instance);
						}
						else
						{
							AActor actorInSceneInteraction = component.GetActorInSceneInteraction("SpotLight");
							if (actorInSceneInteraction == null || !((UnrealObject)actorInSceneInteraction).IsValid())
							{
								Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorComponent找不到Light挂点Actor", new ReadOnlySpan<(string, object)>(("Key", (object)"SpotLight")));
								ReleaseShadowCompensationActor(instance);
							}
							else
							{
								UMaterialInstanceDynamic val3 = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)shadowActor, mat, default(FName), (EMIDCreationFlags)0);
								if (val3 == null || !((UnrealObject)val3).IsValid())
								{
									Log.Instance.Warn((ELogModule)337, (ELogAuthor)101, "ProjectorPuzzle阴影补偿动态材质实例创建失败", default(ReadOnlySpan<(string, object)>));
									ReleaseShadowCompensationActor(instance);
								}
								else
								{
									for (int i = 0; i < ((UPrimitiveComponent)shadowMeshComp).GetNumMaterials(); i++)
									{
										((UPrimitiveComponent)shadowMeshComp).SetMaterial(i, (UMaterialInterface)(object)val3);
									}
									Vector val4 = Vector.Create((IVector)(object)actorInSceneInteraction.D_K2_GetActorLocation());
									FLinearColor val5 = new FLinearColor((float)val4.X, (float)val4.Y, (float)val4.Z, 0f);
									val3.SetVectorParameterValue(SHADOW_COMPENSATION_LIGHT_POINT_POS_NAME, val5);
									AStaticMeshActor projectedActor2 = projectorComponent.ProjectedActor;
									if (projectedActor2 != null && ((UnrealObject)projectedActor2).IsValid())
									{
										((AActor)shadowActor).D_K2_SetActorLocationAndRotation(((AActor)projectedActor2).D_K2_GetActorLocation(), ((AActor)projectedActor2).K2_GetActorRotation(), false, ref WorldGlobal.SweepHitResult, false);
										((AActor)shadowActor).D_SetActorScale3D(new FVectorDouble(3.299999952316284, 3.299999952316284, 3.299999952316284));
									}
								}
							}
						}
					}
				}
			}), 100, "js_undefined");
		}
		model.ShadowCompensationActor = shadowActor;
		return true;
	}

	private static void UpdateShadowCompensation()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ProjectorModel instance = ProjectorModel.Instance;
		if (instance == null || !instance.IsActive)
		{
			return;
		}
		AStaticMeshActor shadowCompensationActor = instance.ShadowCompensationActor;
		if (shadowCompensationActor != null && ((UnrealObject)shadowCompensationActor).IsValid())
		{
			AActor attachActor = instance.AttachActor;
			if (attachActor != null && ((UnrealObject)attachActor).IsValid())
			{
				FRotator val = attachActor.K2_GetActorRotation();
				((AActor)shadowCompensationActor).K2_SetActorRotation(val, false);
			}
		}
	}

	private static void ReleaseShadowCompensationActor(ProjectorModel model)
	{
		AStaticMeshActor shadowCompensationActor = model.ShadowCompensationActor;
		if (shadowCompensationActor != null && ((UnrealObject)shadowCompensationActor).IsValid())
		{
			ActorSystem.Instance.Put("[ProjectorPuzzleController] ReleaseShadowCompensationActor", (AActor)(object)shadowCompensationActor, (TClearFunction)null);
		}
		model.ShadowCompensationActor = null;
	}

	static ProjectorPuzzleController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
