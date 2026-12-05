using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

internal class CharMaterialControllerHandle
{
	public int HandleId;

	public UObject? UserData;

	public PD_CharacterControllerData_C? AssetData;

	public string? ExtraMeshBodyName;
}
