using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class TeamTeleportFloatTips : GenericPromptFloatTipsBase
{
	public TeamTeleportFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		TickDuration = (OpenParam as IPromptParamHub).Duration.GetValueOrDefault() * 1000f;
		LguiUtil.Instance.SetLocalTextNew(MainText, "TeamTeleport_Tips", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetRemainTimeDataFormat3(TickDuration)));
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
	}

	protected override void OnTick(float delta)
	{
		if (TickTime >= TickDuration)
		{
			CloseMe();
			return;
		}
		TickTime += delta;
		LguiUtil.Instance.SetLocalTextNew(MainText, "TeamTeleport_Tips", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetRemainTimeDataFormat3(TickDuration - TickTime)));
	}
}
