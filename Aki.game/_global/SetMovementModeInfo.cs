using System;
using UnrealEngine;

public class SetMovementModeInfo
{
	public EMovementMode Mode;

	public byte CustomMode;

	public Action Callback;

	public long? Uid;

	public string? Context;
}
