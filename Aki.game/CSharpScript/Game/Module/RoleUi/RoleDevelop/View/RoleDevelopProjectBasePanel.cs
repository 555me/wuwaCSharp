using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public abstract class RoleDevelopProjectBasePanel : UiPanelBase
{
	protected RoleDevelopData? Data;

	public UiBehaviorLevelSequence? UiViewSequence;

	private bool PendingForceRefresh;

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	public void RefreshView(RoleDevelopData data, bool forceRefresh = false, bool isActive = true)
	{
		Data = data;
		OnDataChanged();
		bool flag = forceRefresh || PendingForceRefresh;
		if (!isActive)
		{
			PendingForceRefresh = flag;
			return;
		}
		PendingForceRefresh = false;
		OnRefreshView(flag);
	}

	protected abstract void OnRefreshView(bool forceRefresh);

	protected virtual void OnDataChanged()
	{
	}

	public virtual void OnCommonItemCountAnyChange(int configId)
	{
	}

	public void PlaySequenceByName(string sequenceName, bool blockClick = false)
	{
		UiViewSequence?.PlayOrReplaySequenceByName(sequenceName, blockClick);
	}

	public void StopSequenceByName(string sequenceName, bool needEvent = false, bool toLastFrame = false)
	{
		UiViewSequence?.StopSequenceByKey(sequenceName, needEvent, toLastFrame);
	}
}
