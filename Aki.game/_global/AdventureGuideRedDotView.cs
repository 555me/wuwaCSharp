using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdventureGuideRedDotView : UiPanelBase
{
	private ERedDotName Type;

	public AdventureGuideRedDotView(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	public void EnableRedDot(ERedDotName type)
	{
		UUIItem rootItem = GetRootItem();
		RedDotController.Instance.BindRedDot(type, rootItem);
		Type = type;
	}

	protected override void OnBeforeDestroy()
	{
		DisableRedDot(Type);
	}

	public void DisableRedDot(ERedDotName type)
	{
		RedDotController.Instance.UnBindRedDot(type);
	}
}
