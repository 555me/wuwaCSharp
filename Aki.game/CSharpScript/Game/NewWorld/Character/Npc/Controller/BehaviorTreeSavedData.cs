using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

public class BehaviorTreeSavedData
{
	public string Path = "";

	public FBtSaveLoadRecord? BtRecord;

	private int UsableIndex;

	public FBtSaveLoadRecordItem? GetNextRecord()
	{
		if (!IsValid())
		{
			return null;
		}
		return BtRecord.Items.Get(UsableIndex);
	}

	public FBtSaveLoadRecordItem? ConsumeRecord()
	{
		if (!IsValid())
		{
			return null;
		}
		return BtRecord.Items.Get(UsableIndex++);
	}

	public bool IsValid()
	{
		FBtSaveLoadRecord? btRecord = BtRecord;
		int num = ((btRecord != null) ? btRecord.Items.Num() : 0);
		if (Path != "" && num != 0)
		{
			return UsableIndex < num;
		}
		return false;
	}

	public BehaviorTreeSavedData DeepCopy()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		BehaviorTreeSavedData behaviorTreeSavedData = new BehaviorTreeSavedData();
		behaviorTreeSavedData.Path = Path;
		behaviorTreeSavedData.UsableIndex = UsableIndex;
		if ((UnrealScriptStructProxy)(object)BtRecord != (UnrealScriptStructProxy)null)
		{
			behaviorTreeSavedData.BtRecord = new FBtSaveLoadRecord();
			int num = BtRecord.Items.Num();
			for (int i = 0; i < num; i++)
			{
				FBtSaveLoadRecordItem val = new FBtSaveLoadRecordItem();
				FBtSaveLoadRecordItem val2 = BtRecord.Items.Get(i);
				val.RunBehaviorNodeId = val2.RunBehaviorNodeId;
				int num2 = val2.SavedNodeMap.Num();
				for (int j = 0; j < num2; j++)
				{
					int key = val2.SavedNodeMap.GetKey(j);
					int num3 = val2.SavedNodeMap.Get(key);
					val.SavedNodeMap.Add(key, num3);
				}
				behaviorTreeSavedData.BtRecord.Items.Add(val);
			}
		}
		return behaviorTreeSavedData;
	}
}
