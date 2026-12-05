using System;
using System.Collections.Generic;
using UnrealEngine;

public class CombatScriptHelperBase
{
	protected readonly List<CombatScriptSet> CombatScripts = new List<CombatScriptSet>();

	protected readonly List<string> CombatScriptNames = new List<string>();

	protected readonly TArray<string> UeCombatScriptNames = new TArray<string>();

	protected bool IsInit;

	public TArray<string> CombatScriptIndexes
	{
		get
		{
			Init();
			return UeCombatScriptNames;
		}
	}

	public void Init()
	{
		if (IsInit)
		{
			return;
		}
		Clear();
		OnInit();
		foreach (CombatScriptSet combatScript in CombatScripts)
		{
			foreach (CombatScriptUnit combatScriptUnit in combatScript.CombatScriptUnits)
			{
				CombatScriptNames.Add(combatScriptUnit.Cmd);
				UeCombatScriptNames.Add(combatScriptUnit.Cmd);
			}
		}
		IsInit = true;
	}

	private void Clear()
	{
		CombatScripts.Clear();
		CombatScriptNames.Clear();
		UeCombatScriptNames.Empty(true);
	}

	public virtual void OnInit()
	{
	}

	public string FilterCmd(string cmd)
	{
		string text = cmd;
		foreach (CombatScriptSet combatScript in CombatScripts)
		{
			if (cmd == combatScript.GetType().Name)
			{
				return combatScript.OnFilterCmd();
			}
			foreach (CombatScriptUnit combatScriptUnit in combatScript.CombatScriptUnits)
			{
				int num = text.IndexOf(combatScriptUnit.Cmd, StringComparison.Ordinal);
				if (num >= 0)
				{
					text = text.Remove(num, combatScriptUnit.Cmd.Length).Insert(num, combatScriptUnit.Body);
				}
			}
		}
		return text;
	}

	public CombatScriptSet? GetCombatScriptBaseByName(string name)
	{
		foreach (CombatScriptSet combatScript in CombatScripts)
		{
			if (combatScript.GetType().Name == name)
			{
				return combatScript;
			}
		}
		return null;
	}
}
