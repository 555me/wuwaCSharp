using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public abstract class TotalTopUpPreviewSubViewBase : TotalTopUpPreviewSubView
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnStart()
	{
		UUIItem rootItem = RootItem;
		LevelSequencePlayer = new LevelSequencePlayer(rootItem);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}
}
