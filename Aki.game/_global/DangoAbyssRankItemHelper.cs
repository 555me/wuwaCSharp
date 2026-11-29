public static class DangoAbyssRankItemHelper
{
	private const string FIRSTPLAYER_ICON = "FormationOnline1PIcon";

	private const string SECONDPLAYER_ICON = "FormationOnline2PIcon";

	private const string THIRDPLAYER_ICON = "FormationOnline3PIcon";

	public static string GetPosTexture(int index)
	{
		return index switch
		{
			0 => "FormationOnline1PIcon", 
			1 => "FormationOnline2PIcon", 
			_ => "FormationOnline3PIcon", 
		};
	}
}
