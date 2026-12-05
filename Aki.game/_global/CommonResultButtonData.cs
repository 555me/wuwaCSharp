using System;

public class CommonResultButtonData
{
	private Action<int, CommonResultButton> ButtonTimerCallBack = (int hasRunTime, CommonResultButton button) =>
	{
	};

	private Action ButtonClickCallBack = () =>
	{
	};

	private Action<CommonResultButton> ButtonRefreshCallBack = (CommonResultButton button) =>
	{
	};

	public Action<int, CommonResultButton> GetButtonTimerCallBack()
	{
		return ButtonTimerCallBack;
	}

	public Action GetButtonClickCallBack()
	{
		return ButtonClickCallBack;
	}

	public Action<CommonResultButton> GetButtonRefreshCallBack()
	{
		return ButtonRefreshCallBack;
	}

	public void SetTimerCallBack(Action<int, CommonResultButton> call)
	{
		ButtonTimerCallBack = call;
	}

	public void SetClickCallBack(Action call)
	{
		ButtonClickCallBack = call;
	}

	public void SetRefreshCallBack(Action<CommonResultButton> call)
	{
		ButtonRefreshCallBack = call;
	}
}
