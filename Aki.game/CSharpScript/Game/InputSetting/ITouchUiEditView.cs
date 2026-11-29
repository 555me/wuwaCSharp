using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public interface ITouchUiEditView
{
	UUIItem GetAttachRoot();

	UUISliderComponent? GetScaleSlider();
}
