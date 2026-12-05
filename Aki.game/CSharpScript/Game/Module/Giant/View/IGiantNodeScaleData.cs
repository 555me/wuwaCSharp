using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.View;

public interface IGiantNodeScaleData
{
	int NodeIndex { get; set; }

	int Value { get; set; }

	EGiantNodeScaleState State { get; set; }

	bool IsGot { get; set; }

	bool CanClaim { get; set; }

	bool ShowCurrentMark { get; set; }

	Action<int, bool, UUIItem> OnClick { get; set; }
}
