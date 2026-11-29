using System;

namespace CSharpScript.Game.Module.Interaction;

public class LongPressButtonStyle : ILongPressButtonStyle
{
	public required string ResourceId { get; set; }

	public required Func<InteractionLongPressButton> Create { get; set; }

	public required Func<ILongPressInteractRestriction> CreateRestriction { get; set; }
}
