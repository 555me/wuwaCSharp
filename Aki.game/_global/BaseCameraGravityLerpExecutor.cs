using System;
using UnrealEngine;

public class BaseCameraGravityLerpExecutor : IStaticVariableResetter
{
	private const float COS_30_DEG = 0.8660254f;

	protected const float NearOppositeGravityAngleToleranceDeg = 5f;

	public CameraGravityController? Owner;

	public CameraGravityLerpConfig LerpConfig = new CameraGravityLerpConfig();

	public bool IsFinished;

	public static bool Debug;

	protected readonly Vector TempVector = Vector.Create();

	protected readonly Vector TempVector2 = Vector.Create();

	protected readonly Vector TempVector3 = Vector.Create();

	protected readonly Vector TempVector4 = Vector.Create();

	protected readonly Vector TempVector5 = Vector.Create();

	protected readonly Vector TempVector6 = Vector.Create();

	protected readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat ModelBufferStartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat ModelBufferTargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat ModelBufferInverseQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Quat ModelBufferDeltaQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Vector FlatAngleGravityQuatAxis = Vector.Create();

	public float FlatAngleGravityQuatSign = 1f;

	public bool HasStableModelBufferAxis;

	protected bool HasFlatAngleGravityQuatAxis;

	static BaseCameraGravityLerpExecutor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init(CameraGravityController owner, CameraGravityLerpConfig lerpConfig)
	{
		Owner = owner;
		LerpConfig.DeepCopy(lerpConfig);
		IsFinished = false;
		HasFlatAngleGravityQuatAxis = false;
		HasStableModelBufferAxis = false;
		FlatAngleGravityQuatAxis.DeepCopy(Vector.RightVectorProxy);
		FlatAngleGravityQuatSign = 1f;
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("config", LerpConfig.ToString());
			buffer[1] = ("GravityDirect", ((object)Owner.GetCurrentCameraGravityDirect()).ToString());
			buffer[2] = ("FlatAngleGravityQuatSign", FlatAngleGravityQuatSign);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]插值设置重力方向[开始]", (ReadOnlySpan<(string, object)>)buffer);
		}
		InitInternal();
	}

	public void Update(float deltaTime)
	{
		if (EnableUpdate())
		{
			float num = UpdateInternal(deltaTime);
			DrawDebugInfo();
			if (num >= 1f)
			{
				Finish();
			}
		}
	}

	public bool EnableUpdate()
	{
		return !IsFinished;
	}

	private void DrawDebugInfo()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (Debug)
		{
			Owner.DrawCameraGravityDebugLine(FlatAngleGravityQuatAxis, CameraGravityLerpDebugColors.Yellow);
			Owner.DrawCameraGravityDebugLine(Owner.GetGravityStartLerpVector(), CameraGravityLerpDebugColors.Red);
			Owner.DrawCameraGravityDebugLine(Owner.GetGravityEndLerpVector(), CameraGravityLerpDebugColors.White);
			Owner.DrawCameraGravityDebugArrow(Owner.Camera.GravityUp, CameraGravityLerpDebugColors.Pink);
			Owner.DrawCameraGravityDebugArrow(Vector.UpVectorProxy, CameraGravityLerpDebugColors.Orange);
		}
	}

	private void DrawGravityQuatDebugInfo(FLinearColor gravityForwardColor)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (Debug)
		{
			TempQuat.RotateVector(Vector.ForwardVectorProxy, TempVector5);
			Owner.DrawCameraGravityDebugArrow(TempVector5, gravityForwardColor);
			TempVector6.Set(TempQuat.X, TempQuat.Y, TempQuat.Z);
			if (TempQuat.W < 0.0)
			{
				TempVector6.MultiplyEqual(-1.0);
			}
			Owner.DrawCameraGravityDebugArrow(TempVector6, CameraGravityLerpDebugColors.Magenta);
		}
	}

	protected void InternalSetCameraGravityDirect(Vector gravityDirect, Vector flatAngleAxis, float flatAngleSign = 1f)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!gravityDirect.IsNormalized())
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[CameraGravity]设置相机重力方向失败，因为不是归一化的向量", new ReadOnlySpan<(string, object)>(("gravityDirect", (object)gravityDirect)));
			return;
		}
		FightCameraLogicComponent camera = Owner.Camera;
		camera.GravityDirect.DeepCopy(gravityDirect);
		camera.GravityDirect.UnaryNegation(camera.GravityUp);
		if (Owner.Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.锁定镜头重力空间方向"]))
		{
			if (Math.Abs(camera.GravityUp.DotProduct(Vector.ForwardVectorProxy)) < 0.9999)
			{
				MathUtils.Instance.LookRotationUpFirst(Vector.ForwardVectorProxy, camera.GravityUp, (object)TempQuat);
			}
			else
			{
				MathUtils.Instance.LookRotationUpFirst(Vector.UpVectorProxy, camera.GravityUp, (object)TempQuat);
			}
			DrawGravityQuatDebugInfo(CameraGravityLerpDebugColors.Green);
		}
		else if (!IsNearOppositeGravityVector(Vector.UpVectorProxy, camera.GravityUp))
		{
			Quat.FindBetween(Vector.UpVectorProxy, camera.GravityUp, TempQuat);
			DrawGravityQuatDebugInfo(CameraGravityLerpDebugColors.Green);
		}
		else
		{
			Quat.ConstructorByAxisAngle(flatAngleAxis, (float)(Math.PI * (double)flatAngleSign), TempQuat);
			DrawGravityQuatDebugInfo(CameraGravityLerpDebugColors.Blue);
		}
		camera.GravityQuat.DeepCopy(TempQuat);
		camera.GravityQuat.Inverse(camera.GravityInverseQuat);
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CameraGravityDirect", camera.GravityDirect);
			buffer[1] = ("GravityQuaternion", camera.GravityQuat);
			buffer[2] = ("flatAngleAxis", flatAngleAxis);
			buffer[3] = ("Rotation", camera.GravityQuat.Rotator((Rotator)null));
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]SetCameraGravityMode", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected bool SqLerpGravityVector(Vector from, Vector to, float alpha, Vector @out)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Vector tempVector = TempVector4;
		Owner.Camera.GetCameraTargetForward(tempVector);
		tempVector.CrossProduct(from, TempVector2);
		if (!TempVector2.Normalize(9.99999993922529E-09))
		{
			TempVector2.DeepCopy(Vector.RightVectorProxy);
			if (MathUtils.Instance.IsNearlyEqual(Math.Abs(Vector.DotProduct(TempVector2, from)), 1.0, (double?)0.009999999776482582))
			{
				TempVector2.DeepCopy(Vector.ForwardVectorProxy);
			}
		}
		from.CrossProduct(TempVector2, TempVector3);
		if (Debug)
		{
			Owner.DrawCameraGravityDebugArrow(TempVector2, CameraGravityLerpDebugColors.Gray);
			Owner.DrawCameraGravityDebugArrow(tempVector, CameraGravityLerpDebugColors.Brown);
		}
		TempVector3.Normalize(9.99999993922529E-09);
		FlatAngleGravityQuatAxis.DeepCopy(TempVector3);
		if (!IsNearOppositeGravityVector(from, to))
		{
			MathUtils.Instance.SqLerpVector(from, to, alpha, @out);
			return false;
		}
		float num = (FlatAngleGravityQuatSign = ResolveNearOppositeGravitySign(TempVector3, tempVector));
		HasFlatAngleGravityQuatAxis = true;
		Quat.ConstructorByAxisAngle(TempVector3, (float)(Math.PI * (double)alpha * (double)num), TempQuat);
		TempQuat.RotateVector(from, @out);
		return true;
	}

	protected bool IsNearOppositeGravityVector(Vector from, Vector to)
	{
		return Math.Abs(Math.Acos(MathUtils.Instance.Clamp(Vector.DotProduct(from, to), -1.0, 1.0)) * 57.295780181884766 - 180.0) <= 5.0;
	}

	protected float ResolveNearOppositeGravitySign(Vector flatAngleAxis, Vector cameraTargetForward)
	{
		float? num = TryResolveNearOppositeGravitySignByModelBuffer(flatAngleAxis);
		if (num.HasValue)
		{
			return num.Value;
		}
		if (!HasFlatAngleGravityQuatAxis)
		{
			return (Vector.DotProduct(Owner.Camera.CameraForward, cameraTargetForward) >= 0.0) ? 1 : (-1);
		}
		return FlatAngleGravityQuatSign;
	}

	protected float? TryResolveNearOppositeGravitySignByModelBuffer(Vector flatAngleAxis)
	{
		if (HasStableModelBufferAxis)
		{
			return FlatAngleGravityQuatSign;
		}
		FightCameraLogicComponent camera = Owner.Camera;
		bool flag;
		if (camera.EnableFocusOnVehicle)
		{
			VehicleAnimationComponent? vehicleAnimationComponent = camera.VehicleAnimationComponent;
			if (vehicleAnimationComponent != null && ((EntityComponent)vehicleAnimationComponent).Valid)
			{
				flag = camera.VehicleAnimationComponent.TryGetModelBufferLerpWorldRotation(ModelBufferStartQuat, ModelBufferTargetQuat);
				goto IL_009a;
			}
		}
		EntityHandle? characterEntityHandle = camera.CharacterEntityHandle;
		object obj;
		if (characterEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = characterEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
		flag = characterAnimationComponent != null && ((EntityComponent)characterAnimationComponent).Valid && characterAnimationComponent.TryGetModelBufferLerpWorldRotation(ModelBufferStartQuat, ModelBufferTargetQuat);
		goto IL_009a;
		IL_009a:
		if (!flag)
		{
			return null;
		}
		ModelBufferStartQuat.Inverse(ModelBufferInverseQuat);
		ModelBufferTargetQuat.Multiply(ModelBufferInverseQuat, ModelBufferDeltaQuat);
		if (!ModelBufferDeltaQuat.Normalize(1E-06f))
		{
			return null;
		}
		double num = MathUtils.Instance.Clamp(ModelBufferDeltaQuat.W, -1.0, 1.0);
		double num2 = Math.Sqrt(1.0 - num * num);
		if (num2 < 9.999999747378752E-05)
		{
			return null;
		}
		double num3 = ModelBufferDeltaQuat.X / num2 * flatAngleAxis.X + ModelBufferDeltaQuat.Y / num2 * flatAngleAxis.Y + ModelBufferDeltaQuat.Z / num2 * flatAngleAxis.Z;
		if (ModelBufferDeltaQuat.W < 0.0)
		{
			num3 = 0.0 - num3;
		}
		if (Math.Abs(num3) < 0.8660253882408142)
		{
			return null;
		}
		HasStableModelBufferAxis = true;
		return (num3 >= 0.0) ? 1 : (-1);
	}

	protected void Finish()
	{
		IsFinished = true;
		InternalSetCameraGravityDirect(Owner.GetGravityEndLerpVector(), FlatAngleGravityQuatAxis, FlatAngleGravityQuatSign);
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("config", LerpConfig.ToString());
			buffer[1] = ("GravityDirect", ((object)Owner.GetCurrentCameraGravityDirect()).ToString());
			buffer[2] = ("FlatAngleGravityQuatSign", FlatAngleGravityQuatSign);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]插值设置重力方向[结束]", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected virtual void InitInternal()
	{
	}

	protected virtual float UpdateInternal(float deltaTime)
	{
		return 1f;
	}

	public static void CreateStaticDefaultValue()
	{
		Debug = false;
	}

	public static void ResetStaticDefaultValue()
	{
		Debug = false;
	}
}
