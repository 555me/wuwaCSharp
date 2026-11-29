namespace CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryTipsBuffInfo : IHonamiStoryTipsBuffInfo
{
	public int BuffId { get; set; }

	public int? TagId { get; set; }

	public int? RoleId { get; set; }

	public bool FromTeamView { get; set; }
}
