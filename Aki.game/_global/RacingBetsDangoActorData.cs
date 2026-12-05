public class RacingBetsDangoActorData : IRacingBetsDangoActorData
{
	public EUiModelUseWay UiModelUseWay { get; set; }

	public int DangoId { get; set; }

	public int Odds { get; set; }

	public string DangoPointCase { get; set; }

	public string DangoCamera { get; set; }

	public float DangoOffset { get; set; }

	public bool IsAbuDango { get; set; }
}
