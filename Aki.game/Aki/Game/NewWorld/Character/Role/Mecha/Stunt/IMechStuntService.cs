namespace Aki.Game.NewWorld.Character.Role.Mecha.Stunt;

public interface IMechStuntService
{
	bool TryGetStuntConfig(out MechStuntConfig config);
}
