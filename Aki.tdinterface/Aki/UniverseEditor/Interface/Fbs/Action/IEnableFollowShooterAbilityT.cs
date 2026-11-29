using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableFollowShooterAbilityT
{
	public bool Enable { get; set; }

	public int Id { get; set; }

	public IFollowShooterJellyFishAbilityT AbilityType { get; set; }

	public IEnableFollowShooterAbilityT()
	{
		Enable = false;
		Id = 0;
		AbilityType = null;
	}
}
