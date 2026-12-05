using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITeleControlDestroyCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleControlDestroyCondition_Union)typeId switch
		{
			ITeleControlDestroyCondition_Union.ITeleControlDestroyCondition => ITeleControlDestroyConditionVerify.Verify(verifier, tablePos), 
			ITeleControlDestroyCondition_Union.ILetGoDestroyCondition => ILetGoDestroyConditionVerify.Verify(verifier, tablePos), 
			ITeleControlDestroyCondition_Union.ICreateBulletDestroyCondition => ICreateBulletDestroyConditionVerify.Verify(verifier, tablePos), 
			ITeleControlDestroyCondition_Union.IThrowDestroyCondition => IThrowDestroyConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
