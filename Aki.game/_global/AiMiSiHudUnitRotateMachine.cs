public class AiMiSiHudUnitRotateMachine
{
	public double YawSpeedMin = 0.02;

	public double Speed = 0.002;

	public int Countdown = 500;

	private double LastYaw;

	private bool IsInit;

	private int TargetDir;

	private int CurDir;

	private float NextChangeDirCountdown;

	public double CurValue;

	public bool Update(float delta, double yaw)
	{
		if (!IsInit)
		{
			LastYaw = yaw;
			IsInit = true;
			return false;
		}
		double num = yaw - LastYaw;
		if (num < -180.0)
		{
			num += 360.0;
		}
		else if (num > 180.0)
		{
			num -= 360.0;
		}
		LastYaw = yaw;
		double num2 = num / (double)delta;
		if (num2 > YawSpeedMin)
		{
			SetTargetDir(1);
		}
		else if (num2 < 0.0 - YawSpeedMin)
		{
			SetTargetDir(-1);
		}
		else
		{
			SetTargetDir(0);
		}
		double curValue = CurValue;
		UpdateAnim(delta);
		return curValue != CurValue;
	}

	private void SetTargetDir(int dir)
	{
		TargetDir = dir;
	}

	private void UpdateAnim(float delta)
	{
		if (NextChangeDirCountdown > 0f)
		{
			NextChangeDirCountdown -= delta;
			if (NextChangeDirCountdown <= 0f)
			{
				NextChangeDirCountdown = 0f;
			}
		}
		else if (TargetDir != CurDir)
		{
			CurDir = TargetDir;
			NextChangeDirCountdown = Countdown;
		}
		if (CurValue == (double)CurDir)
		{
			return;
		}
		if (CurValue < (double)CurDir)
		{
			CurValue += Speed * (double)delta;
			if (CurValue > (double)CurDir)
			{
				CurValue = CurDir;
			}
		}
		else
		{
			CurValue -= Speed * (double)delta;
			if (CurValue < (double)CurDir)
			{
				CurValue = CurDir;
			}
		}
	}
}
