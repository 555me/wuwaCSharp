using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAkEventTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAkEventType)typeId switch
		{
			TAkEventType.IBoxAkEvent => IBoxAkEventVerify.Verify(verifier, tablePos), 
			TAkEventType.IDefaultAkEvent => IDefaultAkEventVerify.Verify(verifier, tablePos), 
			TAkEventType.IPointAkEvent => IPointAkEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
