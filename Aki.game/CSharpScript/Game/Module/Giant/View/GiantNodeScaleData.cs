using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.View;

public class GiantNodeScaleData : IGiantNodeScaleData
{
	public required int NodeIndex { get; set; }

	public required int Value { get; set; }

	public required EGiantNodeScaleState State { get; set; }

	public required bool IsGot { get; set; }

	public required bool CanClaim { get; set; }

	public required bool ShowCurrentMark { get; set; }

	public required Action<int, bool, UUIItem> OnClick { get; set; }
}
