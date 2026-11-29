using System;

public class CameraGravityLerpByTimeExecutor : BaseCameraGravityLerpExecutor
{
	protected float LerpTime;

	protected override void InitInternal()
	{
		LerpTime = 0f;
		if (LerpConfig.LerpTime <= 0f)
		{
			Finish();
		}
	}

	protected override float UpdateInternal(float deltaTime)
	{
		LerpTime += deltaTime;
		float num = ((LerpConfig.LerpTime > 0f) ? MathUtils.Instance.Clamp(LerpTime / LerpConfig.LerpTime, 0f, 1f) : 1f);
		float alpha = ((LerpConfig.LerpTimeCurve != null) ? LerpConfig.LerpTimeCurve.GetFloatValue(num) : num);
		bool flag = SqLerpGravityVector(Owner.GetGravityStartLerpVector(), Owner.GetGravityEndLerpVector(), alpha, TempVector);
		InternalSetCameraGravityDirect(TempVector, FlatAngleGravityQuatAxis, FlatAngleGravityQuatSign);
		if (BaseCameraGravityLerpExecutor.Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("alpha", num.ToString("F2"));
			buffer[1] = ("ratio", alpha.ToString("F2"));
			buffer[2] = ("flatAngle", flag);
			buffer[3] = ("GravityDirect", ((object)Owner.GetCurrentCameraGravityDirect()).ToString());
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraGravity]插值设置重力方向[更新][Time]", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num;
	}
}
