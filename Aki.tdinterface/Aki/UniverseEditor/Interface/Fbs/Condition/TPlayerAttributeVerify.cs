using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TPlayerAttributeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPlayerAttribute)typeId switch
		{
			TPlayerAttribute.IHealthAttribute => IHealthAttributeVerify.Verify(verifier, tablePos), 
			TPlayerAttribute.IStabilityPointAttribute => IStabilityPointAttributeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
