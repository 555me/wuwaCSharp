using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolItemGetPopupAction : SolarSchoolActionBase
{
	private int ItemId;

	private int Count;

	private bool IsPopupOpened;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		ItemId = ActivityActionBase.GetParamInt(parameters, "ItemId");
		Count = ActivityActionBase.GetParamInt(parameters, "Count");
	}

	protected override void OnStart()
	{
		if (ItemId <= 0 || Count < 0 || !SolarSchoolConfig.Instance.GetItem(ItemId).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("actionId", ActionId);
			buffer[1] = ("itemId", ItemId);
			buffer[2] = ("count", Count);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] ItemGetPopupAction 参数非法", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
		}
		else
		{
			IsPopupOpened = true;
			SolarSchoolUtils.ShowTipsPopup(ItemId, Count, OnPopupClosed);
		}
	}

	private void OnPopupClosed()
	{
		IsPopupOpened = false;
		MarkDone();
	}

	protected override void OnDelete()
	{
		if (IsPopupOpened)
		{
			IsPopupOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolTipsPopupView);
		}
	}
}
