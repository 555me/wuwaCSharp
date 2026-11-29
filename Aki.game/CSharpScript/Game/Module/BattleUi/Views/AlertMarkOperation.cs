namespace CSharpScript.Game.Module.BattleUi.Views;

public readonly record struct AlertMarkOperation(EAlertMarkOperationType Type, EAlertnessType AlertnessType) : IAlertMarkOperation;
