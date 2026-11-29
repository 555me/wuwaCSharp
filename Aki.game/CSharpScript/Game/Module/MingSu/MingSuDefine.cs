namespace CSharpScript.Game.Module.MingSu;

public static class MingSuDefine
{
	public enum EMingSuShowState
	{
		Done,
		OnGoing,
		NoStart,
		Finish
	}

	public enum EDragonPoolStatus
	{
		UnActive,
		OnGoing,
		Finish
	}

	public enum EDarkCoastDeliveryLevelDataState
	{
		Lock = 0,
		UnLock = 1,
		Passed = 3,
		Received = 4
	}

	public const int EXP_BAR_ANIMATION_TIME = 1200;

	public const int MING_SU_ITEM_CONFIG_ID = 40040001;

	public const int MING_SU_POOL_CONFIG_ID = 1;

	public const int CHENG_XIAO_SHAN_POOL_CONFIG_ID = 2;

	public const int DARK_COAST_POOL_CONFIG_ID = 3;

	public const int PUPU_VILLAGE_POOL_CONFIG_ID = 4;

	public const int PUPU_VILLAGE_QIQIU_POOL_CONFIG_ID = 5;

	public const int LAHAILUOSHENGXIA_POOL_CONFIG_ID = 6;

	public const int RILINGCOLLECT_POOL_CONFIG_ID = 7;

	public const int MENGZHOU_POOL_CONFIG_ID = 8;

	public const int PLOTPARAM_NUM = 3;

	public const int DARK_COAST_HELP_ID = 113;
}
