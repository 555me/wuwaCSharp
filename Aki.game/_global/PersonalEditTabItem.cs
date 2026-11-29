using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using UnrealEngine;

public class PersonalEditTabItem : GridProxyAbstract<EPersonalEditDefine>
{
	private ERedDotName? RedDotName;

	private EPersonalEditDefine PersonalEditType;

	protected Action<int, EPersonalEditDefine>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(EPersonalEditDefine personalEditType, bool isSelected, int gridIndex)
	{
		PersonalEditType = personalEditType;
		string textStringId = string.Empty;
		switch (personalEditType)
		{
		case EPersonalEditDefine.HeadPhoto:
			textStringId = "Personalize_HeadPhoto";
			break;
		case EPersonalEditDefine.Card:
			textStringId = "Personalize_Card";
			RedDotName = ERedDotName.PersonalCard;
			break;
		case EPersonalEditDefine.PlayerTitle:
			textStringId = "Personalize_Title";
			RedDotName = ERedDotName.PersonalTitle;
			break;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		BindRedDot();
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(GridIndex, PersonalEditType);
		}
	}

	public void SetToggleCallBack(Action<int, EPersonalEditDefine> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void BindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(2);
			RedDotController.Instance.BindRedDot(RedDotName.Value, item);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2));
			RedDotName = null;
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (PersonalEditType == EPersonalEditDefine.PlayerTitle)
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)76) as ServerStorageBoolean).Set(false);
			EventSystem.Instance.Emit(EEventName.OnPlayerTitleRefreshRedDot);
		}
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
