using System;

namespace CSharpScript.Launcher.PreDownload;

public interface IPreDownload
{
	bool IsPreDownloadEnabled();

	void CheckEnabledWithTick();

	void TryRemoveTick();

	void AddEnabledEvent(Action cb);

	void RemoveEnabledEvent(Action cb);

	void AddCompleteEvent(Action cb);

	void RemoveCompleteEvent(Action cb);

	void SetView(IPreDownloadUiEvent ui);

	void ClearView();

	long GetDownloadSize();

	long GetNeedSpace();

	void Start(EPreDownloadMode mode);

	void Stop();

	void Resume();

	bool IsDownloading();

	bool IsComplete();

	EPreDownloadState GetState();
}
