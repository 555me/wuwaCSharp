using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Capability.Editor;

public class RowPool
{
	public required UTextBlock Label;

	public UCanvasPanelSlot? LabelSlot;

	public required string LabelText;

	public required List<UImage> Spans;

	public required List<UCanvasPanelSlot?> SpanSlots;

	public required List<UImage> Events;

	public required List<UCanvasPanelSlot?> EventSlots;

	public required int UsedSpans;

	public required int UsedEvents;
}
