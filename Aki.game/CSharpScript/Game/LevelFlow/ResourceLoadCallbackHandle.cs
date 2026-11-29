using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow;

public class ResourceLoadCallbackHandle
{
	public string Path;

	public Action<UObject?, string> Callback;

	public int ResourceSystemId = -1;

	public UObject? Asset;

	public bool LoadAsyncFinished;

	public ResourceLoadCallbackHandle(string path, Action<UObject?> callback)
	{
		Path = path;
		Callback = (UObject? asset, string p) =>
		{
			callback(asset);
		};
	}
}
