using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhonographMusicPlayItem : GridProxyAbstract<IPhonographMusicItemData>
{
	private static class EPhonographMusicPlayItemDefine
	{
		public const int ExtendToggle = 0;

		public const int TxtName = 1;

		public const int SpriteProgress = 2;

		public const int TxtTime = 3;

		public const int NewItem = 4;

		public const int LockItem = 5;

		public const int SelectItem = 6;

		public const int BgmTagItem = 7;
	}

	public Action<int, int>? OnClickMusicItem;

	protected int MusicId;

	protected int TotalTime;

	protected int CurrentTime;

	protected TimerHandle? UpdateTimeHandle;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnPhonographPlayStop, (Action)OnPlayStop);
		EventSystem.Instance.Add(EEventName.OnPhonographSelectDisable, (Delegate)new Action<int>(OnSelectDisable));
		((UUISelectableComponent)GetExtendToggle(0)).bCanClickWhenDisable = true;
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnClickUndetermined);
		EventSystem.Instance.Add(EEventName.OnPhonographSetBgm, (Delegate)new Action<int>(OnSetBgm));
	}

	public void OnTick()
	{
		if (MusicId == PhonographModel.Instance.CurrentPlayMusicId)
		{
			RefreshTime();
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnPhonographPlayStop, (Action)OnPlayStop);
		EventSystem.Instance.Remove(EEventName.OnPhonographSelectDisable, (Delegate)new Action<int>(OnSelectDisable));
		EventSystem.Instance.Remove(EEventName.OnPhonographSetBgm, (Delegate)new Action<int>(OnSetBgm));
	}

	private void OnSetBgm(int musicId)
	{
		GetItem(7).SetUIActive(musicId == MusicId);
	}

	private void OnSelectDisable(int musicId)
	{
		if (MusicId != musicId)
		{
			((UUIItem)GetSprite(6)).SetAlpha(0f);
		}
	}

	private void OnClickUndetermined()
	{
		OnClickMusicItem?.Invoke(MusicId, GridIndex);
		((UUIItem)GetSprite(6)).SetAlpha(1f);
		EventSystem.Instance.Emit(EEventName.OnPhonographSelectDisable, MusicId);
	}

	private void OnClick(EToggleState state)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (PhonographModel.Instance?.CurrentPlayMusicId == MusicId)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		OnClickMusicItem?.Invoke(MusicId, GridIndex);
		if (PhonographModel.Instance.IsUnlockMusic(MusicId))
		{
			RefreshTime();
			GetItem(4).SetUIActive(false);
			LevelSequencePlayer.PlaySequencePurely("Play");
		}
	}

	public void OnPlayStop()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (MusicId == PhonographModel.Instance.CurrentPlayMusicId)
		{
			GetText(3).SetText(TimeUtil.Instance.GetTimeString(TotalTime), true);
			GetSprite(2).SetFillAmount(0f);
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			LevelSequencePlayer?.PlaySequencePurely("Stop");
		}
	}

	public void RefreshTime()
	{
		int currentPlayTimeFromAudio = PhonographModel.Instance.GetCurrentPlayTimeFromAudio();
		GetText(3).SetText(TimeUtil.Instance.GetTimeString(currentPlayTimeFromAudio) + "/" + TimeUtil.Instance.GetTimeString(TotalTime), true);
		GetSprite(2).SetFillAmount((float)currentPlayTimeFromAudio / (float)TotalTime);
	}

	public override void Refresh(IPhonographMusicItemData data, bool isSelected, int gridIndex)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		MusicId = data.Id;
		Nullable val = PhonographConfig.Instance?.GetMusicById(data.Id);
		if (!val.HasValue)
		{
			return;
		}
		GetItem(7).SetUIActive(PhonographModel.Instance.RecordMusicId == data.Id);
		TotalTime = (int)Math.Floor(data.Duration);
		bool flag = PhonographModel.Instance.CurrentPlayMusicId == data.Id;
		if (flag)
		{
			RefreshTime();
		}
		else
		{
			GetSprite(2).SetFillAmount(0f);
			GetText(3).SetText(TimeUtil.Instance.GetTimeString(TotalTime), true);
		}
		if (PhonographModel.Instance.IsUnlockMusic(data.Id))
		{
			LevelSequencePlayer.PlaySequencePurely("Unlock");
		}
		else
		{
			LevelSequencePlayer.PlaySequencePurely("Lock");
		}
		if (flag)
		{
			LevelSequencePlayer.PlaySequencePurely("Play");
		}
		else
		{
			LevelSequencePlayer.PlaySequencePurely("Stop");
		}
		EToggleState val2 = (EToggleState)(flag ? 1 : 0);
		((UUIItem)GetSprite(6)).SetAlpha((float)(isSelected ? 1 : 0));
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		GetExtendToggle(0).SetToggleState(val2, false, false, false);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() =>
		{
			if (PhonographModel.Instance?.CurrentPlayMusicId == MusicId && PhonographModel.Instance?.CurrentSelectMusicId != MusicId)
			{
				return true;
			}
			if (PhonographModel.Instance?.CurrentPlayMusicId != MusicId && PhonographModel.Instance?.CurrentSelectMusicId == MusicId)
			{
				OnClick((EToggleState)0);
				return false;
			}
			return PhonographModel.Instance.CurrentSelectMusicId != MusicId;
		}));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		PhonographMusic value = val.Value;
		instance.SetLocalTextNew(text, value.Title);
		GetItem(4).SetUIActive(PhonographModel.Instance.IsNewMusic(data.Id));
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		if (UpdateTimeHandle != null)
		{
			TimerSystem.Instance.Remove(UpdateTimeHandle);
			UpdateTimeHandle = null;
		}
	}
}
