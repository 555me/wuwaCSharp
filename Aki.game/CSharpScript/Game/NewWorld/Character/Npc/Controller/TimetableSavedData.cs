namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

public class TimetableSavedData
{
	public TimetableConfigData? TimetableConfig;

	public BehaviorTreeSavedData BehaviorTreeData = new BehaviorTreeSavedData();

	public PatrolSavedData? PatrolData;

	public string SavedSelectedBTPath = "";

	public TimetableSavedData(TimetableConfigData config)
	{
		TimetableConfig = config;
	}

	public TimetableSavedData DeepCopy()
	{
		return new TimetableSavedData(TimetableConfig)
		{
			BehaviorTreeData = BehaviorTreeData.DeepCopy(),
			PatrolData = PatrolData?.DeepCopy(),
			SavedSelectedBTPath = SavedSelectedBTPath
		};
	}

	public bool IsValid()
	{
		if (TimetableConfig == null)
		{
			return false;
		}
		if (SavedSelectedBTPath != BehaviorTreeData.Path)
		{
			return false;
		}
		if (!BehaviorTreeData.IsValid())
		{
			PatrolSavedData? patrolData = PatrolData;
			if (patrolData == null || !patrolData.IsValid())
			{
				return false;
			}
		}
		return true;
	}
}
