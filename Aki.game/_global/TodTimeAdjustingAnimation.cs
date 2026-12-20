using System;

public class TodTimeAdjustingAnimation
{
	private readonly double MaxV;

	private readonly double A;

	private readonly Action<double> OnPlaying;

	private readonly Action OnFinished;

	private double CurrentSpeed;

	private double CurrentRunTime;

	private double CurrentAddDistance;

	private double StartSecond = -1.0;

	private double ToSecond = -1.0;

	private double DeAccelerateDistance;

	private double DeAccelerateTime;

	private double CurrentMoveSpeedMax;

	public bool IsPlaying => StartSecond >= 0.0;

	public bool IsFinished
	{
		get
		{
			if (!IsPlaying)
			{
				return false;
			}
			return StartSecond >= ToSecond;
		}
	}

	public TodTimeAdjustingAnimation(double maxV, double a, Action<double> onPlaying, Action onFinished)
	{
		MaxV = maxV;
		A = a;
		OnPlaying = onPlaying;
		OnFinished = onFinished;
	}

	private void Finish()
	{
		Stop();
		OnFinished();
	}

	public void Play(double fromSecond, double toSecond)
	{
		Stop();
		StartSecond = fromSecond;
		ToSecond = toSecond;
		double num = MaxV / A;
		DeAccelerateDistance = Math.Abs(GetTimeDistance() - 0.5 * A * num * num);
	}

	private double GetTimeDistance()
	{
		return ToSecond - StartSecond;
	}

	public void Tick(double deltaMillionSecond)
	{
		if (!IsPlaying)
		{
			return;
		}
		if (IsFinished)
		{
			Finish();
			return;
		}
		double num = deltaMillionSecond / 1000.0;
		CurrentRunTime += num;
		if (CurrentAddDistance >= DeAccelerateDistance)
		{
			DeAccelerateTime += num;
			CurrentSpeed = CurrentMoveSpeedMax - DeAccelerateTime * A;
			if (CurrentSpeed <= 10000.0)
			{
				CurrentSpeed = 10000.0;
			}
		}
		else
		{
			CurrentSpeed = CurrentRunTime * A;
			if (CurrentSpeed >= MaxV)
			{
				CurrentSpeed = MaxV;
				CurrentMoveSpeedMax = MaxV;
			}
			CurrentMoveSpeedMax = CurrentSpeed;
		}
		double num2 = num * CurrentSpeed;
		CurrentAddDistance += num2;
		StartSecond += num2;
		if (IsFinished)
		{
			StartSecond = ToSecond;
		}
		OnPlaying(StartSecond);
	}

	public void Stop()
	{
		CurrentSpeed = 0.0;
		CurrentRunTime = 0.0;
		StartSecond = -1.0;
		ToSecond = -1.0;
		DeAccelerateTime = 0.0;
		CurrentAddDistance = 0.0;
		DeAccelerateDistance = 0.0;
		CurrentMoveSpeedMax = 0.0;
	}

	public void DebugPrint()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("this.MaxV", MaxV);
		buffer[1] = ("this.A", A);
		buffer[2] = ("this.StartSecond", StartSecond);
		buffer[3] = ("this.ToSecond", ToSecond);
		instance.Warn((ELogModule)94, (ELogAuthor)16, "TodTimeAdjustingAnimation", (ReadOnlySpan<(string, object)>)buffer);
	}
}
