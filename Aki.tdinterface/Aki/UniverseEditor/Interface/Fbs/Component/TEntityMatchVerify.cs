using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TEntityMatchVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEntityMatch)typeId switch
		{
			TEntityMatch.IEntityMatchAllCharacter => IEntityMatchAllCharacterVerify.Verify(verifier, tablePos), 
			TEntityMatch.IEntityMatchDynamic => IEntityMatchDynamicVerify.Verify(verifier, tablePos), 
			TEntityMatch.IEntityMatchPlayer => IEntityMatchPlayerVerify.Verify(verifier, tablePos), 
			TEntityMatch.IEntityMatchSpecificBp => IEntityMatchSpecificBpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
