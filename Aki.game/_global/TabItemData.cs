using System;

internal class TabItemData
{
	public FragmentMemoryCollectData? FragmentCollectData;

	public Action<int> TabCallBack = (int value) =>
	{
	};

	public Func<int> GetCurrentSelectTabIndex = () => 0;

	public bool NeedSwitchAnimation;
}
