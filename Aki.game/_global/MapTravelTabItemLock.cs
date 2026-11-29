public class MapTravelTabItemLock : MapTravelTabItemBase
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

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(false);
	}

	public void RefreshByData(SoarChallengePlayData data)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameTextId);
	}
}
