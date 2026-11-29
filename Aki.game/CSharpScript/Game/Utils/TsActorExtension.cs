using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public static class TsActorExtension
{
	public static Entity? GetEntityNoBlueprint(this ABaseCharacter? a)
	{
		if (a is TsBaseCharacter tsBaseCharacter)
		{
			return tsBaseCharacter.GetEntityNoBlueprint();
		}
		if (a is TsBaseVehicle tsBaseVehicle)
		{
			return tsBaseVehicle.GetEntityNoBlueprint();
		}
		return null;
	}

	public static void SetDitherEffect(this ABaseCharacter? a, float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		if (a is TsBaseCharacter tsBaseCharacter)
		{
			tsBaseCharacter.SetDitherEffect(dither, ditherType);
		}
		else if (a is TsBaseVehicle tsBaseVehicle)
		{
			tsBaseVehicle.SetDitherEffect(dither, ditherType);
		}
	}
}
