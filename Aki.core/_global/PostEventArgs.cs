using System;
using UnrealEngine;

public struct PostEventArgs
{
	public ECallbackMask? CallbackMask;

	public Action<EAkCallbackType, UAkCallbackInfo?>? CallbackHandler;

	public string? ExternalSourceName;

	public string? ExternalSourceMediaName;

	public bool? StopWhenOwnerDestroyed;

	public Func<bool>? CanPost;

	public Action<int, EAudioPostResult>? OnPostResult;
}
