namespace CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryAttrData : IHonamiStoryAttrData
{
	public string Name { get; set; } = string.Empty;

	public string IconPath { get; set; } = string.Empty;

	public int OldValue { get; set; }

	public int NewValue { get; set; }

	public bool IsPercent { get; set; }
}
