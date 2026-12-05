using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressEntryItemPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TxtNum = 0;

		public const int TxtContent = 1;

		public const int BtnItem = 2;

		public const int TxtIcon = 3;
	}

	private EActivityRegressEntranceType? EntryType;

	private Nullable Config;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnEntryBtnClick)) };
	}

	private void OnEntryBtnClick()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityRegressModel.Instance.CheckIfEntryOpen(Config.Value).Item1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Role_Lock");
			return;
		}
		switch (EntryType.Value)
		{
		case EActivityRegressEntranceType.NewArea:
			ActivityRegressHelper.ReportRecallLog1023(EReportLogEventType.NewArea);
			UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, EActivityMainSubViewType.Area);
			break;
		case EActivityRegressEntranceType.NewMainLine:
			ActivityRegressHelper.ReportRecallLog1023(EReportLogEventType.NewMainLine);
			UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, EActivityMainSubViewType.MainLine);
			break;
		case EActivityRegressEntranceType.NewRole1:
			ActivityRegressHelper.ReportRecallLog1023(EReportLogEventType.NewRole);
			UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, EActivityMainSubViewType.Role1);
			break;
		case EActivityRegressEntranceType.NewRole2:
			ActivityRegressHelper.ReportRecallLog1023(EReportLogEventType.NewRole);
			UiManager.Instance.OpenView(EUiViewName.ActivityRegressMainView, EActivityMainSubViewType.Role2);
			break;
		}
	}

	public void RefreshData(EActivityRegressEntranceType entryType, Nullable config)
	{
		EntryType = entryType;
		Config = config;
		bool hasValue = config.HasValue;
		SetUiActive(hasValue);
		if (hasValue)
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			Log.Instance.Warn((ELogModule)242, (ELogAuthor)64, "ActivityRegressEntryItemPanel.RefreshView->回流活动入口配置为空", default(ReadOnlySpan<(string, object)>));
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		UUIText text = GetText(0);
		RegressEntry value = Config.Value;
		string title = value.Title;
		LguiUtil.Instance.SetLocalTextNew(text, title ?? "");
		GetText(1).SetText("", true);
		string currentBgResourcePathByGender = GetCurrentBgResourcePathByGender(Config.Value);
		UUITexture texture = GetTexture(3);
		bool item = ActivityRegressModel.Instance.CheckIfEntryOpen(Config.Value).Item1;
		((UUIItem)texture).SetUIActive(item);
		SetTextureByPath(currentBgResourcePathByGender, texture);
	}

	private string GetCurrentBgResourcePathByGender(RegressEntry config)
	{
		return PlayerInfoModel.Instance.GetPlayerGender() switch
		{
			EPlayerGender.Male => config.IconPath ?? "", 
			EPlayerGender.Female => config.IconPathF ?? "", 
			_ => "", 
		};
	}
}
