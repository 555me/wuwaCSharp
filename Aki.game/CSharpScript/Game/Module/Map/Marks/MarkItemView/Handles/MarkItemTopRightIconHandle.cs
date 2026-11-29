using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemTopRightIconHandle : MarkItemComponentHandle<MarkPanelBase>
{
	public MarkItemTopRightIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnInit()
	{
		Context.MarkItem.TopRightIconPath = UiResourceConfig.Instance.GetResourcePath("SP_ComIconFinish");
		Update();
		ApplyModified();
	}

	protected override void OnUpdate()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
		bool flag = MapModel.Instance.IsMarkDisable(markItem.MarkId, markItem.IsMarkDisabled());
		string markTopRightIconPath = MarkItemDataUtil.GetMarkTopRightIconPath(markItem.MarkId, markItem.MarkType, flag, !flag && markItem.IsGamePlayFinishWithReward);
		if (!string.IsNullOrEmpty(markTopRightIconPath))
		{
			SetVisible(active: true);
			markItem.TopRightIconPath = markTopRightIconPath;
			Context.SetSpriteByPathAction(markTopRightIconPath, Context.TopRightIconSprite, setSize: false);
		}
		else
		{
			SetVisible(active: false);
		}
	}

	protected override void OnSetVisible(bool active)
	{
		Context.MarkItem.ShowTopRightIcon = active;
	}

	public override void ResetVisibleState()
	{
		base.ResetVisibleState();
		MarkVisibleDirty();
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			bool visible = Visible;
			CleanVisibleDirty();
			((UUIItem)Context.TopRightIconSprite).SetUIActive(visible);
			EventSystem.Instance.Emit(EEventName.OnMarkTopRightIconUpdate);
		}
	}
}
