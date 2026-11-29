using System;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoQteLogic
{
	private PianoGameplayModel? Model;

	private int CurShowKey;

	private TimerHandle? ShowKeyTimer;

	private TimerHandle? JudgeTimer;

	private EPianoGameplayQteFailReason JudgeFailReason;

	private EPianoGameplayQteState State;

	private float BaseMusicFadeOutTime;

	private float TargetMusicFadeOutTime;

	private float CurrentMusicFadeOutTime;

	private float MusicStartRecoverTime;

	private float TargetMusicRecoverTime;

	private float CurrentMusicRecoverTime;

	private TimerHandle? MusicRecoverTimer;

	private bool AutoPlayEnabled;

	private TimerHandle? AutoPlayTimer;

	public bool IsAutoPlayEnabled => AutoPlayEnabled;

	public void EnterPianoQte()
	{
		if (Model == null)
		{
			Model = PianoGameplayModel.Instance;
			BaseMusicFadeOutTime = Model.PianoGameplaySetting.MusicFadeOutTime * 1000f;
			MusicStartRecoverTime = Model.PianoGameplaySetting.MusicStartRecoverTime * 1000f;
			TargetMusicRecoverTime = Model.PianoGameplaySetting.MusicRecoverTime * 1000f;
		}
	}

	public void ExitPianoQte()
	{
		if (ShowKeyTimer != null)
		{
			TimerSystem.Instance.Remove(ShowKeyTimer);
			ShowKeyTimer = null;
		}
		SetAllKeysVisible(visible: false);
		TargetMusicFadeOutTime = 0f;
		CurrentMusicFadeOutTime = 0f;
		TargetMusicRecoverTime = 0f;
		CurrentMusicRecoverTime = 0f;
		AutoPlayEnabled = false;
		StopAllTimers();
		SwitchState(EPianoGameplayQteState.Idle);
	}

	public void ExecutePianoSequenceEvent(EPianoSequenceKeyType key)
	{
		switch (key)
		{
		case EPianoSequenceKeyType.ShowKey:
			SwitchState(EPianoGameplayQteState.ShowKey);
			ShowKeys();
			break;
		case EPianoSequenceKeyType.SeqEnd:
			if (PianoGameplayModel.Instance.GameplayStage == EPianoGameplayStage.Practice)
			{
				PianoGameplayModel.Instance.GameplayStage = EPianoGameplayStage.Normal;
			}
			break;
		}
	}

	private void SwitchState(EPianoGameplayQteState state)
	{
		if (State != state)
		{
			State = state;
			switch (State)
			{
			case EPianoGameplayQteState.ShowKey:
				ShowKeys();
				break;
			case EPianoGameplayQteState.Judge:
				StartJudgeTimer();
				break;
			case EPianoGameplayQteState.JudgeFail:
				JudgeFail();
				break;
			case EPianoGameplayQteState.JudgeSuccess:
				JudgeSuccess();
				break;
			case EPianoGameplayQteState.WaitRecover:
				WaitRecover();
				break;
			case EPianoGameplayQteState.Recover:
				RecoverMusic();
				break;
			}
		}
	}

	private void HandleStateTick(float deltaTime)
	{
		switch (State)
		{
		case EPianoGameplayQteState.JudgeFail:
			HandleJudgeFailTick(deltaTime);
			break;
		case EPianoGameplayQteState.Recover:
			HandleRecoverTick(deltaTime);
			break;
		}
	}

	private void ShowKeys()
	{
		if (Model != null && (ShowKeyTimer == null || !ShowKeyTimer.Valid()) && (JudgeTimer == null || !JudgeTimer.Valid()))
		{
			CurShowKey = 0;
			SetAllKeysVisible(visible: false);
			if (Model.PianoGameplaySetting.KeyDelay <= 0f)
			{
				SetAllKeysVisible(visible: true);
				SwitchState(EPianoGameplayQteState.Judge);
			}
			else
			{
				ShowSingleKey();
			}
		}
	}

	private void ShowSingleKey(float _)
	{
		ShowSingleKey();
	}

	private void ShowSingleKey()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		Model.BtnPianoItemList[CurShowKey].SetVisibility(visibility: true);
		CurShowKey++;
		if (CurShowKey >= Model.BtnPianoItemList.Count)
		{
			ShowKeyTimer = null;
			SwitchState(EPianoGameplayQteState.Judge);
		}
		else
		{
			float keyDelay = Model.PianoGameplaySetting.KeyDelay;
			ShowKeyTimer = TimerSystem.Instance.Delay((TTimerAction)ShowSingleKey, keyDelay * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetAllKeysVisible(bool visible, EPianoQteResult? qteResult = null)
	{
		if (Model == null)
		{
			return;
		}
		foreach (PianoQteBtnItem btnPianoItem in Model.BtnPianoItemList)
		{
			btnPianoItem.SetVisibility(visible, qteResult);
		}
	}

	private void JudgeFail()
	{
		SetAllKeysVisible(visible: false, EPianoQteResult.Fail);
		if (ShowKeyTimer != null && ShowKeyTimer.Valid())
		{
			TimerSystem.Instance.Remove(ShowKeyTimer);
			ShowKeyTimer = null;
		}
		switch (JudgeFailReason)
		{
		case EPianoGameplayQteFailReason.Timeout:
			TargetMusicFadeOutTime = BaseMusicFadeOutTime;
			break;
		case EPianoGameplayQteFailReason.WrongKey:
		{
			float num = 0f;
			if (JudgeTimer != null && JudgeTimer.Valid())
			{
				num = TimerSystem.Instance.GetNextRemainTime(JudgeTimer);
			}
			TargetMusicFadeOutTime = BaseMusicFadeOutTime + num;
			break;
		}
		}
		StopJudgeTimer();
		StopAutoPlayTimer();
		CurrentMusicFadeOutTime = TargetMusicFadeOutTime;
	}

	private void HandleJudgeFailTick(float deltaTime)
	{
		float num = 0f;
		if (CurrentMusicFadeOutTime <= 0f)
		{
			AudioSystem.Instance.SetRtpcValue("level_3_8_piano_volume", num, (Nullable)null);
			SwitchState(EPianoGameplayQteState.WaitRecover);
			return;
		}
		CurrentMusicFadeOutTime -= deltaTime;
		if (CurrentMusicFadeOutTime <= 0f)
		{
			CurrentMusicFadeOutTime = 0f;
		}
		num = CurrentMusicFadeOutTime / TargetMusicFadeOutTime;
		AudioSystem.Instance.SetRtpcValue("level_3_8_piano_volume", num, (Nullable)null);
	}

	private void JudgeSuccess()
	{
		StopJudgeTimer();
		StopAutoPlayTimer();
	}

	private void StartJudgeTimer()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (JudgeTimer == null || !JudgeTimer.Valid())
		{
			JudgeTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				JudgeTimer = null;
				JudgeFailReason = EPianoGameplayQteFailReason.Timeout;
				SwitchState(EPianoGameplayQteState.JudgeFail);
			}), Model.PianoGameplaySetting.JudgeTime * 1000f, (Stat)null, (string)null, true, 1f);
			StartAutoPlay();
		}
	}

	private void StopJudgeTimer()
	{
		if (JudgeTimer != null && JudgeTimer.Valid())
		{
			TimerSystem.Instance.Remove(JudgeTimer);
		}
		JudgeTimer = null;
	}

	private void HandleRecoverTick(float deltaTime)
	{
		float num = 0f;
		if (TargetMusicRecoverTime <= 0f)
		{
			AudioSystem.Instance.SetRtpcValue("level_3_8_piano_volume", num, (Nullable)null);
			SwitchState(EPianoGameplayQteState.Idle);
			return;
		}
		CurrentMusicRecoverTime += deltaTime;
		if (CurrentMusicRecoverTime >= TargetMusicRecoverTime)
		{
			CurrentMusicRecoverTime = TargetMusicRecoverTime;
		}
		num = CurrentMusicRecoverTime / TargetMusicRecoverTime;
		AudioSystem.Instance.SetRtpcValue("level_3_8_piano_volume", num, (Nullable)null);
		if (CurrentMusicRecoverTime >= TargetMusicRecoverTime)
		{
			SwitchState(EPianoGameplayQteState.Idle);
		}
	}

	private void WaitRecover()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		MusicRecoverTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SwitchState(EPianoGameplayQteState.Recover);
		}), MusicStartRecoverTime, (Stat)null, (string)null, true, 1f);
	}

	private void RecoverMusic()
	{
		CurrentMusicRecoverTime = 0f;
	}

	public void SetAutoPlay(bool enable)
	{
		if (AutoPlayEnabled != enable)
		{
			AutoPlayEnabled = enable;
			if (!enable)
			{
				StopAutoPlayTimer();
			}
			else if (JudgeTimer != null && JudgeTimer.Valid())
			{
				AutoPlayPressKey();
			}
		}
	}

	private void StartAutoPlay()
	{
		if (AutoPlayEnabled && (AutoPlayTimer == null || !AutoPlayTimer.Valid()))
		{
			AutoPlayPressKey();
		}
	}

	private void AutoPlayPressKey(float _)
	{
		AutoPlayPressKey();
	}

	private void AutoPlayPressKey()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		AutoPlayTimer = null;
		if (!AutoPlayEnabled || Model == null)
		{
			return;
		}
		PianoQteBtnItem pianoQteBtnItem = Model.BtnPianoItemList.Find((PianoQteBtnItem btnItem) => btnItem.Visibility);
		if (pianoQteBtnItem == null)
		{
			return;
		}
		OnKeyInput(pianoQteBtnItem.KeyName);
		if (JudgeTimer != null && JudgeTimer.Valid())
		{
			float autoPlayDelay = Model.PianoGameplaySetting.AutoPlayDelay;
			if (autoPlayDelay <= 0f)
			{
				AutoPlayPressKey();
			}
			else
			{
				AutoPlayTimer = TimerSystem.Instance.Delay((TTimerAction)AutoPlayPressKey, autoPlayDelay * 1000f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	private void StopAutoPlayTimer()
	{
		if (AutoPlayTimer != null && AutoPlayTimer.Valid())
		{
			TimerSystem.Instance.Remove(AutoPlayTimer);
		}
		AutoPlayTimer = null;
	}

	public void OnKeyInput(string keyName)
	{
		bool flag = true;
		int num = 0;
		foreach (PianoQteBtnItem btnPianoItem in Model.BtnPianoItemList)
		{
			if (keyName == btnPianoItem.KeyName)
			{
				if (!btnPianoItem.Visibility)
				{
					return;
				}
				if (flag)
				{
					btnPianoItem.SetVisibility(visibility: false, EPianoQteResult.Success);
					break;
				}
				JudgeFailReason = EPianoGameplayQteFailReason.WrongKey;
				SwitchState(EPianoGameplayQteState.JudgeFail);
				flag = false;
				break;
			}
			flag = !btnPianoItem.Visibility;
			num++;
		}
		if ((num == Model.BtnPianoItemList.Count - 1) & flag)
		{
			JudgeSuccess();
		}
	}

	public void OnPause()
	{
		if (ShowKeyTimer != null)
		{
			TimerSystem.Instance.Pause(ShowKeyTimer, (string)null);
		}
		if (JudgeTimer != null && JudgeTimer.Valid())
		{
			TimerSystem.Instance.Pause(JudgeTimer, (string)null);
		}
		if (MusicRecoverTimer != null && MusicRecoverTimer.Valid())
		{
			TimerSystem.Instance.Pause(MusicRecoverTimer, (string)null);
		}
		if (AutoPlayTimer != null && AutoPlayTimer.Valid())
		{
			TimerSystem.Instance.Pause(AutoPlayTimer, (string)null);
		}
	}

	public void OnResume()
	{
		if (ShowKeyTimer != null)
		{
			TimerSystem.Instance.Resume(ShowKeyTimer);
		}
		if (JudgeTimer != null && JudgeTimer.Valid())
		{
			TimerSystem.Instance.Resume(JudgeTimer);
		}
		if (MusicRecoverTimer != null && MusicRecoverTimer.Valid())
		{
			TimerSystem.Instance.Resume(MusicRecoverTimer);
		}
		if (AutoPlayTimer != null && AutoPlayTimer.Valid())
		{
			TimerSystem.Instance.Resume(AutoPlayTimer);
		}
	}

	public void Tick(float deltaTime)
	{
		HandleStateTick(deltaTime);
	}

	private void StopAllTimers()
	{
		if (ShowKeyTimer != null && ShowKeyTimer.Valid())
		{
			TimerSystem.Instance.Remove(ShowKeyTimer);
			ShowKeyTimer = null;
		}
		if (JudgeTimer != null && JudgeTimer.Valid())
		{
			TimerSystem.Instance.Remove(JudgeTimer);
			JudgeTimer = null;
		}
		if (MusicRecoverTimer != null && MusicRecoverTimer.Valid())
		{
			TimerSystem.Instance.Remove(MusicRecoverTimer);
			MusicRecoverTimer = null;
		}
		if (AutoPlayTimer != null && AutoPlayTimer.Valid())
		{
			TimerSystem.Instance.Remove(AutoPlayTimer);
			AutoPlayTimer = null;
		}
	}
}
