using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.AdventureGuide.Views;
using UnrealEngine;

public class NewSoundDetectTabItemDungeonItem : SyncGridProxyAbstract<NewSoundDetectTabItemData>
{
	private NewSoundDetectItem? TargetDungeonItem;

	protected override void OnStart()
	{
		TargetDungeonItem = new NewSoundDetectItem();
		TargetDungeonItem.CreateThenShowByActor(((UActorComponent)RootItem).GetOwner());
		TargetDungeonItem.SyncStart();
	}

	public override void Refresh(NewSoundDetectTabItemData data)
	{
		if (data.Dungeon != null)
		{
			TargetDungeonItem?.Refresh(data.Dungeon, isSelected: false, 0);
		}
	}
}
