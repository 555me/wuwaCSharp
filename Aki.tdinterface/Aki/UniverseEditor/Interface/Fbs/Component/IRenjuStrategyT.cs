using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenjuStrategyT
{
	public EAiGearStrategy Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public int Chessboard { get; set; }

	public string CommonConfig { get; set; }

	public byte NullMask { get; set; }

	public IRenjuStrategyT()
	{
		Type = EAiGearStrategy.RenjuStrategy;
		Condition = null;
		Chessboard = 0;
		CommonConfig = null;
		NullMask = 0;
	}
}
