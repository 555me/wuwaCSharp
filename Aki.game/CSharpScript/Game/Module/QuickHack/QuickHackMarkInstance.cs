using System;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMarkInstance
{
	private const int DEFAULT_UPLOAD_TIME = 300;

	private int Id;

	private EntityHandle? Owner;

	private string? IconPath;

	private double UploadTime;

	private bool UploadEnableTimeScale;

	private double Duration;

	private EQuickHackMarkState CurrentState;

	private double ProgressStartTime;

	private double ProgressEndTime;

	private double ProgressFrom;

	private double ProgressTo;

	private double CurrentProgress;

	private Action<double>? OnProgressChange;

	private Action<EQuickHackMarkState, EQuickHackMarkState>? OnStateChange;

	public void StartMark(int id, EntityHandle entityHandle, double uploadTime, double duration, string iconPath)
	{
		if (uploadTime > 0.0)
		{
			UploadTime = uploadTime;
			UploadEnableTimeScale = true;
		}
		else
		{
			UploadTime = 300.0;
			UploadEnableTimeScale = false;
		}
		Id = id;
		Owner = entityHandle;
		Duration = duration;
		IconPath = iconPath;
		CurrentProgress = 0.0;
		StartUpload();
	}

	public void ClearMark()
	{
		FinishPerform();
	}

	public void UpdateMark()
	{
		if (CurrentState != EQuickHackMarkState.Finish)
		{
			double num = (CurrentProgress = MathUtils.Instance.RangeClamp(GetTimeStamp(), ProgressStartTime, ProgressEndTime, ProgressFrom, ProgressTo));
			if (num != ProgressTo)
			{
				OnProgressChange?.Invoke(num);
			}
			else if (CurrentState == EQuickHackMarkState.Upload && Duration > 0.0)
			{
				StartDuration();
				OnProgressChange?.Invoke(num);
			}
			else
			{
				FinishPerform();
			}
		}
	}

	public int GetId()
	{
		return Id;
	}

	public EntityHandle? GetOwner()
	{
		return Owner;
	}

	public double GetCurrentProgress()
	{
		return CurrentProgress;
	}

	public EQuickHackMarkState GetCurrentState()
	{
		return CurrentState;
	}

	public bool IsFinish()
	{
		return CurrentState == EQuickHackMarkState.Finish;
	}

	public string? GetIconPath()
	{
		return IconPath;
	}

	public void RegisterOnProgressChange(Action<double> onProgressChange)
	{
		OnProgressChange = onProgressChange;
	}

	public void UnRegisterOnProgressChange()
	{
		OnProgressChange = null;
	}

	public void RegisterOnStateChange(Action<EQuickHackMarkState, EQuickHackMarkState> onStateChange)
	{
		OnStateChange = onStateChange;
	}

	public void UnRegisterOnStateChange()
	{
		OnStateChange = null;
	}

	private void StartUpload()
	{
		EQuickHackMarkState currentState = CurrentState;
		CurrentState = EQuickHackMarkState.Upload;
		OnStateChange?.Invoke(currentState, CurrentState);
		ProgressStartTime = GetTimeStamp();
		ProgressEndTime = ProgressStartTime + UploadTime;
		ProgressFrom = 0.0;
		ProgressTo = 1.0;
	}

	private void StartDuration()
	{
		EQuickHackMarkState currentState = CurrentState;
		CurrentState = EQuickHackMarkState.Duration;
		OnStateChange?.Invoke(currentState, CurrentState);
		ProgressStartTime = GetTimeStamp();
		ProgressEndTime = ProgressStartTime + Duration;
		ProgressFrom = 1.0;
		ProgressTo = 0.0;
	}

	private void FinishPerform()
	{
		EQuickHackMarkState currentState = CurrentState;
		CurrentState = EQuickHackMarkState.Finish;
		Owner = null;
		OnProgressChange?.Invoke(ProgressTo);
		OnProgressChange = null;
		OnStateChange?.Invoke(currentState, CurrentState);
		OnStateChange = null;
	}

	private double GetTimeStamp()
	{
		if (CurrentState != EQuickHackMarkState.Upload || UploadEnableTimeScale)
		{
			return Time.Instance.FlowTime;
		}
		return Time.Instance.PlayerTime;
	}
}
