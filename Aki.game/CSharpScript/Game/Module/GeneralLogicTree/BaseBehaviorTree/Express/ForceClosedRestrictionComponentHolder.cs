using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class ForceClosedRestrictionComponentHolder(Blackboard Blackboard)
{
	public bool IsRestricting { get; private set; }

	public void Init()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.WorldMapView, CanOpenMap, "ForceClosedRestrictionComponentHolder.CanOpenMap");
		RefreshNode();
	}

	public void Destroy()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.WorldMapView, CanOpenMap);
		IsRestricting = false;
	}

	public void RefreshNode()
	{
		IsRestricting = Blackboard.ContainTag(EBehaviorTreeTag.ForceClosedRestriction) && !Blackboard.IsSuspend();
	}

	public void OnSuspend()
	{
		if (Blackboard.ContainTag(EBehaviorTreeTag.ForceClosedRestriction))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TreeIncId", Blackboard.TreeIncId);
			buffer[1] = ("TreeConfigId", Blackboard.TreeConfigId);
			instance.Warn((ELogModule)157, (ELogAuthor)120, "强封闭模式下不允许挂起行为树,已执行保底操作", (ReadOnlySpan<(string, object)>)buffer);
		}
		RefreshNode();
	}

	public void OnCancelSuspend()
	{
		RefreshNode();
	}

	private bool CanOpenMap(EUiViewName viewName, object param)
	{
		if (!IsRestricting)
		{
			return true;
		}
		if (IsTreeMapDifferentFromPlayer())
		{
			return true;
		}
		ScrollingTipsController.Instance.ShowTipsById("UnableSystem");
		return false;
	}

	private bool IsTreeMapDifferentFromPlayer()
	{
		int valueOrDefault = InstanceDungeonConfig.Instance.GetInstanceMapConfigId(Blackboard.DungeonId).GetValueOrDefault();
		int mapId = GameModeModel.Instance.MapId;
		if (valueOrDefault == 0 || mapId == 0)
		{
			return false;
		}
		return valueOrDefault != mapId;
	}
}
