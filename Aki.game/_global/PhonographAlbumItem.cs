using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhonographAlbumItem : GridProxyAbstract<int>
{
	private static class EPhonographAlbumItemDefine
	{
		public const int ExtendToggle = 0;

		public const int SpriteIcon = 1;

		public const int NewItem = 2;

		public const int PnlTimeLimit = 3;

		public const int TxtTimeLimit = 4;
	}

	public Action<int, int>? OnClickAlbumItem;

	protected int AlbumId;

	protected bool IsPlayMusic;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private void OnClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickAlbumItem?.Invoke(AlbumId, GridIndex);
		}
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnPhonographRemoveNewTag, (Action)OnRemoveNewTag);
		EventSystem.Instance.Add(EEventName.OnPhonographSwitchMusic, (Action)OnSwitchMusic);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnPhonographRemoveNewTag, (Action)OnRemoveNewTag);
		EventSystem.Instance.Remove(EEventName.OnPhonographSwitchMusic, (Action)OnSwitchMusic);
	}

	private void OnSwitchMusic()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		PhonographModel instance = PhonographModel.Instance;
		if (instance != null && instance.CurrentPlayMusicId == 0 && IsPlayMusic)
		{
			IsPlayMusic = false;
			LevelSequencePlayer?.PlaySequencePurely("Stop");
			return;
		}
		int? num = PhonographModel.Instance?.CurrentPlayMusicId;
		if (num == 0)
		{
			return;
		}
		Nullable val = PhonographConfig.Instance?.GetMusicById(num.Value);
		if (!val.HasValue)
		{
			return;
		}
		bool flag = false;
		PhonographMusic value = val.Value;
		for (int i = 0; i < value.AlbumLength; i++)
		{
			if (value.Album(i) == AlbumId)
			{
				flag = true;
				break;
			}
		}
		if (flag && !IsPlayMusic)
		{
			IsPlayMusic = true;
			LevelSequencePlayer?.PlaySequencePurely("Play");
		}
		else if (!flag && IsPlayMusic)
		{
			IsPlayMusic = false;
			LevelSequencePlayer?.PlaySequencePurely("Stop");
		}
	}

	private void OnRemoveNewTag()
	{
		bool uIActive = PhonographModel.Instance.CheckAlbumHasNewMusic(AlbumId);
		GetItem(2).SetUIActive(uIActive);
	}

	public override void Refresh(int albumId, bool isSelected, int gridIndex)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		AlbumId = albumId;
		Nullable val = PhonographConfig.Instance?.GetMusicAlbumById(albumId);
		if (val.HasValue)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
			bool uIActive = PhonographModel.Instance.CheckAlbumHasNewMusic(albumId);
			GetItem(2).SetUIActive(uIActive);
			PhonographAlbum value = val.Value;
			SetSpriteByPath(value.Icon, GetSprite(1), setSize: false);
			bool flag = MotorcycleMusicPlayerModel.Instance?.IsTimeLimitAlbum(albumId) ?? false;
			GetItem(3).SetUIActive(flag);
			if (flag)
			{
				string text = MotorcycleMusicPlayerModel.Instance?.GetAlbumTimeLimitRemainText(albumId) ?? "";
				GetText(4).SetText(text, true);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		if (fireEvent)
		{
			OnClickAlbumItem?.Invoke(AlbumId, GridIndex);
		}
		if (IsPlayMusic)
		{
			LevelSequencePlayer?.PlaySequencePurely("Play");
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}
}
