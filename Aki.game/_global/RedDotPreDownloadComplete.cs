using System;
using CSharpScript.Game.Common.Event;

public class RedDotPreDownloadComplete : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.PreDownloadStateUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.PreDownloadStateUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PreDownloadModel.Instance.IsComplete();
	}
}
