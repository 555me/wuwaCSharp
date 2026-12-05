using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlMigrateUtil
{
	public static void MoveItemsToBenchDataOnly(List<DangoBrawlBackpackItemData> items)
	{
		DangoBrawlTouchController dangoBrawlTouchController = DangoBrawlModel.Instance?.GetTouchController();
		if (dangoBrawlTouchController == null)
		{
			return;
		}
		DangoBrawlBackpackData bagpackData = dangoBrawlTouchController.Data.BagpackData;
		DangoBrawlBenchData benchData = dangoBrawlTouchController.Data.BenchData;
		foreach (DangoBrawlBackpackItemData item in items)
		{
			DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(item.MyUid, item.MyConfigId);
			bagpackData.RemoveItemData(item.MyUid);
			benchData.AddItemDataToMap(serverData, null, item.MyRotation);
		}
	}

	public static void EmitBagToBenchForItems(List<DangoBrawlBackpackItemData> items)
	{
		foreach (DangoBrawlBackpackItemData item in items)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, item.MyUid);
		}
	}
}
