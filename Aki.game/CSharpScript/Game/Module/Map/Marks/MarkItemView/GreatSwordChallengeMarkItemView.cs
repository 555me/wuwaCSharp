using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class GreatSwordChallengeMarkItemView : ConfigMarkItemView
{
	private readonly GreatSwordChallengeMarkItem? GreatSwordChallengeMarkItem;

	public GreatSwordChallengeMarkItemView(GreatSwordChallengeMarkItem holder)
		: base(holder)
	{
		GreatSwordChallengeMarkItem = holder;
	}

	protected override void OnViewRefresh()
	{
		GreatSwordChallengeMarkItem.UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}

	public override void RegisterEvents()
	{
	}

	public override void UnRegisterEvents()
	{
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		GreatSwordChallengeMarkItem.UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}
}
