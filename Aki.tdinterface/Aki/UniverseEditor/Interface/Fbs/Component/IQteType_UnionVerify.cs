using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IQteType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IQteType_Union)typeId switch
		{
			IQteType_Union.IQteType => IQteTypeVerify.Verify(verifier, tablePos), 
			IQteType_Union.ISingleBtnQte => ISingleBtnQteVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
