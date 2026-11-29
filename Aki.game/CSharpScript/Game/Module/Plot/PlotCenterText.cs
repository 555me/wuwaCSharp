using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

public class PlotCenterText
{
	public string? Text;

	public string AudioId;

	public bool AutoClose;

	public IUniversalTone? UniversalTone;

	public IPostAkEventType? TalkAkEvent;

	public IPostAkEventType? TalkEndAkEvent;

	public Nullable Config;

	public Action? Callback;

	public PlotCenterText()
	{
		Text = "";
		AudioId = "";
		AutoClose = false;
		UniversalTone = null;
		TalkAkEvent = null;
		TalkEndAkEvent = null;
		Config = null;
		Callback = null;
	}

	public void Clear()
	{
		Text = null;
		AudioId = "";
		AutoClose = false;
		UniversalTone = null;
		TalkAkEvent = null;
		Config = null;
		Callback = null;
	}
}
