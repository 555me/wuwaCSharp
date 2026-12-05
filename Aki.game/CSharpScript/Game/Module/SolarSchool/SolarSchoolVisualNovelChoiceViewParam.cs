using System;
using CSharpScript.Game.Module.VisualNovel;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelChoiceViewParam
{
	public VisualNovelChoiceData ChoiceData { get; }

	public VisualNovelContext Context { get; }

	public Action<int> OnChoiceSelected { get; }

	public Func<bool> CanSelect { get; }

	public SolarSchoolVisualNovelChoiceViewParam(VisualNovelChoiceData choiceData, VisualNovelContext context, Action<int> onChoiceSelected, Func<bool> canSelect)
	{
		ChoiceData = choiceData;
		Context = context;
		OnChoiceSelected = onChoiceSelected;
		CanSelect = canSelect;
	}
}
