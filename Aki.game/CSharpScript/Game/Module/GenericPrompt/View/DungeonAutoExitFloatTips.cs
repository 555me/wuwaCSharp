using System;
using System.Globalization;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class DungeonAutoExitFloatTips : GenericPromptFloatTipsBase
{
	public DungeonAutoExitFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<double, double>(EEventName.OnGamePlayCdChanged, UpdateCountDown);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(UpdateCountDown));
	}

	private void UpdateCountDown(double cdRemainTime, double d)
	{
		SetMainText(new _003C_003Ez__ReadOnlySingleElementList<object>(cdRemainTime.ToString(CultureInfo.InvariantCulture)));
	}
}
