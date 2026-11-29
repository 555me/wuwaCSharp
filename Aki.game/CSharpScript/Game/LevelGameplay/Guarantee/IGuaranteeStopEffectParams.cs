namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public interface IGuaranteeStopEffectParams
{
	int? EffectId { get; set; }

	int? ScreenEffectHandle { get; set; }

	string? Mp4Name { get; set; }
}
