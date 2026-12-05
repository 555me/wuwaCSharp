using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface IRailData
{
	int RailSplineEntityId { get; set; }

	float? SlideSpeed { get; set; }

	float? UpSpeed { get; set; }

	float? DownSpeed { get; set; }

	IExchangeSlideRailConfig[]? ExchangeRailConfigs { get; set; }

	ISlopeSlidePerform? SlidePerformConfig { get; set; }
}
