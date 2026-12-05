public class MapTravelTabItem : MapTravelTabItemBase
{
	private class ETabComponents
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int SpriteDone = 2;

		public const int SpriteLock = 3;

		public const int RedDot = 4;

		public const int ItemNew = 5;
	}

	public void RefreshByData(SoarChallengePlayData data)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameTextId);
		GetItem(2).SetUIActive(data.IsFinished);
		GetItem(3).SetUIActive(!data.IsUnlock);
		GetItem(4).SetUIActive(data.HasRedDot);
		GetItem(5).SetUIActive(data.IsUnlock && data.IsNew && !data.HasRedDot);
	}

	public void SetItemNewVisible(bool bVisible)
	{
		GetItem(5).SetUIActive(bVisible);
	}
}
