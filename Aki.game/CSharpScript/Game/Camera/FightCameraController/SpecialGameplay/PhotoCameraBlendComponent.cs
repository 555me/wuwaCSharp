using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Blend)]
public class PhotoCameraBlendComponent : PhotoCameraComponentBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBlend_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCameraBlendComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected Obj, but got Unknown
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoCameraBlendComponent photoCameraBlendComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					VirtualPhotoCamera virtualCamera = photoCameraBlendComponent.Host.VirtualCamera;
					photoCameraBlendComponent.EndCenter.DeepCopy(virtualCamera.CameraCenter);
					virtualCamera.DesiredWorldLocation.Subtraction(photoCameraBlendComponent.EndCenter, photoCameraBlendComponent.EndDir);
					photoCameraBlendComponent.EndRadius = (float)photoCameraBlendComponent.EndDir.Size();
					photoCameraBlendComponent.EndDir.Normalize(9.99999993922529E-09);
					photoCameraBlendComponent.EndFov = virtualCamera.Fov;
					virtualCamera.DesiredWorldRotation.Quaternion(photoCameraBlendComponent.TmpReal);
					photoCameraBlendComponent.ComputeDelta(photoCameraBlendComponent.TmpReal, virtualCamera.DesiredWorldLocation, photoCameraBlendComponent.EndCenter, photoCameraBlendComponent.EndDelta);
					Quat.FindBetween(photoCameraBlendComponent.StartDir, photoCameraBlendComponent.EndDir, photoCameraBlendComponent.StartToEndQuat);
					photoCameraBlendComponent.DollyConstant = photoCameraBlendComponent.StartRadius * (float)Math.Tan((double)photoCameraBlendComponent.StartFov * 0.5 * 0.01745329238474369);
					photoCameraBlendComponent.Elapsed = 0f;
					photoCameraBlendComponent.Duration = 2f;
					photoCameraBlendComponent.Pending = new CustomPromise();
					UniTask promise = photoCameraBlendComponent.Pending.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBlend_003Ed__31>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private const float MODE_BLEND_TIME = 2f;

	private const bool DOLLY_ZOOM = true;

	private const float DEFAULT_DOLLY_CONVERGE_POWER = 2f;

	private float Elapsed;

	private float Duration;

	private readonly Vector StartCenter = Vector.Create();

	private readonly Vector EndCenter = Vector.Create();

	private readonly Vector StartDir = Vector.Create();

	private float StartRadius;

	private float StartFov;

	private readonly Vector EndDir = Vector.Create();

	private float EndRadius;

	private float EndFov;

	private float DollyConstant;

	private readonly Quat StartDelta = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat EndDelta = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpCenter = Vector.Create();

	private readonly Vector TmpDir = Vector.Create();

	private readonly Vector TmpLocation = Vector.Create();

	private readonly Quat StartToEndQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpLookAt = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpInverse = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpDelta = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpReal = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpFinal = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TmpRotator = Rotator.Create();

	private CustomPromise? Pending;

	public bool IsBlending => Pending != null;

	public void CaptureStart()
	{
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		StartCenter.DeepCopy(virtualCamera.CameraCenter);
		virtualCamera.WorldLocation.Subtraction(StartCenter, StartDir);
		StartRadius = (float)StartDir.Size();
		StartDir.Normalize(9.99999993922529E-09);
		StartFov = virtualCamera.Fov;
		virtualCamera.WorldRotation.Quaternion(TmpReal);
		ComputeDelta(TmpReal, virtualCamera.WorldLocation, StartCenter, StartDelta);
	}

	[AsyncStateMachine(typeof(_003CBlend_003Ed__31))]
	public UniTask Blend()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBlend_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBlend_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		if (Pending != null)
		{
			VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
			Elapsed += deltaTime;
			float num = MathUtils.Instance.Clamp(Elapsed / Duration, 0f, 1f);
			Vector.Lerp(StartCenter, EndCenter, (double)num, TmpCenter);
			virtualCamera.CameraCenter.DeepCopy(TmpCenter);
			Quat.Slerp(Quat.IdentityProxy, StartToEndQuat, num, TmpQuat);
			TmpQuat.RotateVector(StartDir, TmpDir);
			float num2 = MathUtils.Instance.Lerp(StartRadius, EndRadius, num);
			TmpDir.Multiply((double)num2, TmpLocation);
			TmpLocation.Addition(TmpCenter, virtualCamera.DesiredWorldLocation);
			LookAtQuat(virtualCamera.DesiredWorldLocation, TmpCenter, TmpLookAt);
			Quat.Slerp(StartDelta, EndDelta, num, TmpDelta);
			TmpDelta.Multiply(TmpLookAt, TmpFinal);
			TmpFinal.Rotator(virtualCamera.DesiredWorldRotation);
			if ((double)num2 > 0.0001)
			{
				float num3 = 2f * (float)Math.Atan(DollyConstant / num2) * 57.29578f;
				float num4 = ConfigCommonParamById.GetFloatConfig("PhotoCameraDollyConvergePower") ?? 2f;
				float num5 = (float)Math.Pow(num, num4);
				virtualCamera.Fov = MathUtils.Instance.Lerp(num3, EndFov, num5);
			}
			else
			{
				virtualCamera.Fov = MathUtils.Instance.Lerp(StartFov, EndFov, num);
			}
			Nullable val = Host.CurrentConfig?.CommonConfig.FovRange;
			if (val.HasValue)
			{
				virtualCamera.Fov = MathUtils.Instance.Clamp(virtualCamera.Fov, val.Value.X, val.Value.Y);
			}
			if (num >= 1f)
			{
				BlendFinish();
			}
		}
	}

	protected override void OnDestroy()
	{
		BlendFinish();
	}

	private void LookAtQuat(Vector from, Vector to, Quat @out)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Rotator tmpRotator = TmpRotator;
		FVectorDouble val = from.ToUeVector(false);
		FVectorDouble val2 = to.ToUeVector(false);
		FRotator val3 = UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val2);
		tmpRotator.FromUeRotator(ref val3);
		TmpRotator.Quaternion(@out);
	}

	private void ComputeDelta(Quat real, Vector camPos, Vector center, Quat @out)
	{
		LookAtQuat(camPos, center, TmpLookAt);
		TmpLookAt.Inverse(TmpInverse);
		real.Multiply(TmpInverse, @out);
	}

	private void BlendFinish()
	{
		if (Pending != null)
		{
			CustomPromise? pending = Pending;
			Pending = null;
			Duration = 0f;
			pending.SetResult();
		}
	}
}
