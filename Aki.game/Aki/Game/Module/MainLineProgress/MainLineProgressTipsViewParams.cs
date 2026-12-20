using CSharpScript.Game.Ui;

namespace Aki.Game.Module.MainLineProgress;

public class MainLineProgressTipsViewParams : IViewOpenParamMultipleView
{
	public int ChapterId { get; init; }

	public int RegionId { get; init; }

	public string SummaryIcon { get; init; } = string.Empty;

	public string SummaryDesc { get; init; } = string.Empty;

	public float DurationMs { get; init; }

	public bool IsMultipleView { get; set; } = true;
}
