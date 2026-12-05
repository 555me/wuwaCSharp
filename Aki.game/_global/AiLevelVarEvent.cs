using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class AiLevelVarEvent
{
	private readonly List<EntityVarEventPair> EntityVarEventPairs = new List<EntityVarEventPair>();

	private readonly List<TreeVarEventPair> TreeVarEventPairs = new List<TreeVarEventPair>();

	private readonly List<PlayerVarEventPair> PlayerVarEventPairs = new List<PlayerVarEventPair>();

	public void AddLevelVarEvent(SAiLevelVar levelVar, UKuroBooleanEventBinder boolEventBinder)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		switch (TEnumAsByte<EAiLevelVarSource>.op_Implicit(levelVar.VarSource))
		{
		case EAiLevelVarSource.SelfEntity:
		case EAiLevelVarSource.OtherEntity:
		{
			EntityVarEventPair entityVarEventPair = new EntityVarEventPair();
			if (entityVarEventPair.Init(levelVar, boolEventBinder))
			{
				EntityVarEventPairs.Add(entityVarEventPair);
			}
			break;
		}
		case EAiLevelVarSource.Quest:
		case EAiLevelVarSource.LevelPlay:
		{
			TreeVarEventPair treeVarEventPair = new TreeVarEventPair();
			if (treeVarEventPair.Init(levelVar, boolEventBinder))
			{
				TreeVarEventPairs.Add(treeVarEventPair);
			}
			break;
		}
		case EAiLevelVarSource.Global:
		{
			PlayerVarEventPair playerVarEventPair = new PlayerVarEventPair();
			if (playerVarEventPair.Init(levelVar, boolEventBinder))
			{
				PlayerVarEventPairs.Add(playerVarEventPair);
			}
			break;
		}
		}
		if (TreeVarEventPairs.Count > 0 && !EventSystem.Instance.Has(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar)))
		{
			EventSystem.Instance.Add(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar));
		}
		if (TreeVarEventPairs.Count > 0 && !EventSystem.Instance.Has(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar)))
		{
			EventSystem.Instance.Add<IReadOnlyDictionary<string, VarDefinePb>>(EEventName.OnReceivePlayerVar, OnReceivePlayerVar);
		}
	}

	public void AddLevelVarEvent(SAiLevelVar levelVar, UKuroIntEventBinder intEventBinder)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		switch (TEnumAsByte<EAiLevelVarSource>.op_Implicit(levelVar.VarSource))
		{
		case EAiLevelVarSource.SelfEntity:
		case EAiLevelVarSource.OtherEntity:
		{
			EntityVarEventPair entityVarEventPair = new EntityVarEventPair();
			if (entityVarEventPair.Init(levelVar, intEventBinder))
			{
				EntityVarEventPairs.Add(entityVarEventPair);
			}
			break;
		}
		case EAiLevelVarSource.Quest:
		case EAiLevelVarSource.LevelPlay:
		{
			TreeVarEventPair treeVarEventPair = new TreeVarEventPair();
			if (treeVarEventPair.Init(levelVar, intEventBinder))
			{
				TreeVarEventPairs.Add(treeVarEventPair);
			}
			break;
		}
		case EAiLevelVarSource.Global:
		{
			PlayerVarEventPair playerVarEventPair = new PlayerVarEventPair();
			if (playerVarEventPair.Init(levelVar, intEventBinder))
			{
				PlayerVarEventPairs.Add(playerVarEventPair);
			}
			break;
		}
		}
		if (TreeVarEventPairs.Count > 0 && !EventSystem.Instance.Has(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar)))
		{
			EventSystem.Instance.Add(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar));
		}
		if (TreeVarEventPairs.Count > 0 && !EventSystem.Instance.Has(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar)))
		{
			EventSystem.Instance.Add<IReadOnlyDictionary<string, VarDefinePb>>(EEventName.OnReceivePlayerVar, OnReceivePlayerVar);
		}
	}

	public bool RemoveLevelVarEvent(UKuroBooleanEventBinder boolEventBinder)
	{
		int num = 0;
		foreach (EntityVarEventPair entityVarEventPair in EntityVarEventPairs)
		{
			if (entityVarEventPair.BoolEventBinder == boolEventBinder)
			{
				entityVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < EntityVarEventPairs.Count)
		{
			EntityVarEventPairs.RemoveRange(num, EntityVarEventPairs.Count - num);
			return true;
		}
		num = 0;
		foreach (TreeVarEventPair treeVarEventPair in TreeVarEventPairs)
		{
			if (treeVarEventPair.BoolEventBinder == boolEventBinder)
			{
				treeVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < TreeVarEventPairs.Count)
		{
			TreeVarEventPairs.RemoveRange(num, TreeVarEventPairs.Count - num);
			if (TreeVarEventPairs.Count == 0 && EventSystem.Instance.Has(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar)))
			{
				EventSystem.Instance.Remove(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar));
			}
			return true;
		}
		num = 0;
		foreach (PlayerVarEventPair playerVarEventPair in PlayerVarEventPairs)
		{
			if (playerVarEventPair.BoolEventBinder == boolEventBinder)
			{
				playerVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < PlayerVarEventPairs.Count)
		{
			PlayerVarEventPairs.RemoveRange(num, PlayerVarEventPairs.Count - num);
			if (PlayerVarEventPairs.Count == 0 && EventSystem.Instance.Has(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar)))
			{
				EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
			}
			return true;
		}
		return false;
	}

	public bool RemoveLevelVarEvent(UKuroIntEventBinder intEventBinder)
	{
		int num = 0;
		foreach (EntityVarEventPair entityVarEventPair in EntityVarEventPairs)
		{
			if (entityVarEventPair.IntEventBinder == intEventBinder)
			{
				entityVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < EntityVarEventPairs.Count)
		{
			EntityVarEventPairs.RemoveRange(num, EntityVarEventPairs.Count - num);
			return true;
		}
		num = 0;
		foreach (TreeVarEventPair treeVarEventPair in TreeVarEventPairs)
		{
			if (treeVarEventPair.IntEventBinder == intEventBinder)
			{
				treeVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < TreeVarEventPairs.Count)
		{
			TreeVarEventPairs.RemoveRange(num, TreeVarEventPairs.Count - num);
			if (TreeVarEventPairs.Count == 0 && EventSystem.Instance.Has(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar)))
			{
				EventSystem.Instance.Remove(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar));
			}
			return true;
		}
		num = 0;
		foreach (PlayerVarEventPair playerVarEventPair in PlayerVarEventPairs)
		{
			if (playerVarEventPair.IntEventBinder == intEventBinder)
			{
				playerVarEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < PlayerVarEventPairs.Count)
		{
			PlayerVarEventPairs.RemoveRange(num, PlayerVarEventPairs.Count - num);
			if (PlayerVarEventPairs.Count == 0 && EventSystem.Instance.Has(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar)))
			{
				EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
			}
			return true;
		}
		return false;
	}

	private void OnReceiveTreeVar(long treeId)
	{
		foreach (TreeVarEventPair treeVarEventPair in TreeVarEventPairs)
		{
			if (treeVarEventPair.TreeIncId == treeId)
			{
				treeVarEventPair.OnReceiveTreeVar();
			}
		}
	}

	private void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> varInfos)
	{
		foreach (PlayerVarEventPair playerVarEventPair in PlayerVarEventPairs)
		{
			playerVarEventPair.OnReceivePlayerVar();
		}
	}

	public void Clear()
	{
		foreach (EntityVarEventPair entityVarEventPair in EntityVarEventPairs)
		{
			entityVarEventPair.Clear();
		}
		EntityVarEventPairs.Clear();
		foreach (TreeVarEventPair treeVarEventPair in TreeVarEventPairs)
		{
			treeVarEventPair.Clear();
		}
		TreeVarEventPairs.Clear();
		foreach (PlayerVarEventPair playerVarEventPair in PlayerVarEventPairs)
		{
			playerVarEventPair.Clear();
		}
		PlayerVarEventPairs.Clear();
		if (EventSystem.Instance.Has(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar)))
		{
			EventSystem.Instance.Remove(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnReceiveTreeVar));
		}
		if (EventSystem.Instance.Has(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar)))
		{
			EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
		}
	}
}
