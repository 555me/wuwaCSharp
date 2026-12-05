using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MemoryDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int DraggableScrollView = 1;

		public const int DraggableItem = 2;

		public const int ConfirmBtn = 3;

		public const int ActiveItem = 4;

		public const int ActiveText = 5;

		public const int ContentItem = 6;

		public const int PanelRight = 7;

		public const int PanelNone = 8;

		public const int MiddleTexture = 9;
	}

	private const string FRAGMENTMEMORYMASK = "FragmentMemoryMask";

	private const int HIDEVIEWDELAY = 600;

	private PopupCaptionItem? CaptionItem;

	private NoCircleAttachView<int?, MemoryDetailAttachItem>? NoCircleAttachView;

	private Nullable CurrentSelectTopic;

	private IReadOnlyList<PhotoMemoryTopic> AllTopicData = new List<PhotoMemoryTopic>();

	private List<int?> CurrentDataList = new List<int?>();

	private ButtonItem? ConfirmButtonItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	private void OnBtnConfirmClick()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		if (!CurrentSelectTopic.HasValue)
		{
			return;
		}
		FragmentMemoryModel instance = FragmentMemoryModel.Instance;
		PhotoMemoryTopic value = CurrentSelectTopic.Value;
		FragmentMemoryTopicData topicData = instance.GetTopicDataById(value.Id);
		value = CurrentSelectTopic.Value;
		if (value.Id != -1 && topicData != null)
		{
			LevelSequencePlayer?.PlaySequencePurely("HideView");
			UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: true);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				FragmentMemoryModel.Instance.MemoryFragmentMainViewTryPlayAnimation = "Start02";
				FragmentMemoryMainViewOpenData param = new FragmentMemoryMainViewOpenData
				{
					FragmentMemoryTopicData = topicData
				};
				UiManager.Instance.OpenView(EUiViewName.MemoryFragmentMainView, param);
				UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: false);
			}), 600f, (Stat)null, (string)null, true, 1f);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFragmentTopicSelect, (Delegate)new Action<int>(OnFragmentTopicSelect));
		EventSystem.Instance.Add(EEventName.OnFragmentTopicClick, (Delegate)new Action<int>(OnFragmentTopicClick));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFragmentTopicSelect, (Delegate)new Action<int>(OnFragmentTopicSelect));
		EventSystem.Instance.Remove(EEventName.OnFragmentTopicClick, (Delegate)new Action<int>(OnFragmentTopicClick));
	}

	private void OnFragmentTopicSelect(int data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		UnBindRedDot();
		foreach (PhotoMemoryTopic allTopicDatum in AllTopicData)
		{
			PhotoMemoryTopic current = allTopicDatum;
			if (current.Id == data)
			{
				CurrentSelectTopic = current;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CurrentSelectTopic = null;
		}
		FragmentMemoryModel.Instance.SaveTopicOpened(data);
		LevelSequencePlayer?.PlayLevelSequenceByName("SwitchOut");
	}

	private void OnFragmentTopicClick(int data)
	{
		int showItemIndex = 0;
		for (int i = 0; i < CurrentDataList.Count; i++)
		{
			if (CurrentDataList[i] == data)
			{
				showItemIndex = i;
				break;
			}
		}
		NoCircleAttachView?.AttachToIndex(showItemIndex);
	}

	private void StrengthFunction(int value)
	{
		OnBtnConfirmClick();
	}

	protected override void OnStart()
	{
		ConfirmButtonItem = new ButtonItem(GetItem(3));
		ConfirmButtonItem.SetFunction(StrengthFunction);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnBtnCloseClick);
		CaptionItem.SetHelpBtnActive(state: true);
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(6);
		NoCircleAttachView = new NoCircleAttachView<int?, MemoryDetailAttachItem>(((UActorComponent)item).GetOwner());
		NoCircleAttachView?.SetControllerItem(item2);
		NoCircleAttachView.CreateItems(((UActorComponent)GetItem(2)).GetOwner(), 0f, CreateNoCircleAttachItem, EAttachDirection.Vertical);
		GetItem(2).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClosePrivate);
	}

	private void OnSequenceClosePrivate(string sequenceName)
	{
		if (sequenceName == "SwitchOut")
		{
			RefreshView();
			LevelSequencePlayer?.PlayLevelSequenceByName("SwitchIn");
		}
	}

	private MemoryDetailAttachItem CreateNoCircleAttachItem(AActor actor, int index, int showNum)
	{
		return new MemoryDetailAttachItem(actor);
	}

	private void OnBtnCloseClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoMemoryTopic> allFragmentTopic = FragmentMemoryModel.Instance.GetAllFragmentTopic();
		if (allFragmentTopic != null)
		{
			AllTopicData = allFragmentTopic;
		}
		if (OpenParam != null && !CurrentSelectTopic.HasValue)
		{
			int num = (int)OpenParam;
			foreach (PhotoMemoryTopic allTopicDatum in AllTopicData)
			{
				PhotoMemoryTopic current = allTopicDatum;
				if (current.Id == num)
				{
					CurrentSelectTopic = current;
					break;
				}
			}
		}
		else if (!CurrentSelectTopic.HasValue && AllTopicData.Count > 0)
		{
			CurrentSelectTopic = AllTopicData[0];
		}
		RefreshView();
		RefreshAttachScrollView();
		UiBlurBehaviour?.ChangeNeedBlurState(state: false);
	}

	private void RefreshAttachScrollView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CurrentDataList = new List<int?>();
		foreach (PhotoMemoryTopic allTopicDatum in AllTopicData)
		{
			PhotoMemoryTopic current = allTopicDatum;
			CurrentDataList.Add(current.Id);
		}
		CurrentDataList.Add(null);
		if (CurrentSelectTopic.HasValue)
		{
			List<int?> currentDataList = CurrentDataList;
			PhotoMemoryTopic value = CurrentSelectTopic.Value;
			int showItemIndex = currentDataList.IndexOf(value.Id);
			NoCircleAttachView?.ReloadView(CurrentDataList.Count, CurrentDataList.ToArray());
			NoCircleAttachView?.AttachToIndex(showItemIndex, force: true);
		}
	}

	private void RefreshView()
	{
		RefreshButton();
		RefreshActiveItem();
		RefreshActiveText();
		RefreshRedDot();
		RefreshPanel();
		RefreshMiddleTexture();
	}

	private void UnBindRedDot()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectTopic.HasValue)
		{
			ButtonItem? confirmButtonItem = ConfirmButtonItem;
			if (confirmButtonItem != null)
			{
				PhotoMemoryTopic value = CurrentSelectTopic.Value;
				confirmButtonItem.UnBindGivenUid(value.Id);
			}
		}
	}

	private void RefreshRedDot()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectTopic.HasValue)
		{
			ButtonItem? confirmButtonItem = ConfirmButtonItem;
			if (confirmButtonItem != null)
			{
				PhotoMemoryTopic value = CurrentSelectTopic.Value;
				confirmButtonItem.BindGivenUid(ERedDotName.FragmentMemoryTopic, value.Id);
			}
		}
	}

	private bool GetUnlockState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentSelectTopic.HasValue)
		{
			return false;
		}
		FragmentMemoryModel instance = FragmentMemoryModel.Instance;
		PhotoMemoryTopic value = CurrentSelectTopic.Value;
		return instance.GetTopicUnlockState(value.Id);
	}

	private void RefreshButton()
	{
		if (CurrentSelectTopic.HasValue)
		{
			ConfirmButtonItem?.SetActive(GetUnlockState());
		}
	}

	private void RefreshActiveItem()
	{
		Nullable currentSelectTopic = CurrentSelectTopic;
		if (currentSelectTopic.HasValue)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(!GetUnlockState());
			}
		}
	}

	private void RefreshActiveText()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectTopic.HasValue && !GetUnlockState())
		{
			FragmentMemoryModel instance = FragmentMemoryModel.Instance;
			PhotoMemoryTopic value = CurrentSelectTopic.Value;
			string unlockConditionText = instance.GetUnlockConditionText(value.Id);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), unlockConditionText);
		}
	}

	private void RefreshPanel()
	{
		bool hasValue = CurrentSelectTopic.HasValue;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(hasValue);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(!hasValue);
		}
	}

	private void RefreshMiddleTexture()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectTopic.HasValue)
		{
			PhotoMemoryTopic value = CurrentSelectTopic.Value;
			string topicTexture = value.TopicTexture;
			SetTextureByPath(topicTexture, GetTexture(9));
		}
	}

	protected override void OnBeforeHide()
	{
		FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation = "ShowView02";
	}
}
