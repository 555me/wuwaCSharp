using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class RailDataImpl : IRailData
{
	public int RailSplineEntityId { get; set; }

	public float? SlideSpeed { get; set; }

	public float? UpSpeed { get; set; }

	public float? DownSpeed { get; set; }

	public IExchangeSlideRailConfig[]? ExchangeRailConfigs { get; set; }

	public ISlopeSlidePerform? SlidePerformConfig { get; set; }

	public static RailDataImpl FromSlideRailComponent(SlideRailComponent comp)
	{
		return new RailDataImpl
		{
			RailSplineEntityId = comp.RailSplineEntityId,
			SlideSpeed = comp.SlideSpeed,
			UpSpeed = comp.UpSpeed,
			DownSpeed = comp.DownSpeed,
			ExchangeRailConfigs = comp.ExchangeRailConfigs?.ToArray(),
			SlidePerformConfig = null
		};
	}

	public static RailDataImpl FromSlidePerformComponent(SlidePerformComponent comp)
	{
		return new RailDataImpl
		{
			RailSplineEntityId = ((SlideRailComponent)comp).RailSplineEntityId,
			SlideSpeed = ((SlideRailComponent)comp).SlideSpeed,
			UpSpeed = ((SlideRailComponent)comp).UpSpeed,
			DownSpeed = ((SlideRailComponent)comp).DownSpeed,
			ExchangeRailConfigs = ((SlideRailComponent)comp).ExchangeRailConfigs?.ToArray(),
			SlidePerformConfig = comp.SlidePerformConfig
		};
	}
}
