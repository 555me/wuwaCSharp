using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PersonalBirthView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private CircleAttachView<int, PersonalBirthAttachItem>? LeftCircleExhibitionView;

	private CircleAttachView<int, PersonalBirthAttachItem>? RightCircleExhibitionView;

	private int? MonthNumber;

	private int? DayNumber;

	private readonly int[] BigMonth = new int[7] { 1, 3, 5, 7, 8, 10, 12 };

	private readonly int BigMonthDays = 31;

	private readonly int SmallMonthDays = 30;

	private readonly int FebruaryDays = 29;

	private bool IsSelectMonthToggle;

	private bool IsSelectDayToggle;

	private const int SHOW_GAP = 2;

	private const int MONTH_COUNT = 12;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIText)),
			(13, typeof(UUIExtendToggle)),
			(14, typeof(UUIInteractionGroup))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnLeftButtonClicked)),
			(5, new Action(OnRightButtonClicked))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)OnBirthChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)OnBirthChange);
	}

	private void OnBirthChange()
	{
		string textById = TextConfig.Instance.GetTextById("SetBirthSuccess");
		ScrollingTipsController.Instance.ShowTipsByText(textById);
		CloseMe();
	}

	protected void OnLeftButtonClicked()
	{
		CloseMe();
	}

	protected void OnRightButtonClicked()
	{
		if (IsSetBirth())
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SetBirthDay);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			double timeStampSecond = TimeUtil.Instance.GetServerTimeStamp() / (double)TimeUtil.Instance.InverseMillisecond;
			DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(timeStampSecond);
			PersonalController.Instance.SendBirthdayInitRequest(dataFromTimeStamp.Year * 10000 + MonthNumber.Value * 100 + DayNumber.Value);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void OnMonthButtonClick()
	{
		if (!IsSetBirth())
		{
			RefreshLeftCircleExhibitionView();
			IsSelectMonthToggle = true;
		}
	}

	protected void OnDayButtonClick()
	{
		if (!IsSetBirth() && IsSelectMonthToggle)
		{
			RefreshRightCircleExhibitionView();
			IsSelectDayToggle = true;
		}
	}

	protected bool IsSetBirth()
	{
		int birthday = PersonalModel.Instance.GetBirthday();
		if (BirthdayModel.Instance.GetBirthdayIsReset() && birthday != 0)
		{
			return true;
		}
		return false;
	}

	protected void CloseClick()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalText(GetText(8), "AcquireCancel");
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "PrefabTextItem_1541715829_Text");
		UUIText text = GetText(6);
		((UUIItem)text).SetUIActive(true);
		UUIText text2 = GetText(7);
		((UUIItem)text2).SetUIActive(true);
		if (IsSetBirth())
		{
			int birthday = PersonalModel.Instance.GetBirthday();
			int date = birthday / 100;
			int date2 = birthday % 100;
			text.SetText(PersonalConfig.Instance.GetBirthLocalText(date, EBirthDateType.MONTH), true);
			text2.SetText(PersonalConfig.Instance.GetBirthLocalText(date2, EBirthDateType.DAY), true);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(true);
			GetInteractionGroup(14).SetInteractable(true);
			LguiUtil.Instance.SetLocalText(GetText(12), "BirthIsSetCanNotChange");
		}
		else
		{
			MonthNumber = 1;
			DayNumber = 1;
			text.SetText(MonthNumber.ToString(), true);
			text2.SetText(DayNumber.ToString(), true);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
			GetInteractionGroup(14).SetInteractable(false);
			LguiUtil.Instance.SetLocalText(GetText(12), "SetBirthCanNotChange");
			OnMonthButtonClick();
			OnDayButtonClick();
		}
		EToggleState val = (EToggleState)(PersonalModel.Instance.GetBirthdayDisplay() ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(13);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void RefreshLeftCircleExhibitionView()
	{
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		LeftCircleExhibitionView = new CircleAttachView<int, PersonalBirthAttachItem>(((UActorComponent)item).GetOwner(), isNeedScrollCallback: true);
		LeftCircleExhibitionView.CreateItems(((UActorComponent)item2).GetOwner(), 2f, OnCreateLeftCircleItem, EAttachDirection.Vertical);
		List<int> list = new List<int>();
		for (int i = 1; i <= 12; i++)
		{
			list.Add(i);
		}
		LeftCircleExhibitionView.ReloadView(list.Count, list.ToArray());
		item2.SetUIActive(false);
	}

	private PersonalBirthAttachItem OnCreateLeftCircleItem(AActor actor, int index, int showNum)
	{
		PersonalBirthAttachItem personalBirthAttachItem = new PersonalBirthAttachItem(actor);
		personalBirthAttachItem.SetDateType(EBirthDateType.MONTH);
		personalBirthAttachItem.BindOnSelected(OnSelectedLeftNum);
		return personalBirthAttachItem;
	}

	private void OnSelectedLeftNum(int num)
	{
		MonthNumber = num;
		GetText(6).SetText(num.ToString(), true);
		if (IsSelectDayToggle)
		{
			if (DayNumber.HasValue)
			{
				((UUISelectableComponent)GetButton(5)).SetSelfInteractive(true);
				GetInteractionGroup(14).SetInteractable(true);
				DayNumber = 1;
				GetText(7).SetText(DayNumber.ToString(), true);
			}
			RefreshRightCircleExhibitionView();
		}
	}

	private void RefreshRightCircleExhibitionView()
	{
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(3);
		if (RightCircleExhibitionView == null)
		{
			RightCircleExhibitionView = new CircleAttachView<int, PersonalBirthAttachItem>(((UActorComponent)item).GetOwner(), isNeedScrollCallback: true);
			RightCircleExhibitionView.CreateItems(((UActorComponent)item2).GetOwner(), 2f, OnCreateRightCircleItem, EAttachDirection.Vertical);
		}
		int days = GetDays(MonthNumber.Value);
		List<int> list = new List<int>();
		for (int i = 1; i <= days; i++)
		{
			list.Add(i);
		}
		RightCircleExhibitionView.ReloadView(list.Count, list.ToArray());
		item2.SetUIActive(false);
	}

	private PersonalBirthAttachItem OnCreateRightCircleItem(AActor actor, int index, int showNum)
	{
		PersonalBirthAttachItem personalBirthAttachItem = new PersonalBirthAttachItem(actor);
		personalBirthAttachItem.SetDateType(EBirthDateType.DAY);
		personalBirthAttachItem.BindOnSelected(OnSelectedRightNum);
		return personalBirthAttachItem;
	}

	private void OnSelectedRightNum(int num)
	{
		DayNumber = num;
		if (MonthNumber.HasValue)
		{
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(true);
			GetInteractionGroup(14).SetInteractable(true);
		}
		GetText(7).SetText(num.ToString(), true);
	}

	private int GetDays(int month)
	{
		if (month == 2)
		{
			return FebruaryDays;
		}
		int num = BigMonth.Length;
		for (int i = 0; i < num; i++)
		{
			if (BigMonth[i] == month)
			{
				return BigMonthDays;
			}
		}
		return SmallMonthDays;
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnBeforeHide()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(13);
		bool flag = ((extendToggle != null) ? new Nullable(extendToggle.GetToggleState()) : ((Nullable)null)) == (Nullable)1;
		bool birthdayDisplay = PersonalModel.Instance.GetBirthdayDisplay();
		if (flag != birthdayDisplay)
		{
			PersonalController.Instance.SendBirthdayShowSetRequest(flag);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LeftCircleExhibitionView?.Clear();
		RightCircleExhibitionView?.Clear();
	}
}
