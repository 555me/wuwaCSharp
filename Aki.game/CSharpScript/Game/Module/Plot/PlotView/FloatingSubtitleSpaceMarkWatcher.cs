using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class FloatingSubtitleSpaceMarkWatcher
{
	private const int POLL_INTERVAL_MS = 100;

	private Ticker? Ticker;

	private UUIText? Text;

	private string RawText = "";

	private int LastSpaceSize;

	public void Start(UUIText? text)
	{
		Stop();
		if (!ObjectUtils.IsValid((UObject)(object)text))
		{
			return;
		}
		string text2 = text.GetText();
		int spaceSize = FloatingSubtitleLanguageUtil.Instance.GetSpaceSize(text.GetSize());
		if (FloatingSubtitleLanguageUtil.Instance.RefreshSpaceMark(text, text2, spaceSize))
		{
			Text = text;
			RawText = text2;
			LastSpaceSize = spaceSize;
			Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "FloatingSubtitleSpaceMark", (ETickingGroup)0, false, 0, false);
			if (Ticker != null)
			{
				Ticker.TickIntervalMs = 100;
			}
		}
	}

	public void Stop()
	{
		if (Ticker != null)
		{
			TickSystem.Instance.Remove(Ticker.Id);
			Ticker = null;
		}
		Text = null;
		RawText = "";
		LastSpaceSize = 0;
	}

	private void OnTick(float delta)
	{
		UUIText text = Text;
		if (!ObjectUtils.IsValid((UObject)(object)text))
		{
			Stop();
			return;
		}
		int spaceSize = FloatingSubtitleLanguageUtil.Instance.GetSpaceSize(text.GetSize());
		if (spaceSize > 0 && spaceSize != LastSpaceSize)
		{
			LastSpaceSize = spaceSize;
			FloatingSubtitleLanguageUtil.Instance.RefreshSpaceMark(text, RawText, spaceSize);
		}
	}
}
