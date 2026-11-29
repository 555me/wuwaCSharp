using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsMatchItemBase : UiPanelBase
{
	protected GenericLayout<RacingBetsMatchTableDangoItem, IRacingBetsMatchTableDangoItemData>? DangoLayout;

	public UiBehaviorLevelSequence? UiLevelSequence;

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	public void PlayAnim()
	{
		UiLevelSequence?.PlaySequence("Start");
		DangoLayout?.PlayGridAnim();
	}
}
