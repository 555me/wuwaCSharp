using System.Text.Json.Serialization;
using AkiClient.Game.Aki.UI.Module.Loading.View;

public class BackToGameData
{
	public EBackToGameType BackToGameType;

	public float Progress;

	[JsonIgnore]
	public WBP_UILoading_C? LoadingWidget;

	public string? LoadingTexturePath;

	public string? LoadingTitle;

	public string? LoadingTips;

	public BackToGameLoginData? BackToGameLoginData;
}
