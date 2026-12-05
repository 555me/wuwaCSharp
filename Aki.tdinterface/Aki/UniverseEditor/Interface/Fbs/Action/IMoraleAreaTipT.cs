namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoraleAreaTipT
{
	public ECommonTipType Type { get; set; }

	public string TidAreaNameText { get; set; }

	public string TidRecommendText { get; set; }

	public EMoraleAreaType AreaType { get; set; }

	public EMoraleUiType UiType { get; set; }

	public byte NullMask { get; set; }

	public IMoraleAreaTipT()
	{
		Type = ECommonTipType.ChallengeCondition;
		TidAreaNameText = null;
		TidRecommendText = null;
		AreaType = EMoraleAreaType.MoraleArea1;
		UiType = EMoraleUiType.MoraleUi24;
		NullMask = 0;
	}
}
