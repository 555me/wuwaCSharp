public class NpcRedDotFlowLogic
{
	private bool RedDotActive;

	private bool ManualControl;

	public bool GetRedDotActive()
	{
		if (!ManualControl)
		{
			CheckRedDotCondition();
		}
		return RedDotActive;
	}

	private void CheckRedDotCondition()
	{
		RedDotActive = false;
	}

	public void ManualControlRedDotActive(bool manualControl, bool redDotActive)
	{
		ManualControl = manualControl;
		if (ManualControl)
		{
			RedDotActive = redDotActive;
		}
		else
		{
			RedDotActive = false;
		}
	}

	public void Clear()
	{
		RedDotActive = false;
		ManualControl = false;
	}
}
