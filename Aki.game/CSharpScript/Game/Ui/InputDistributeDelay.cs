namespace CSharpScript.Game.Ui;

public class InputDistributeDelay
{
	[StaticVariableRuleIgnore]
	public static readonly string[] delayInput = new string[1] { "通用交互" };

	private readonly Queue<double> InputPressTimeStampQueue;

	private readonly Queue<double> InputReleaseTimeStampQueue;

	public InputDistributeDelay()
	{
		InputPressTimeStampQueue = new Queue<double>(4);
		InputReleaseTimeStampQueue = new Queue<double>(4);
	}

	public void StartDelay(float delayTime, bool bPress)
	{
		if (bPress)
		{
			InputPressTimeStampQueue.Push(Time.Instance.Now + (double)delayTime);
		}
		else
		{
			InputReleaseTimeStampQueue.Push(Time.Instance.Now + (double)delayTime);
		}
	}

	public bool IsInputActive(bool bPress)
	{
		Queue<double> val = null;
		val = ((!bPress) ? InputReleaseTimeStampQueue : InputPressTimeStampQueue);
		double now = Time.Instance.Now;
		while (val.Size > 0)
		{
			if (now < val.Front)
			{
				val.Pop();
				return true;
			}
			val.Pop();
		}
		return false;
	}

	public bool CheckCondition(string actionName, bool bPress)
	{
		if (actionName == "通用交互")
		{
			if (!UiManager.Instance.IsViewCreating(EUiViewName.InteractionHintView))
			{
				return !UiManager.Instance.IsViewDestroying(EUiViewName.InteractionHintView);
			}
			return false;
		}
		return false;
	}
}
