using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TopBuffItem : UiPanelBase
{
	protected int InnerVisibleState = 1;

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	public override void SetActive(bool visibility)
	{
		if (GetVisible() != visibility)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "不要直接调用SetActive, 请调用SetVisible", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			base.SetActive(visibility);
		}
	}

	public void SetVisible(int visibleReason, bool bVisible)
	{
		bool visible = GetVisible();
		SetVisibleInner(visibleReason, bVisible);
		bool visible2 = GetVisible();
		if (visible != visible2)
		{
			SetActive(visible2);
		}
	}

	private void SetVisibleInner(int visibleReason, bool bVisible)
	{
		InnerVisibleState = VisibleStateUtil.SetVisible(InnerVisibleState, bVisible, visibleReason);
	}

	public bool GetVisible()
	{
		return InnerVisibleState == 0;
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}

	protected void SetTweenTimeScale(int componentType, float timeScale)
	{
		TweenAnimPlayer?.SetTweenTimeScale(componentType, timeScale);
	}
}
