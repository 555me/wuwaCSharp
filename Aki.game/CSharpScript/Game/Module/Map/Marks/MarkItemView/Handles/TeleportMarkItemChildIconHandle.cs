using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class TeleportMarkItemChildIconHandle : MarkItemChildIconHandle
{
	public TeleportMarkItemChildIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	protected override void OnUpdate()
	{
		TeleportMarkItem teleportMarkItem = Context.MarkItem as TeleportMarkItem;
		if (teleportMarkItem.IsDungeonEntrance)
		{
			bool isFogUnlock = teleportMarkItem.IsFogUnlock;
			if (!isFogUnlock)
			{
				teleportMarkItem.ChildIconPath = UiResourceConfig.Instance.GetResourcePath("SP_MarkRecommend");
			}
			SetVisible(!isFogUnlock);
		}
		else
		{
			base.OnUpdate();
		}
	}
}
