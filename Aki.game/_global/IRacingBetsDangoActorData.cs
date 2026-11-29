public interface IRacingBetsDangoActorData
{
	EUiModelUseWay UiModelUseWay { get; set; }

	int DangoId { get; set; }

	int Odds { get; set; }

	string DangoPointCase { get; set; }

	string DangoCamera { get; set; }

	float DangoOffset { get; set; }

	bool IsAbuDango { get; set; }
}
