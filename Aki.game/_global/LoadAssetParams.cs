using System;
using UnrealEngine;

public class LoadAssetParams<TD> where TD : UDataAsset
{
	public UObject? Context;

	public int Id;

	public string Path = "";

	public TMap<TD, int>? NativeContainer;

	public Action<TD>? Callback;

	public Action<string>? FailCallback;

	public int KscWorldHandle;
}
