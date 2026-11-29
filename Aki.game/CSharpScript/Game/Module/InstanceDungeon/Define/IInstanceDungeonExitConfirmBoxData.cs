namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public interface IInstanceDungeonExitConfirmBoxData
{
	EInstanceDungeonExitConfirmBoxParseRule ParseRuleType { get; set; }

	int? UnfinishedBoxId { get; set; }

	int? FinishBoxId { get; set; }

	int? UnfinishedTelBoxId { get; set; }

	int? FinishTelBoxId { get; set; }
}
