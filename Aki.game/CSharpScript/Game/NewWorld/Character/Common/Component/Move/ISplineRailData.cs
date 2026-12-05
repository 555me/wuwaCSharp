using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface ISplineRailData : IRailParam
{
	int DefaultNextRailId { get; set; }

	ETriggerKey DefaultTriggerKey { get; set; }

	int RailId { get; set; }
}
