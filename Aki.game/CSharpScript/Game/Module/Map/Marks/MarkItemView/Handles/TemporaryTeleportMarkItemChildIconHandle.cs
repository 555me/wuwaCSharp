namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class TemporaryTeleportMarkItemChildIconHandle : MarkItemChildIconHandle
{
	public TemporaryTeleportMarkItemChildIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!Visible)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MarkTime");
			Context.MarkItem.ChildIconPath = resourcePath;
			SetVisible(active: true);
		}
	}
}
