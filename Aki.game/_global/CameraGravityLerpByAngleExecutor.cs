using System;

public class CameraGravityLerpByAngleExecutor : BaseCameraGravityLerpExecutor
{
	protected override float UpdateInternal(float deltaTime)
	{
		float num = LerpConfig.LerpAngleVelocity * deltaTime;
		double num2 = Math.Acos(MathUtils.Instance.Clamp(Vector.DotProduct(Owner.GetCurrentCameraGravityDirect(), Owner.GetGravityEndLerpVector()), -1.0, 1.0)) * 57.295780181884766;
		float num3 = ((num2 > 0.0) ? ((float)MathUtils.Instance.Clamp((double)num / num2, 0.0, 1.0)) : 1f);
		bool flag = SqLerpGravityVector(Owner.GetCurrentCameraGravityDirect(), Owner.GetGravityEndLerpVector(), num3, TempVector);
		InternalSetCameraGravityDirect(TempVector, FlatAngleGravityQuatAxis, FlatAngleGravityQuatSign);
		if (BaseCameraGravityLerpExecutor.Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("alpha", num3);
			buffer[1] = ("lerpAngle", num);
			buffer[2] = ("deltaAngle", num2);
			buffer[3] = ("flatAngle", flag);
			buffer[4] = ("GravityDirect", ((object)Owner.GetCurrentCameraGravityDirect()).ToString());
			buffer[5] = ("LerpConfig", LerpConfig.ToString());
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]插值设置重力方向[更新][角速度]", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num3;
	}
}
