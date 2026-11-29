using UnrealEngine;

namespace CSharpScript.Game.Module.Area.AreaFunction;

public static class AreaFunctionUtils
{
	public static Entity? GetLocalRoleEntity()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return null;
		}
		return ((EntityComponent)characterActorComponent).Entity;
	}
}
