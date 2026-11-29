using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEntityMatchConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityMatchConfig_Union)typeId switch
		{
			IEntityMatchConfig_Union.IEntityMatchConfig => IEntityMatchConfigVerify.Verify(verifier, tablePos), 
			IEntityMatchConfig_Union.IEntityMatchAllCharacter => IEntityMatchAllCharacterVerify.Verify(verifier, tablePos), 
			IEntityMatchConfig_Union.IEntityMatchPlayer => IEntityMatchPlayerVerify.Verify(verifier, tablePos), 
			IEntityMatchConfig_Union.IEntityMatchDynamic => IEntityMatchDynamicVerify.Verify(verifier, tablePos), 
			IEntityMatchConfig_Union.IEntityMatchSpecificBp => IEntityMatchSpecificBpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
