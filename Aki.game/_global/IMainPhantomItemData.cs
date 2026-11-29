using System;

public interface IMainPhantomItemData
{
	MainPhantomRecommendInfo Info { get; set; }

	VisionMainSelectPhantomData? CurrentSelectMainPhantom { get; set; }

	Action<IMainPhantomItemData> OnMainPhantomCallBack { get; set; }
}
