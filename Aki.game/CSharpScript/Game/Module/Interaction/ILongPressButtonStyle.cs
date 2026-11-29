using System;

namespace CSharpScript.Game.Module.Interaction;

public interface ILongPressButtonStyle
{
	string ResourceId { get; set; }

	Func<InteractionLongPressButton> Create { get; set; }

	Func<ILongPressInteractRestriction> CreateRestriction { get; set; }
}
