using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightArchiveTip : UiViewBase
{
	private class EComponent
	{
		public const int BtnContinue = 0;

		public const int BtnStartDirectly = 1;

		public const int TextName = 2;

		public const int TextTime = 3;

		public const int TextScore = 4;
	}

	private MotorFightActivityData? ActivityData;

	private int SelectedLevelId;

	private int LastSavedLevelId;

	public MotorFightArchiveTip(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnContinueBtnClick));
		num++;
		span2[num] = (1, new Action(OnStartDirectlyBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		SelectedLevelId = (int)OpenParam;
		ActivityData = MotorFightController.Instance.GetMotorFightActivityData();
		MotorFightLastSaveData lastSavedLevelData = ActivityData.GetLastSavedLevelData();
		if (lastSavedLevelData == null)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗存档数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LastSavedLevelId = lastSavedLevelData.LevelId;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(ActivityData.GetLevelDataById(LastSavedLevelId).LevelName, (string)null);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(localTextNew, true);
		}
		long num = MathUtils.Instance.LongToNumber(lastSavedLevelData.CostTime);
		string timeDataFormatWithHour = TimeUtil.Instance.GetTimeDataFormatWithHour(num);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(timeDataFormatWithHour, true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText(lastSavedLevelData.Score.ToString(), true);
		}
	}

	private void OnContinueBtnClick()
	{
		MotorFightLevelData levelDataById = ActivityData.GetLevelDataById(LastSavedLevelId);
		MotorFightController.Instance.EnterMotorFightDungeonDirectly(LastSavedLevelId, levelDataById.RoleId, isContinue: true);
	}

	private void OnStartDirectlyBtnClick()
	{
		MotorFightController.Instance.RequestSettlement(isShowSettleView: false);
		MotorFightLevelData levelDataById = ActivityData.GetLevelDataById(SelectedLevelId);
		MotorFightLevelDetailViewModel param = new MotorFightLevelDetailViewModel(ActivityData, levelDataById);
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.MotorFightLevelDetailView, param);
	}
}
