using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TSaveConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSaveConfig)typeId switch
		{
			TSaveConfig.ISaveNew => ISaveNewVerify.Verify(verifier, tablePos), 
			TSaveConfig.ISavePoint => ISavePointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
