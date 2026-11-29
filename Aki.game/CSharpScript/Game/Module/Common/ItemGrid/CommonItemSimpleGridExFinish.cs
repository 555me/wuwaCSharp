using UnrealEngine;

namespace CSharpScript.Game.Module.Common.ItemGrid;

public class CommonItemSimpleGridExFinish : CommonItemSimpleGrid
{
	private enum EChildComponentType
	{
		FinishedItem = 5
	}

	public CommonItemSimpleGridExFinish(AActor commonItemActor)
	{
		if (commonItemActor == null)
		{
			CreateThenShowByActor(commonItemActor);
		}
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((5, typeof(UUIItem)));
	}

	public void SetReceived(bool received)
	{
		GetItem(5).SetUIActive(received);
	}
}
