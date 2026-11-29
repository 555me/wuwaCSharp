using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IDockyardViewInterface
{
	void ShowTipsPanel(int id);

	void HideTipsPanel();

	void SetTrawlState(bool state);

	void CloseMe(Action<bool>? callback = null);

	void NotifyQuicklySellActive(bool isActive);

	UUIItem GetQuicklySellPanelParentItem();
}
