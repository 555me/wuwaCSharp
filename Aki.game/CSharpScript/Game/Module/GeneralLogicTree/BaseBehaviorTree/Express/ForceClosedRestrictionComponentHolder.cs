using CSharpScript.Game.LevelGamePlay.OperationRestrict;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class ForceClosedRestrictionComponentHolder(Blackboard Blackboard)
{
	public bool IsRestricting { get; private set; }

	public void Init()
	{
		RefreshNode();
	}

	public void Destroy()
	{
		if (IsRestricting)
		{
			IsRestricting = false;
			RefreshMiniMap();
		}
	}

	public void RefreshNode()
	{
		RefreshNode(forceRefresh: false);
	}

	private void RefreshNode(bool forceRefresh)
	{
		bool flag = Blackboard.ContainTag(EBehaviorTreeTag.ForceClosedRestriction);
		if (forceRefresh || IsRestricting != flag)
		{
			IsRestricting = flag;
			RefreshMiniMap();
		}
	}

	public void OnSuspend()
	{
		RefreshNode(forceRefresh: true);
	}

	public void OnCancelSuspend()
	{
		RefreshNode(forceRefresh: true);
	}

	private void RefreshMiniMap()
	{
		OperationRestrictUtils.Instance.SetMiniMapEnable(!IsRestricting);
	}
}
