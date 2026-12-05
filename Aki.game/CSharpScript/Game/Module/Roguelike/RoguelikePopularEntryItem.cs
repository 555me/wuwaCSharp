using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePopularEntryItem : GridProxyAbstract<RoguelikeEntryData>
{
	private class EComponent
	{
		public const int ToggleSelf = 0;

		public const int TexArrow = 1;

		public const int TexIcon = 2;

		public const int SpriteIcon = 3;

		public const int ItemActive = 4;

		public const int ItemLock = 5;
	}

	private RoguelikeEntranceViewModel? Vm;

	private RoguelikeEntryData? Data;

	private LevelSequencePlayer? LevelSequencePlayer;

	public bool IsValid = true;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (IsValid)
		{
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnClickSelf));
			BtnBindInfo = list2;
		}
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(4).SetUIActive(true);
		Vm = RoguelikeModel.Instance.GetEntranceViewModel();
	}

	public override void Refresh(RoguelikeEntryData data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		data.SetEntryToggleState = SetToggleState;
		RogueHotEntry config = data.GetConfig();
		string icon = config.Icon;
		bool flag = icon.Contains("Atlas");
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetUIActive(!flag);
		UUISprite sprite = GetSprite(3);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(icon, sprite, setSize: false);
		}
		else
		{
			SetTextureByPath(icon, texture);
		}
		bool entryDataActiveState = Vm.GetEntryDataActiveState(data);
		bool isUnlock = Vm.EntriesDataGroupMap[data.GroupId].IsUnlock;
		RogueHotEntryType value = RoguelikeConfig.Instance.GetRogueHotEntryTypeConfig((int)data.Type).Value;
		FColor color = FColor.FromHex(value.ArrowColor);
		((UUIItem)GetTexture(1)).SetColor(color);
		GetItem(5).SetUIActive(!isUnlock);
		SetActiveState(entryDataActiveState);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data.SetEntryToggleState = null;
		}
	}

	private void OnClickSelf(EToggleState state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		Vm?.OnClickEntry?.Invoke((int)state == 1, Data);
	}

	public void SetEmpty()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
		SetUiActive(visibility: true);
	}

	public void SetActiveState(bool isActive)
	{
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayOrReplaySequenceByName(isActive ? "True" : "False");
	}

	public void SetFocusState(bool isFocus)
	{
	}

	private void SetToggleState(bool isSelected, bool bFireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), bFireEvent, false, false);
	}
}
