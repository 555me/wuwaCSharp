internal class SurvivorsChooseData : ISurvivorsChooseData
{
	public ESurvivorsObtainMode ObtainMode { get; }

	public SurvivorsChooseData(ESurvivorsObtainMode obtainMode)
	{
		ObtainMode = obtainMode;
	}
}
