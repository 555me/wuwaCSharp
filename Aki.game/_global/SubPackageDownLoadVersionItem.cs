using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SubPackageDownLoadVersionItem : UiPanelBase
{
	public Action? OnClickBtn;

	public Action<int, bool>? OnClickCallBack;

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	public ESubPackageDownLoadVersionType Type = ESubPackageDownLoadVersionType.Key;

	private int VersionId;

	private bool IsSingleVersion;

	private List<int> SubPackageList = new List<int>();

	private ESubPackageDownLoadState State = ESubPackageDownLoadState.None;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIExtendToggle)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickHelpBtn)),
			(9, new Action(OnClickStartBtn)),
			(10, new Action(OnClickAllDownLoadBtn)),
			(11, new Action(OnClickStopBtn)),
			(17, new Action<EToggleState>(OnClickToggle)),
			(12, new Action(OnClickCancelBtn)),
			(13, new Action(OnClickPriorityBtn))
		};
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(4)).SetUIActive(false);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadVersionState);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadVersionState);
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	public void RefreshItem(int versionId, bool isShowSubItem)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		VersionId = versionId;
		SubPackageList.Clear();
		Nullable downLoadVersionByVersion = SubPackageConfig.Instance.GetDownLoadVersionByVersion(VersionId);
		if (!downLoadVersionByVersion.HasValue)
		{
			return;
		}
		foreach (DownLoadSubPackage item2 in SubPackageConfig.Instance.GetDownLoadSubPackageListByVersion(VersionId) ?? new List<DownLoadSubPackage>())
		{
			DownLoadSubPackage current = item2;
			SubPackageList.Add(current.Id);
		}
		SubPackageList.AddRange(SubPackageDownLoadModel.Instance.GetDynamicRecallItemsByVersion(VersionId));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		DownLoadVersion value = downLoadVersionByVersion.Value;
		instance.SetLocalTextNew(text, value.Title);
		value = downLoadVersionByVersion.Value;
		SetTextureByPath(value.Pic, GetTexture(0));
		UUIItem? item = GetItem(7);
		value = downLoadVersionByVersion.Value;
		item.SetUIActive(value.IsRecommend);
		value = downLoadVersionByVersion.Value;
		Type = (ESubPackageDownLoadVersionType)value.Type;
		SubPackageDownLoadModel instance2 = SubPackageDownLoadModel.Instance;
		value = downLoadVersionByVersion.Value;
		IsSingleVersion = !instance2.GetVersionShowArrowByType(value.Type);
		GetItem(6).SetUIActive(!IsSingleVersion);
		GetExtendToggle(17).SetToggleState((EToggleState)(isShowSubItem ? 1 : 0), false, false, false);
		RefreshState();
		RefreshTipsText();
	}

	public void RefreshState()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		State = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadVersionStateById(VersionId);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.Pause);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.None);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.DownLoading);
		GetItem(14).SetUIActive(State == ESubPackageDownLoadState.Waiting && !SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish());
		GetItem(15).SetUIActive(State == ESubPackageDownLoadState.Finish);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive((State == ESubPackageDownLoadState.DownLoading || State == ESubPackageDownLoadState.Waiting || State == ESubPackageDownLoadState.Pause) && Type != ESubPackageDownLoadVersionType.Key);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(State == ESubPackageDownLoadState.Waiting && SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish() && Type != ESubPackageDownLoadVersionType.Key);
	}

	public void RefreshTipsText()
	{
		UUIText text = GetText(8);
		if (State == ESubPackageDownLoadState.DownLoading)
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(SubPackageDownLoadModel.Instance.ByteConverter(SubPackageDownLoadModel.Instance.GetSubPackageDownLoadSpeed()) + "/s", true);
		}
		else if (State == ESubPackageDownLoadState.Pause)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "Text_Pausing_Text");
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		long num = 0L;
		long num2 = 0L;
		foreach (int subPackage in SubPackageList)
		{
			long subPackageSpace = SubPackageDownLoadModel.Instance.GetSubPackageSpace(subPackage);
			if (subPackageSpace > 0)
			{
				num = ((SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(subPackage) == ESubPackageDownLoadState.Finish) ? (num + subPackageSpace) : (num + SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(subPackage)));
				num2 += subPackageSpace;
			}
		}
		((UUIItem)GetText(3)).SetUIActive(num2 > 0);
		if (num <= 0)
		{
			GetText(3).SetText(SubPackageDownLoadModel.Instance.ByteConverter(num) + "/" + SubPackageDownLoadModel.Instance.ByteConverter(num2), true);
		}
		else if (State == ESubPackageDownLoadState.Finish || State == ESubPackageDownLoadState.None)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "ResDownLoadVersion_FinishTips", new _003C_003Ez__ReadOnlySingleElementList<object>(SubPackageDownLoadModel.Instance.ByteConverter(num) + "/" + SubPackageDownLoadModel.Instance.ByteConverter(num2)));
		}
		else
		{
			long num3 = 0L;
			long num4 = 0L;
			foreach (int subPackage2 in SubPackageList)
			{
				long subPackageSpace2 = SubPackageDownLoadModel.Instance.GetSubPackageSpace(subPackage2);
				if (subPackageSpace2 > 0)
				{
					ESubPackageDownLoadState subPackageDownLoadItemStateById = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(subPackage2);
					if (subPackageDownLoadItemStateById != ESubPackageDownLoadState.Finish && subPackageDownLoadItemStateById != ESubPackageDownLoadState.None)
					{
						num3 += SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(subPackage2);
						num4 += subPackageSpace2;
					}
				}
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "ResDownLoadVersion_DownLoadingTips", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				SubPackageDownLoadModel.Instance.ByteConverter(num3) + "/" + SubPackageDownLoadModel.Instance.ByteConverter(num4),
				SubPackageDownLoadModel.Instance.ByteConverter(num2)
			}));
		}
		bool flag = GetItem(18).IsUIActiveSelf();
		if (State == ESubPackageDownLoadState.Finish || State == ESubPackageDownLoadState.None || num2 == 0L)
		{
			GetItem(18).SetUIActive(false);
			GetSprite(5).SetFillAmount(0f);
			return;
		}
		GetItem(18).SetUIActive(num > 0);
		float fillAmount = (float)num / (float)num2;
		GetSprite(5).SetFillAmount(fillAmount);
		if (!flag && num > 0)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Load");
		}
	}

	public void RefreshDownLoadStateByTime()
	{
		if (State == ESubPackageDownLoadState.DownLoading)
		{
			RefreshTipsText();
		}
	}

	public UUIItem GetToggleItem()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(17)).RootUIComp);
	}

	private void OnClickHelpBtn()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		OnClickHelpBtnCallBack?.Invoke(VersionId, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(2)).RootUIComp));
	}

	private void OnClickStartBtn()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		foreach (int subPackage in SubPackageList)
		{
			if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(subPackage) == ESubPackageDownLoadState.Pause)
			{
				SubPackageController.Instance.RestartSubPackageDownLoading(subPackage, RefreshDownLoadState);
				break;
			}
		}
	}

	private void OnClickAllDownLoadBtn()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoading() && Type != ESubPackageDownLoadVersionType.Key)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Des_WaitKeyItemDownLoad");
		}
		SubPackageController.Instance.PushSubPackageDownLoading(SubPackageList, () =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			if ((int)GetExtendToggle(17).ToggleState == 1 || IsSingleVersion)
			{
				RefreshDownLoadState();
			}
			else
			{
				OnClickCallBack?.Invoke(VersionId, arg2: true);
			}
		});
	}

	private void OnClickStopBtn()
	{
		OnClickBtn?.Invoke();
		foreach (int subPackage in SubPackageList)
		{
			if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(subPackage) == ESubPackageDownLoadState.DownLoading)
			{
				SubPackageController.Instance.StopSubPackageDownLoading(subPackage, RefreshDownLoadState);
			}
		}
	}

	private void OnClickCancelBtn()
	{
		OnClickBtn?.Invoke();
		SubPackageController.Instance.CancelSubPackageDownLoadingList(SubPackageList);
		RefreshDownLoadState();
	}

	private void OnClickPriorityBtn()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		OnClickBtn?.Invoke();
		SubPackageController.Instance.PrioritySubPackageDownLoading(SubPackageList, RefreshDownLoadState);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (!IsSingleVersion)
		{
			OnClickCallBack?.Invoke(VersionId, (int)state == 1);
		}
	}

	private void RefreshDownLoadState()
	{
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackDownLoadState);
	}

	private void OnRefreshSubPackDownLoadVersionState()
	{
		RefreshState();
		RefreshTipsText();
	}
}
