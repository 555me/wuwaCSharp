using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainSelectCluePanel : UiTabViewBase
{
	private static class EDefine
	{
		public const int PanelClue = 0;

		public const int ToggleSkyEyeClue = 1;

		public const int PanelTabQuestion = 2;

		public const int ToggleClueTab = 3;

		public const int PanelInfo = 4;

		public const int TxtTitle = 5;

		public const int TxtInfo = 6;

		public const int PanelTips = 7;

		public const int SpriteLock = 8;

		public const int TexUnlock = 9;

		public const int TxtTipsTitle = 10;

		public const int PanelSelectClue = 11;

		public const int SelectClueLayout = 12;

		public const int SelectClueItem = 13;

		public const int TxtClueNum = 14;

		public const int PanelSelectedClue = 15;

		public const int SelectedClueLayout = 16;

		public const int SelectedClueItem = 17;

		public const int BtnSkyEyeConfirm = 18;

		public const int PanelNotEnoughTips = 19;

		public const int TxtTips = 20;

		public const int BtnPageArrow = 21;
	}

	protected int CurQuestionTabIndex;

	protected SheriffMainProxy? Proxy;

	private GenericLayout<SheriffQuestionTabItem, int>? QuestionTabLayout;

	private GenericLayout<SheriffSelectClueItem, int>? SelectLayout;

	private GenericLayout<SheriffSelectClueItem, int>? SelectedLayout;

	private GenericLayout<SheriffClueItem, int>? ClueLayout;

	private ButtonItem? ConfirmBtn;

	protected List<int> AllClueIds = new List<int>();

	private readonly HashSet<int> CacheClueSet = new HashSet<int>();

	protected bool IsClueEnough = true;

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (21, new Action(OnClickedReplayDialog));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Proxy = ExtraParams as SheriffMainProxy;
		ConfirmBtn = new ButtonItem(GetItem(18));
		ConfirmBtn.SetFunction(OnClickBtnSkyEyeConfirm);
		QuestionTabLayout = new GenericLayout<SheriffQuestionTabItem, int>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateQuestionTabItem);
		SelectLayout = new GenericLayout<SheriffSelectClueItem, int>((UUILayoutBase)(object)GetHorizontalLayout(12), CreateSelectClueItem);
		SelectedLayout = new GenericLayout<SheriffSelectClueItem, int>((UUILayoutBase)(object)GetHorizontalLayout(16), CreateSelectClueItem);
		ClueLayout = new GenericLayout<SheriffClueItem, int>((UUILayoutBase)(object)GetGridLayout(0), CreateClueItem);
		Proxy.OnClueHintStateChangeCallback = OnClueHintStateChangeCallback;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
		if (Proxy.BackFromDetailClue)
		{
			Proxy.BackFromDetailClue = false;
			return;
		}
		if (Proxy.NeedRemainHoverItem && Proxy.ConfirmClueIndex >= 0)
		{
			List<SheriffClueItem> layoutItemList = ClueLayout.GetLayoutItemList();
			if (layoutItemList.Count > Proxy.ConfirmClueIndex)
			{
				UUIItem rootItem = layoutItemList[Proxy.ConfirmClueIndex].GetRootItem();
				UiNavigationNewController.Instance.SetNavigationFocusForViewByRootItem(rootItem, "Group1", checkDirty: true);
			}
		}
		Proxy.NeedRemainHoverItem = false;
		Proxy.ConfirmClueIndex = -1;
		Proxy.GamepadHoverIndex = -1;
		CacheClueSet.Clear();
		CheckClueEnough();
		RefreshQuestionTab();
		RefreshQuestionPanel();
		RefreshCluePanel();
	}

	protected void CheckClueEnough()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomalyInfo anomalyInfo = Proxy.GetAnomalyInfo();
		int count = anomalyInfo.ClueIds.Count;
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(anomalyInfo.AnomalyId).Value;
		IsClueEnough = value.ClueLessCount <= count;
		GetItem(19).SetUIActive(!IsClueEnough);
	}

	protected void RefreshQuestionTab()
	{
		int questionDataLength = Proxy.GetQuestionDataLength();
		List<int> list = new List<int>();
		for (int i = 0; i < questionDataLength; i++)
		{
			list.Add(i);
		}
		CurQuestionTabIndex = Proxy.GetCurQuestionIndex();
		QuestionTabLayout.RefreshByData(list.ToArray(), null, playGridAnim: true);
	}

	protected void RefreshQuestionPanel()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		GetItem(4).SetUIActive(curQuestionIndex > CurQuestionTabIndex);
		GetItem(7).SetUIActive(curQuestionIndex <= CurQuestionTabIndex);
		GetItem(11).SetUIActive(curQuestionIndex == CurQuestionTabIndex);
		GetItem(15).SetUIActive(curQuestionIndex > CurQuestionTabIndex);
		ConfirmBtn?.SetUiActive(curQuestionIndex >= CurQuestionTabIndex);
		if (curQuestionIndex > CurQuestionTabIndex)
		{
			UUIButtonComponent? button = GetButton(21);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			Proxy?.RefreshHintButtonEnable(isCurIndex: false);
			int questionIdByIndex = Proxy.GetQuestionIdByIndex(CurQuestionTabIndex);
			string text = $"ReasoningQuestion_{questionIdByIndex}_QuestionDesc";
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
			string conclusionKey = Proxy.GetConclusionKey(questionIdByIndex);
			UUIText? text3 = GetText(6);
			if (text3 != null)
			{
				text3.ShowTextNew(conclusionKey);
			}
			List<int> clueRecords = Proxy.GetClueRecords(CurQuestionTabIndex);
			clueRecords.Sort((int a, int b) => a - b);
			SelectedLayout.RefreshByData(clueRecords, null, playGridAnim: true);
			ConfirmBtn?.SetEnableClick(state: true);
			ConfirmBtn?.SetLocalTextNew("Inference_Desc_11");
		}
		else if (curQuestionIndex < CurQuestionTabIndex)
		{
			UUIButtonComponent? button2 = GetButton(21);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
			Proxy?.RefreshHintButtonEnable(isCurIndex: false);
			((UUIItem)GetSprite(8)).SetUIActive(true);
			((UUIItem)GetTexture(9)).SetUIActive(false);
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey($"Inference_Desc_{2 + CurQuestionTabIndex - 1}");
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Inference_Desc_5", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		}
		else
		{
			UUIButtonComponent? button3 = GetButton(21);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
			Proxy?.RefreshHintButtonEnable(isCurIndex: true);
			int questionIdByIndex2 = Proxy.GetQuestionIdByIndex(CurQuestionTabIndex);
			((UUIItem)GetSprite(8)).SetUIActive(false);
			((UUIItem)GetTexture(9)).SetUIActive(true);
			int currentClueLength = Proxy.GetCurrentClueLength();
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "Inference_Desc_19", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { CacheClueSet.Count, currentClueLength }));
			string text4 = $"ReasoningQuestion_{questionIdByIndex2}_QuestionDesc";
			UUIText? text5 = GetText(10);
			if (text5 != null)
			{
				text5.ShowTextNew(text4);
			}
			RefreshSelectClueLayout();
			ConfirmBtn?.SetLocalTextNew("Inference_Desc_20");
		}
	}

	protected void RefreshSelectClueLayout()
	{
		List<int> list = new List<int>(CacheClueSet);
		int realClueLength = list.Count;
		int clueLength = Proxy.GetCurrentClueLength();
		for (int i = list.Count; i < clueLength; i++)
		{
			list.Add(0);
		}
		SelectLayout.RefreshByData(list, () =>
		{
			ConfirmBtn?.SetEnableClick(IsClueEnough && realClueLength >= clueLength);
		}, playGridAnim: true);
	}

	protected void RefreshCluePanel(bool needAnim = true)
	{
		SheriffAnomalyInfo anomalyInfo = Proxy.GetAnomalyInfo();
		if (AllClueIds.Count == 0)
		{
			List<int> clueListByAnomalyId = SheriffModel.Instance.GetClueListByAnomalyId(anomalyInfo.AnomalyId);
			AllClueIds = new List<int>(clueListByAnomalyId);
		}
		List<int> list = new List<int>();
		foreach (int allClueId in AllClueIds)
		{
			if (anomalyInfo.ClueIds.Contains(allClueId))
			{
				list.Add(allClueId);
			}
			else
			{
				list.Add(0);
			}
		}
		ClueLayout.RefreshByData(list, null, needAnim);
	}

	private void OnClickBtnSkyEyeConfirm(int data)
	{
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		if (curQuestionIndex > CurQuestionTabIndex)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SheriffRestartConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				Proxy.RestartGameplay();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (curQuestionIndex >= CurQuestionTabIndex)
		{
			int currentClueLength = Proxy.GetCurrentClueLength();
			if (CacheClueSet.Count >= currentClueLength)
			{
				Proxy.SetClueRecords(CurQuestionTabIndex, new List<int>(CacheClueSet));
			}
		}
	}

	private SheriffQuestionTabItem CreateQuestionTabItem()
	{
		return new SheriffQuestionTabItem(Proxy)
		{
			CheckSelectCallback = OnTabToggleCheck,
			OnToggleStateChangedCallback = OnTabStateChangedCallback
		};
	}

	private bool OnTabToggleCheck(int index)
	{
		return CurQuestionTabIndex == index;
	}

	private void OnTabStateChangedCallback(int index)
	{
		CurQuestionTabIndex = index;
		List<SheriffQuestionTabItem> layoutItemList = QuestionTabLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			layoutItemList[i].SetSelected(i == index);
		}
		RefreshQuestionPanel();
		RefreshCluePanel();
	}

	private SheriffSelectClueItem CreateSelectClueItem()
	{
		return new SheriffSelectClueItem();
	}

	private SheriffClueItem CreateClueItem()
	{
		return new SheriffClueItem(Proxy)
		{
			CheckSelectCallback = OnClueToggleCheck,
			OnToggleStateChangedCallback = OnClueStateChangedCallback,
			CheckCanChangeCallback = OnClueCheckCanChange,
			CheckToggleEnable = OnClueCheckToggleEnable
		};
	}

	private EToggleState OnClueToggleCheck(int id)
	{
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		if (CurQuestionTabIndex == curQuestionIndex)
		{
			int item = AllClueIds[id];
			if (CacheClueSet.Contains(item))
			{
				return (EToggleState)1;
			}
			return (EToggleState)0;
		}
		return (EToggleState)2;
	}

	private void OnClueStateChangedCallback(int id, bool isSelected)
	{
		int currentClueLength = Proxy.GetCurrentClueLength();
		if (currentClueLength == 1)
		{
			if (isSelected)
			{
				CacheClueSet.Clear();
				CacheClueSet.Add(id);
			}
			else
			{
				CacheClueSet.Remove(id);
			}
			foreach (SheriffClueItem item in ClueLayout?.GetLayoutItemList() ?? new List<SheriffClueItem>())
			{
				item.RefreshSelected();
			}
		}
		else if (isSelected)
		{
			if (CacheClueSet.Contains(id) || CacheClueSet.Count >= currentClueLength)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("id", id);
				buffer[1] = ("CacheClueSet", CacheClueSet);
				instance.Error((ELogModule)344, (ELogAuthor)78, "Sheriff Cache Clue Set Add Error", (ReadOnlySpan<(string, object)>)buffer);
			}
			CacheClueSet.Add(id);
		}
		else
		{
			if (!CacheClueSet.Contains(id))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("id", id);
				buffer2[1] = ("CacheClueSet", CacheClueSet);
				instance2.Error((ELogModule)344, (ELogAuthor)78, "Sheriff Cache Clue Set Delete Error", (ReadOnlySpan<(string, object)>)buffer2);
			}
			CacheClueSet.Remove(id);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "Inference_Desc_19", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { CacheClueSet.Count, currentClueLength }));
		RefreshSelectClueLayout();
	}

	private bool OnClueCheckCanChange(int id, EToggleState curState)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (!OnClueCheckToggleEnable())
		{
			return true;
		}
		if ((int)curState == 1)
		{
			return true;
		}
		if ((int)curState == 0 && id <= 0 && OnClueCheckToggleEnable())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Inference_Desc_30");
			return false;
		}
		if ((int)curState == 2 && !OnClueCheckToggleEnable())
		{
			return false;
		}
		bool flag = Proxy.GetCurrentClueLength() == 1;
		bool flag2 = CacheClueSet.Count < Proxy.GetCurrentClueLength() || CacheClueSet.Contains(id);
		if (!flag && !flag2)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Inference_Desc_31");
		}
		return flag | flag2;
	}

	private bool OnClueCheckToggleEnable()
	{
		return CurQuestionTabIndex == Proxy.GetCurQuestionIndex();
	}

	private void OnClueHintStateChangeCallback()
	{
		RefreshCluePanel(needAnim: false);
	}

	private void OnClickedReplayDialog()
	{
		Proxy?.ReplaySelectClueDialog();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SelectClue")
		{
			int index = int.Parse(configParams[1]) - 1;
			UUIItem val = ClueLayout?.GetLayoutItemByIndex(index)?.GetGuideMagnifierItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
