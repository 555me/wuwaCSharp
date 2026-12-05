using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTeleControlDestroyConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTeleControlDestroyCondition)typeId switch
		{
			TTeleControlDestroyCondition.ICreateBulletDestroyCondition => ICreateBulletDestroyConditionVerify.Verify(verifier, tablePos), 
			TTeleControlDestroyCondition.ILetGoDestroyCondition => ILetGoDestroyConditionVerify.Verify(verifier, tablePos), 
			TTeleControlDestroyCondition.IThrowDestroyCondition => IThrowDestroyConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
