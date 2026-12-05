using System.Collections.Generic;

public class PhantomManagerApplySettingDetailInfo : IPhantomManagerApplySettingDetailInfo
{
	public List<PhantomItemData> DiscardList { get; set; } = new List<PhantomItemData>();

	public List<PhantomItemData> LockList { get; set; } = new List<PhantomItemData>();
}
