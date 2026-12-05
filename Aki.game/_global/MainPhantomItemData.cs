using System;

public class MainPhantomItemData : IMainPhantomItemData
{
	public MainPhantomRecommendInfo Info { get; set; }

	public VisionMainSelectPhantomData? CurrentSelectMainPhantom { get; set; }

	public Action<IMainPhantomItemData> OnMainPhantomCallBack { get; set; }
}
