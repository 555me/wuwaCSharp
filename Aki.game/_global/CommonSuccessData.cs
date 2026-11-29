using System;
using Aki.Config;
using CSharpScript.Game.Module.Common;

public class CommonSuccessData
{
	private string TitleText = "";

	private string SubTitleText = "";

	private string ClickText = "";

	private Action? ClickFunction;

	private string AudioPath = "";

	private bool NeedDelay = true;

	public void SetTitleText(string text)
	{
		TitleText = text;
	}

	public void SetSubTitleText(string text)
	{
		SubTitleText = text;
	}

	public void SetClickText(string text)
	{
		ClickText = text;
	}

	public string GetTitleText()
	{
		return TitleText;
	}

	public string GetSubTitleText()
	{
		return SubTitleText;
	}

	public string GetClickText()
	{
		return ClickText;
	}

	public void SetClickFunction(Action clickFunction)
	{
		ClickFunction = clickFunction;
	}

	public Action? GetClickFunction()
	{
		return ClickFunction;
	}

	public void SetAudioId(string audioId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable audioPath = AudioConfig.Instance.GetAudioPath(audioId);
		if (audioPath.HasValue)
		{
			Audio value = audioPath.Value;
			AudioPath = value.Path;
		}
	}

	public string GetAudioPath()
	{
		return AudioPath;
	}

	public void SetNeedDelay(bool needDelay)
	{
		NeedDelay = needDelay;
	}

	public bool GetNeedDelay()
	{
		return NeedDelay;
	}
}
