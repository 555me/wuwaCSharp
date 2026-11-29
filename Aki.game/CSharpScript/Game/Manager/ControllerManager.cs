using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Manager;

public class ControllerManager : ControllerManagerBase
{
	[StaticVariableRuleIgnore]
	public static readonly ControllerManager Instance = new ControllerManager();

	public override bool Init()
	{
		bool result = base.Init();
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		return result;
	}

	public override bool Clear()
	{
		bool result = base.Clear();
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		return result;
	}

	private void OnBattleStateChanged(bool isInFight)
	{
		IsInFight = isInFight;
	}
}
