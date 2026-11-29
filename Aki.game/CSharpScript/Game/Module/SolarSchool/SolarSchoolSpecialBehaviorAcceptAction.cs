using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSpecialBehaviorAcceptAction : SolarSchoolActionBase
{
	private int BehaviorId;

	private bool ViewOpened;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		BehaviorId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolBehaviorId", BehaviorId);
	}

	protected override void OnStart()
	{
		if (BehaviorId <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", ActionId);
			buffer[1] = ("behaviorId", BehaviorId);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 特批接取 Action 参数非法", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
		}
		else
		{
			SolarSchoolSpecialBehaviorCenter.Instance.MarkSpecialTalkViewed(BehaviorId);
			ViewOpened = true;
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolSpecialBehaviorAcceptView, new SolarSchoolSpecialBehaviorAcceptParam
			{
				BehaviorId = BehaviorId,
				HideClose = true,
				OnAccepted = OnAccepted
			});
		}
	}

	private void OnAccepted()
	{
		ViewOpened = false;
		MarkDone();
	}

	protected override void OnDelete()
	{
		CloseOpenedView();
	}

	private void CloseOpenedView()
	{
		if (ViewOpened)
		{
			ViewOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolSpecialBehaviorAcceptView);
		}
	}
}
