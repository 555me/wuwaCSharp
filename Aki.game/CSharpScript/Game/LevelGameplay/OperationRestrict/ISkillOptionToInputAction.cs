using AkiClient.Game.Aki.Character.Input.Enum;

namespace CSharpScript.Game.LevelGamePlay.OperationRestrict;

public class ISkillOptionToInputAction
{
	public string OptionKey { get; set; }

	public EInputAction InputAction { get; set; }
}
