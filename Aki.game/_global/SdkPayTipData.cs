public class SdkPayTipData
{
	public string PayStateSpritePath = "";

	public string PayResultTextId = "";

	public string PayContentTextId = "";

	public int CountDownTime;

	public string CountDownTextId = "";

	public static SdkPayTipData Create(string payStateSpritePath, string payResultTextId, string payContentTextId, int countDownTime, string countDownTextId)
	{
		return new SdkPayTipData
		{
			PayStateSpritePath = payStateSpritePath,
			PayResultTextId = payResultTextId,
			PayContentTextId = payContentTextId,
			CountDownTime = countDownTime,
			CountDownTextId = countDownTextId
		};
	}
}
