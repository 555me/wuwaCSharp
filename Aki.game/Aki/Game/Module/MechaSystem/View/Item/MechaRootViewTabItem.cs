namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaRootViewTabItem : CommonTabItem
{
	public override void BindRedDot(ERedDotName redDotName, int? uId = 0)
	{
		UnBindRedDot();
		RedDotUid = uId;
		base.BindRedDot(redDotName, uId);
	}

	public override void UnBindRedDot()
	{
		UnBindGivenUid(RedDotUid);
		RedDotUid = null;
	}
}
