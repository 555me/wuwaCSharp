namespace CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryTipsBuffInfo
{
	int BuffId { get; set; }

	int? TagId { get; set; }

	int? RoleId { get; set; }

	bool FromTeamView { get; set; }
}
