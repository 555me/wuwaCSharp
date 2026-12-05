using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SubPackageDownLoadSubPackageItem : UiPanelBase
{
	public Action? OnClickBtn;

	private int SubPackageId;

	private ESubPackageDownLoadState State = ESubPackageDownLoadState.None;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickStartBtn)),
			(3, new Action(OnClickDownLoadBtn)),
			(4, new Action(OnClickStopBtn)),
			(5, new Action(OnClickCancelBtn)),
			(6, new Action(OnClickPriorityBtn))
		};
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadState);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadState);
	}

	public void RefreshItem(int id, bool isDynamicRecall = false)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SubPackageId = id;
		if (isDynamicRecall)
		{
			Nullable config = ConfigRecallConfigByRecallId.GetConfig(SubPackageDefine.RecallIdFromDynamic(id), true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				RecallConfig valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.QuestName;
			}
			if (obj == null)
			{
				obj = "";
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "SubPackageDownLoad_RecallVideoTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			RefreshState();
			RefreshProgressText();
		}
		else
		{
			Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(SubPackageId);
			if (downLoadSubPackageById.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(0);
				DownLoadSubPackage value = downLoadSubPackageById.Value;
				instance.SetLocalTextNew(text, value.Title);
				RefreshState();
				RefreshProgressText();
			}
		}
	}

	public void RefreshState()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		State = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(SubPackageId);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.Pause);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.None);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.DownLoading);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.DownLoading || State == ESubPackageDownLoadState.Waiting || State == ESubPackageDownLoadState.Pause);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.Waiting && SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish());
		GetItem(7).SetUIActive(State == ESubPackageDownLoadState.Waiting && !SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish());
		bool flag = State == ESubPackageDownLoadState.Finish;
		GetItem(8).SetUIActive(flag);
		UUIItem item = GetItem(9);
		bool flag2 = flag;
		Nullable val = item.changeColor;
		item.SetChangeColor(flag2, ref val);
		UUIText text = GetText(0);
		bool flag3 = flag;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag3, ref val);
		UUIText text2 = GetText(1);
		bool flag4 = flag;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag4, ref val);
	}

	private void RefreshProgressText()
	{
		UUIText text = GetText(1);
		if (State == ESubPackageDownLoadState.Finish)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(SubPackageId);
		long subPackageSpace = SubPackageDownLoadModel.Instance.GetSubPackageSpace(SubPackageId);
		if (subPackageHaveDownLoadSpace <= 0)
		{
			text.SetText(SubPackageDownLoadModel.Instance.ByteConverter(subPackageSpace), true);
		}
		else
		{
			text.SetText(SubPackageDownLoadModel.Instance.ByteConverter(subPackageHaveDownLoadSpace) + "/" + SubPackageDownLoadModel.Instance.ByteConverter(subPackageSpace), true);
		}
	}

	public void RefreshDownLoadStateByTime()
	{
		if (State == ESubPackageDownLoadState.DownLoading)
		{
			RefreshProgressText();
		}
	}

	public UUIItem GetBtnItem()
	{
		return GetItem(10);
	}

	private void OnClickStartBtn()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		SubPackageController.Instance.RestartSubPackageDownLoading(SubPackageId, RefreshDownLoadState);
	}

	private void OnClickDownLoadBtn()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoading())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Des_WaitKeyItemDownLoad");
		}
		SubPackageController.Instance.PushSubPackageDownLoading(new List<int> { SubPackageId }, RefreshDownLoadState);
	}

	private void OnClickStopBtn()
	{
		OnClickBtn?.Invoke();
		SubPackageController.Instance.StopSubPackageDownLoading(SubPackageId, RefreshDownLoadState);
	}

	private void OnClickCancelBtn()
	{
		OnClickBtn?.Invoke();
		SubPackageController.Instance.CancelSubPackageDownLoading(SubPackageId);
		RefreshDownLoadState();
	}

	private void OnClickPriorityBtn()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		SubPackageController.Instance.PrioritySubPackageDownLoading(new List<int> { SubPackageId }, RefreshDownLoadState);
	}

	private void RefreshDownLoadState()
	{
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackDownLoadState);
	}

	private void OnRefreshSubPackDownLoadState()
	{
		if (SubPackageId != 0)
		{
			RefreshState();
			RefreshProgressText();
		}
	}
}
