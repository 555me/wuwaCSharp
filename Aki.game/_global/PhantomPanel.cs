using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomPanel : UiPanelBase
{
	private enum EComponent
	{
		VisionPanel = 19,
		VisionButton,
		RedDotItem,
		AddSprite,
		WaitingSprite,
		IconTexture
	}

	public int PlayerId;

	public int RoleCfgId;

	private readonly UUIItem? AttachedUiItem;

	private LevelSequencePlayer? LoopSeqPlayer;

	private LevelSequencePlayer? IconSeqPlayer;

	private string? LastIconPath;

	private bool IsLoopPlaying;

	public PhantomPanel(UUIItem attachedItem)
	{
		AttachedUiItem = attachedItem;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUISprite));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (20, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		PlayerId = 0;
		RoleCfgId = 0;
		LoopSeqPlayer?.StopCurrentSequence();
		LoopSeqPlayer = null;
		IsLoopPlaying = false;
		IconSeqPlayer?.StopCurrentSequence();
		IconSeqPlayer = null;
		LastIconPath = null;
	}

	protected override void OnStart()
	{
		LoopSeqPlayer = new LevelSequencePlayer(GetItem(19));
		IconSeqPlayer = new LevelSequencePlayer(AttachedUiItem);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIButtonComponent? button = GetButton(20);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void OnClick()
	{
		TowerDefenseController.Instance.TryOpenPhantomViewByPlayerIdAndRoleId(PlayerId, RoleCfgId);
	}

	public void SetRedDotActive(bool value)
	{
		GetItem(21).SetUIActive(value);
	}

	public void SetIcon(string? path = null, bool isSelf = true)
	{
		UUISprite sprite = GetSprite(22);
		UUISprite sprite2 = GetSprite(23);
		UUITexture texture = GetTexture(24);
		((UUISelectableComponent)GetButton(20)).IsSelfInteractive = isSelf;
		bool flag = path != LastIconPath;
		LastIconPath = path;
		if (!string.IsNullOrEmpty(path))
		{
			((UUIItem)sprite).SetUIActive(false);
			((UUIItem)sprite2).SetUIActive(false);
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(path, GetTexture(24));
			if (flag)
			{
				if (!isSelf)
				{
					LoopSeqPlayer.StopCurrentSequence();
					IsLoopPlaying = false;
				}
				IconSeqPlayer.PlayLevelSequenceByName("VisionIn");
			}
			return;
		}
		((UUIItem)sprite).SetUIActive(isSelf);
		((UUIItem)sprite2).SetUIActive(!isSelf);
		((UUIItem)texture).SetUIActive(false);
		if (isSelf)
		{
			if (flag)
			{
				IconSeqPlayer.PlayLevelSequenceByName("VisionOut");
			}
		}
		else if (!IsLoopPlaying)
		{
			IsLoopPlaying = true;
			LoopSeqPlayer.PlayLevelSequenceByName("Loop");
		}
	}

	public void SetRelativeUiActive(bool active)
	{
		GetItem(19).SetUIActive(active);
	}
}
