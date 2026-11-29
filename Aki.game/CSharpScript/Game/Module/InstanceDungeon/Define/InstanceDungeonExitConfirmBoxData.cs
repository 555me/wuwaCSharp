namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonExitConfirmBoxData : IInstanceDungeonExitConfirmBoxData
{
	public EInstanceDungeonExitConfirmBoxParseRule ParseRuleType { get; set; }

	public int? UnfinishedBoxId { get; set; }

	public int? FinishBoxId { get; set; }

	public int? UnfinishedTelBoxId { get; set; }

	public int? FinishTelBoxId { get; set; }
}
