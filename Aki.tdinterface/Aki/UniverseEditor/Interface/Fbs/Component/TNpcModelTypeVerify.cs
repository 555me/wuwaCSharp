using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNpcModelTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcModelType)typeId switch
		{
			TNpcModelType.ICombineDaNpcModel => ICombineDaNpcModelVerify.Verify(verifier, tablePos), 
			TNpcModelType.IDaNpcModel => IDaNpcModelVerify.Verify(verifier, tablePos), 
			TNpcModelType.IMeshNpcModel => IMeshNpcModelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
