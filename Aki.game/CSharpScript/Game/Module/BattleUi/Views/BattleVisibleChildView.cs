using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleVisibleChildView : BattleChildView
{
	protected BattleUiChildViewData? ChildViewData;

	protected EBattleUiChild ChildType;

	protected bool BaseVisible;

	protected bool IsEnable;

	protected int InnerVisibleState;

	protected void InitChildType(EBattleUiChild childType = EBattleUiChild.Common)
	{
		ChildType = childType;
		if (ChildType == EBattleUiChild.Ignore)
		{
			BaseVisible = true;
			InnerVisibleState = 1;
			return;
		}
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		BaseVisible = ChildViewData.GetChildVisible(childType);
		InnerVisibleState = 1;
		ChildViewData.AddCallback(childType, OnBattleUiChildVisibleChanged);
	}

	public virtual void ShowBattleVisibleChildView(bool checkVisible = false)
	{
		IsEnable = true;
		SetVisibleInner(0, bVisible: true);
		bool visible = GetVisible();
		if (visible || !checkVisible)
		{
			SetActive(visible);
		}
		if (visible)
		{
			OnShowBattleChildView();
		}
	}

	public virtual void HideBattleVisibleChildView()
	{
		IsEnable = false;
		bool visible = GetVisible();
		SetVisibleInner(0, bVisible: false);
		SetActive(GetVisible());
		if (visible)
		{
			OnHideBattleChildView();
		}
	}

	public override void Reset()
	{
		SetVisibleInner(0, bVisible: false);
		if (ChildViewData != null)
		{
			ChildViewData.RemoveCallback(ChildType, OnBattleUiChildVisibleChanged);
			ChildViewData = null;
		}
		base.Reset();
	}

	public void ClearChildViewData()
	{
		if (ChildViewData != null)
		{
			ChildViewData.RemoveCallback(ChildType, OnBattleUiChildVisibleChanged);
			ChildViewData = null;
		}
	}

	public override void SetActive(bool visibility)
	{
		if (GetVisible() != visibility)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "战斗子界面不要直接调用SetActive, 请调用SetVisible", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			base.SetActive(visibility);
		}
	}

	private void OnBattleUiChildVisibleChanged()
	{
		NotifyVisibleChanged();
	}

	private void NotifyVisibleChanged()
	{
		if (ChildViewData != null)
		{
			bool visible = GetVisible();
			BaseVisible = ChildViewData.GetChildVisible(ChildType);
			CheckVisibleChange(visible);
		}
	}

	public void SetVisible(int visibleReason, bool bVisible)
	{
		bool visible = GetVisible();
		SetVisibleInner(visibleReason, bVisible);
		CheckVisibleChange(visible);
	}

	private void CheckVisibleChange(bool oldVisible)
	{
		if (!IsEnable)
		{
			return;
		}
		bool visible = GetVisible();
		if (oldVisible != visible)
		{
			SetActive(visible);
			if (visible)
			{
				OnShowBattleChildView();
			}
			else
			{
				OnHideBattleChildView();
			}
		}
	}

	private void SetVisibleInner(int visibleReason, bool bVisible)
	{
		InnerVisibleState = VisibleStateUtil.SetVisible(InnerVisibleState, bVisible, visibleReason);
	}

	public bool GetVisible()
	{
		if (BaseVisible)
		{
			return InnerVisibleState == 0;
		}
		return false;
	}

	protected override void OnShowBattleChildView()
	{
	}

	protected override void OnHideBattleChildView()
	{
	}
}
