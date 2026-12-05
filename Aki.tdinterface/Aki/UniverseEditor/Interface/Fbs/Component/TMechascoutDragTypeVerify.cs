using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TMechascoutDragTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMechascoutDragType)typeId switch
		{
			TMechascoutDragType.IMechascoutDragInstant => IMechascoutDragInstantVerify.Verify(verifier, tablePos), 
			TMechascoutDragType.IMechascoutDragLongPress => IMechascoutDragLongPressVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
