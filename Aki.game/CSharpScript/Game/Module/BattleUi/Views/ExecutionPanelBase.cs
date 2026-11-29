using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ExecutionPanelBase : UiPanelBase
{
	public int ExecutionUiType;

	public virtual void Init(UUIItem parentItem)
	{
	}

	public virtual void ShowByEntity(int entityId, ECustomOptionType? optionType)
	{
	}

	public virtual void HideByEntity(int entityId)
	{
	}

	public virtual UUIItem? GetExecutionItem()
	{
		return null;
	}

	public virtual void Tick(float delta)
	{
	}
}
