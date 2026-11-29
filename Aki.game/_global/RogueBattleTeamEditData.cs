using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class RogueBattleTeamEditData : UiPopViewData
{
	public int FormationIndex;

	public Func<List<int>, UniTask>? OnTeamEditConfirm;

	public RogueBattleTeamEditData(int formationIndex, Func<List<int>, UniTask>? onTeamEditConfirm)
	{
		FormationIndex = formationIndex;
		OnTeamEditConfirm = onTeamEditConfirm;
	}
}
