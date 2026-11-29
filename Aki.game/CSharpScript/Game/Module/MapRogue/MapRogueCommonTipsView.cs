using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueCommonTipsView : UiViewBase
{
	private int OpIncId;

	public MapRogueCommonTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIButtonComponent)) };
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnMaskButtonClick)) };
	}

	private void OnMaskButtonClick()
	{
		if (UiViewSequence.HasSequenceNameInPlaying(UiViewSequence.StartSequenceName))
		{
			UiViewSequence.StopSequenceByKey(UiViewSequence.StartSequenceName, needEvent: true, toLastFrame: true);
		}
	}

	protected override void OnAfterShow()
	{
		CloseMe((bool _) =>
		{
			MapRogueModel.Instance.ExecuteOpData(OpIncId);
		});
	}

	protected override void OnStart()
	{
		OpIncId = (int)OpenParam;
	}

	protected override void OnBeforeShow()
	{
	}
}
