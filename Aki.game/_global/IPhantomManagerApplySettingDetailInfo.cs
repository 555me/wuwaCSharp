using System.Collections.Generic;

public interface IPhantomManagerApplySettingDetailInfo
{
	List<PhantomItemData> DiscardList { get; set; }

	List<PhantomItemData> LockList { get; set; }
}
