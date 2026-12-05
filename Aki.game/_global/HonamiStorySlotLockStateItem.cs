using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStorySlotLockStateItem : UiPanelBase
{
	private enum ESlotLock
	{
		Sprite,
		Niagara
	}

	private bool? IsLock;

	private bool? IsFirstLock;

	private bool? CanUpdate;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool NeedCanUpdateAnim;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUINiagara))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSeqEnd);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnLevelSeq));
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnLevelSeq));
	}

	public void RefreshState(bool isLock, bool isFirstLock, bool canUpdate)
	{
		if (isLock)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(isLock);
			}
			if ((canUpdate && canUpdate != CanUpdate) & isFirstLock)
			{
				if (IsFirstLock.HasValue && !IsFirstLock.Value)
				{
					NeedCanUpdateAnim = true;
				}
				else if (!LevelSequencePlayer.IsPlayingSequence("Tips_Square"))
				{
					LevelSequencePlayer?.PlayLevelSequenceByName("Tips_Square");
				}
			}
			else if (!canUpdate)
			{
				UUINiagara? uiNiagara = GetUiNiagara(1);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(false);
				}
			}
			CanUpdate = canUpdate & isFirstLock;
		}
		if (!isLock && IsLock == true)
		{
			UUINiagara? uiNiagara2 = GetUiNiagara(1);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(false);
			}
			if (!LevelSequencePlayer.IsPlayingSequence("Hide"))
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Hide");
			}
		}
		else
		{
			RefreshUnlockState(isFirstLock);
		}
		IsLock = isLock;
	}

	public void RefreshUnlockState(bool isFirstLock = false)
	{
		if ((IsFirstLock.HasValue && !IsFirstLock.Value) & isFirstLock)
		{
			if (!LevelSequencePlayer.IsPlayingSequence("Show"))
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Show");
			}
		}
		else
		{
			string resourceId = (isFirstLock ? "SP_GridIconAdd" : "SP_GridIconLock");
			string text = UiResourceConfig.Instance?.GetResourcePath(resourceId);
			SetSpriteByPath(text ?? string.Empty, GetSprite(0), setSize: false);
		}
		IsFirstLock = isFirstLock;
	}

	private void OnSeqEnd(string seqName)
	{
		if (seqName == "Hide")
		{
			SetUiActive(visibility: false);
		}
		else if (seqName == "Show" && NeedCanUpdateAnim)
		{
			NeedCanUpdateAnim = false;
			LevelSequencePlayer?.PlayLevelSequenceByName("Tips_Square");
		}
	}

	private void OnLevelSeq(string param)
	{
		if (!(param != "EmptyGridUnlock") && LevelSequencePlayer.IsPlayingSequence("Show"))
		{
			string text = UiResourceConfig.Instance?.GetResourcePath("SP_GridIconAdd");
			SetSpriteByPath(text ?? string.Empty, GetSprite(0), setSize: false);
		}
	}
}
