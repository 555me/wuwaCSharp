namespace CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryAttrData
{
	string Name { get; set; }

	string IconPath { get; set; }

	int OldValue { get; set; }

	int NewValue { get; set; }

	bool IsPercent { get; set; }
}
