public class CameraBlendOutData
{
	public bool IsInitializedArmRotationPitch;

	public float ArmRotationPitch;

	public bool IsInitializedArmRotationYaw;

	public float ArmRotationYaw;

	public bool IsInitializedArmRotationRoll;

	public float ArmRotationRoll;

	public bool IsInitializedCameraOffset;

	public Vector CameraOffset = Vector.Create();

	public void Reset()
	{
		IsInitializedArmRotationPitch = false;
		IsInitializedArmRotationYaw = false;
		IsInitializedArmRotationRoll = false;
		IsInitializedCameraOffset = false;
	}

	public void SetBlendOutArmRotationPitch(float pitch)
	{
		if (!IsInitializedArmRotationPitch)
		{
			ArmRotationPitch = pitch;
			IsInitializedArmRotationPitch = true;
		}
	}

	public void SetBlendOutArmRotationYaw(float yaw)
	{
		if (!IsInitializedArmRotationYaw)
		{
			ArmRotationYaw = yaw;
			IsInitializedArmRotationYaw = true;
		}
	}

	public void SetBlendOutArmRotationRoll(float roll)
	{
		if (!IsInitializedArmRotationRoll)
		{
			ArmRotationRoll = roll;
			IsInitializedArmRotationRoll = true;
		}
	}

	public void SetBlendOutCameraOffset(Vector offset)
	{
		if (!IsInitializedCameraOffset)
		{
			CameraOffset.DeepCopy(offset);
			IsInitializedCameraOffset = true;
		}
	}
}
