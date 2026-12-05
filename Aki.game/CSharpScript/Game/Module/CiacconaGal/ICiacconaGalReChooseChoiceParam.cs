using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public interface ICiacconaGalReChooseChoiceParam
{
	string Text { get; set; }

	EToggleState TogState { get; set; }

	string IconResId { get; set; }

	Action OnClick { get; set; }
}
