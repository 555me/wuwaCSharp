using System;

namespace CSharpScript.Launcher.PreDownload;

public class NullPreDownload : IPreDownload
{
	public bool IsPreDownloadEnabled()
	{
		return false;
	}

	public void CheckEnabledWithTick()
	{
	}

	public void TryRemoveTick()
	{
	}

	public void AddEnabledEvent(Action cb)
	{
	}

	public void RemoveEnabledEvent(Action cb)
	{
	}

	public void AddCompleteEvent(Action cb)
	{
	}

	public void RemoveCompleteEvent(Action cb)
	{
	}

	public void SetView(IPreDownloadUiEvent ui)
	{
	}

	public void ClearView()
	{
	}

	public long GetDownloadSize()
	{
		return 0L;
	}

	public long GetNeedSpace()
	{
		return 0L;
	}

	public void Start(EPreDownloadMode mode)
	{
	}

	public void Stop()
	{
	}

	public void Resume()
	{
	}

	public bool IsDownloading()
	{
		return false;
	}

	public bool IsComplete()
	{
		return false;
	}

	public EPreDownloadState GetState()
	{
		return EPreDownloadState.Disabled;
	}
}
