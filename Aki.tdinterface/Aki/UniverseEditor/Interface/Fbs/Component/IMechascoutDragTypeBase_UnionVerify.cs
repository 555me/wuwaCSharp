using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMechascoutDragTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMechascoutDragTypeBase_Union)typeId switch
		{
			IMechascoutDragTypeBase_Union.IMechascoutDragTypeBase => IMechascoutDragTypeBaseVerify.Verify(verifier, tablePos), 
			IMechascoutDragTypeBase_Union.IMechascoutDragInstant => IMechascoutDragInstantVerify.Verify(verifier, tablePos), 
			IMechascoutDragTypeBase_Union.IMechascoutDragLongPress => IMechascoutDragLongPressVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
