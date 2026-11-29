using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IProceduralMaterialType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProceduralMaterialType_Union)typeId switch
		{
			IProceduralMaterialType_Union.IProceduralMaterialType => IProceduralMaterialTypeVerify.Verify(verifier, tablePos), 
			IProceduralMaterialType_Union.ICustomPrimitiveDataConfig => ICustomPrimitiveDataConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
