using System;
using UnrealEngine;

public class IDeathEffectData
{
	public string Path = "";

	public UObject? DataAsset;

	public bool? NeedCallback;

	public int? CallbackPriority;

	public Nullable EndRule;
}
