using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class MemoryDetailAttachItem : AutoAttachItem<int?>
{
	private class EComponents
	{
		public const int MemorySprite = 0;

		public const int MemorySpriteLight = 1;

		public const int NameText = 2;

		public const int DescText = 3;

		public const int FinishItem = 4;

		public const int Toggle = 5;

		public const int RedDot = 6;
	}

	private Nullable CurrentData;

	private int CurrentId;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool CurrentSelectState;

	private ERedDotName? RedDotName;

	public MemoryDetailAttachItem(AActor? actor)
		: base(actor)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(5);
	}

	protected override void OnSelectToggleClick()
	{
		EventSystem.Instance.Emit(EEventName.OnFragmentTopicClick, CurrentId);
	}

	private void TryInitLevelSequencePlayer()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	protected override void OnRefreshItem(int? id)
	{
		TryInitLevelSequencePlayer();
		UnBindRedDot();
		CurrentId = id ?? (-1);
		if (!id.HasValue)
		{
			CurrentData = null;
		}
		else
		{
			Nullable photoMemoryTopicById = FragmentMemoryConfig.Instance.GetPhotoMemoryTopicById(id.Value);
			CurrentData = photoMemoryTopicById;
		}
		RefreshFinishItem();
		RefreshDescText();
		RefreshNameText();
		RefreshSprite();
		BindRedDot(id);
	}

	private void BindRedDot(int? id)
	{
		if (!id.HasValue)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			RedDotName = ERedDotName.FragmentMemoryTopic;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(RedDotName.Value, GetItem(6), null, id.Value);
			}
		}
	}

	private void UnBindRedDot()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (RedDotName.HasValue)
		{
			RedDotController instance = RedDotController.Instance;
			ERedDotName value = RedDotName.Value;
			UUIItem? item = GetItem(6);
			ref Nullable currentData = ref CurrentData;
			int uId;
			if (!currentData.HasValue)
			{
				uId = -1;
			}
			else
			{
				PhotoMemoryTopic valueOrDefault = currentData.GetValueOrDefault();
				uId = valueOrDefault.Id;
			}
			instance.UnBindGivenUi(value, item, uId);
			RedDotName = null;
		}
	}

	private void RefreshSprite()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentId == -1)
		{
			SetSpriteByPath(FragmentMemoryConfig.Instance.GetTopicNotOpenTexturePath(), GetSprite(0), setSize: false);
			SetSpriteByPath(FragmentMemoryConfig.Instance.GetTopicNotOpenTextureLightPath(), GetSprite(1), setSize: false);
		}
		else if (CurrentData.HasValue)
		{
			PhotoMemoryTopic value = CurrentData.Value;
			SetSpriteByPath(value.BgResource, GetSprite(0), setSize: false);
			value = CurrentData.Value;
			SetSpriteByPath(value.BgResourceLight, GetSprite(1), setSize: false);
		}
	}

	private void RefreshNameText()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentId == -1 || !CurrentData.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "FragmentMemoryNotOpen");
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			PhotoMemoryTopic value = CurrentData.Value;
			text.ShowTextNew(value.Title);
		}
	}

	private void RefreshDescText()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentId == -1 || !CurrentData.HasValue)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText("", true);
			}
			return;
		}
		FragmentMemoryConfig instance = FragmentMemoryConfig.Instance;
		PhotoMemoryTopic value = CurrentData.Value;
		IReadOnlyList<PhotoMemoryCollect> photoMemoryCollectConfigListByTopicId = instance.GetPhotoMemoryCollectConfigListByTopicId(value.Id);
		if (photoMemoryCollectConfigListByTopicId == null)
		{
			return;
		}
		int num = 0;
		foreach (PhotoMemoryCollect item in photoMemoryCollectConfigListByTopicId)
		{
			PhotoMemoryCollect current = item;
			FragmentMemoryCollectData collectDataById = FragmentMemoryModel.Instance.GetCollectDataById(current.Id);
			if (collectDataById != null && collectDataById.GetIfUnlock())
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "FragmentMemoryCollectProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			photoMemoryCollectConfigListByTopicId.Count.ToString()
		}));
	}

	private void RefreshFinishItem()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentData.HasValue)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		FragmentMemoryModel instance = FragmentMemoryModel.Instance;
		PhotoMemoryTopic value = CurrentData.Value;
		FragmentMemoryTopicData topicDataById = instance.GetTopicDataById(value.Id);
		bool uIActive = false;
		if (topicDataById != null && topicDataById.GetAllCollectState())
		{
			uIActive = true;
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
	}

	public override void OnSelect()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Select");
		EventSystem.Instance.Emit(EEventName.OnFragmentTopicSelect, CurrentId);
		CurrentSelectState = true;
	}

	protected override void OnUnSelect()
	{
		if (CurrentSelectState)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlaySequencePurely("Unselect");
		}
		CurrentSelectState = false;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	protected override void OnMoveItem()
	{
	}
}
