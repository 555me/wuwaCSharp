using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDangoBrawlItemZone
{
	DangoBrawlViewItemBase? DetachPanel(int uid);

	void AcceptPanel(DangoBrawlViewItemBase panel, DangoBrawlItemBase itemData, bool playEnterSeq = true);

	bool TryRefreshPanel(int uid);

	void FallbackAddItemPanel(int uid, bool playEnterSeq = true);

	void RemoveItemPanel(int uid);

	void CollectPanelUids(List<int> result);
}
