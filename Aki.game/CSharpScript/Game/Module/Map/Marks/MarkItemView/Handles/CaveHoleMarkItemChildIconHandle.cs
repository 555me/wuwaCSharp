using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class CaveHoleMarkItemChildIconHandle : MarkItemChildIconHandle
{
	public CaveHoleMarkItemChildIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnUpdate()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
		if (markItem.IsMultiMap())
		{
			bool isSelectThisFloor = markItem.IsSelectThisFloor;
			bool flag = markItem.LocateInGround() & isSelectThisFloor;
			SetVisible(!flag);
			markItem.ChildIconPath = UiResourceConfig.Instance.GetResourcePath(isSelectThisFloor ? "SP_MarkMultiMapSelect" : "SP_MarkMultiMap");
		}
		else
		{
			SetVisible(active: false);
		}
	}
}
