using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSaveReminderAction : SolarSchoolActionBase
{
	public const string ParamKeyConfirmId = "ConfirmId";

	private int ConfirmId;

	private bool ConfirmBoxOpened;

	private bool SaveViewOpened;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		ConfirmId = ActivityActionBase.GetParamInt(parameters, "ConfirmId");
	}

	protected override void OnStart()
	{
		if (ConfirmId <= 0)
		{
			OpenSaveView();
		}
		else if (!ConfirmBoxConfig.Instance.GetConfirmBoxConfig(ConfirmId).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", ActionId);
			buffer[1] = ("confirmId", ConfirmId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] SaveReminderAction 确认框配置缺失", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)ConfirmId)
			{
				DestroyFunction = OnConfirmBoxDestroyed
			};
			confirmBoxDataNew.FunctionMap[2] = OpenSaveView;
			ConfirmBoxOpened = true;
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolConfirmPopupView, confirmBoxDataNew);
		}
	}

	private void OpenSaveView()
	{
		SolarSchoolSaveViewParam param = new SolarSchoolSaveViewParam(SolarSchoolGamePlayModel.Instance.ActivityId, ESolarSchoolSaveViewMode.Save, returnToSettingOnClose: false, closeAfterSaved: true, OnSaveViewClosed);
		SaveViewOpened = true;
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolSaveView, param);
	}

	private void OnConfirmBoxDestroyed()
	{
		ConfirmBoxOpened = false;
		if (!SaveViewOpened)
		{
			MarkDone();
		}
	}

	private void OnSaveViewClosed()
	{
		SaveViewOpened = false;
		MarkDone();
	}

	protected override void OnDelete()
	{
		if (ConfirmBoxOpened)
		{
			ConfirmBoxOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolConfirmPopupView);
		}
		if (SaveViewOpened)
		{
			SaveViewOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolSaveView);
		}
	}
}
