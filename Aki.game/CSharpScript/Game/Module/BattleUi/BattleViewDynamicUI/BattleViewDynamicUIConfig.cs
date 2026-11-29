using System;

namespace CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;

public class BattleViewDynamicUIConfig
{
	public string ResourceId = string.Empty;

	public EBattleViewChildType ChildType;

	public Type UiClass;

	public Func<BattleViewDynamicUiBase> CreateUi;
}
