using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.MusicalInstrument;

namespace CSharpScript.Game.Ui;

public class MusicalInstrumentInputDistribute : InputDistributeSetup
{
	private readonly List<string> TagNames = new List<string>();

	public override bool OnRefresh()
	{
		MusicalInstrumentModel instance = MusicalInstrumentModel.Instance;
		if (instance == null || !instance.IsAnyInputRestricted)
		{
			return false;
		}
		TagNames.Clear();
		TagNames.Add("UiInputRoot");
		if (!UiManager.Instance.IsViewOpen(EUiViewName.HelpView))
		{
			if (!Info.Instance.IsInGamepad())
			{
				TagNames.Add("FightInputRoot.FightInput.AxisInput.CameraInput");
			}
			else
			{
				TagNames.Add("FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation");
			}
		}
		SetInputDistributeTags(TagNames);
		Log.Instance.Info((ELogModule)31, (ELogAuthor)88, "[InputDistribute] 乐器玩法下允许的输入", new ReadOnlySpan<(string, object)>(("tagNames", (object)TagNames)));
		return true;
	}
}
