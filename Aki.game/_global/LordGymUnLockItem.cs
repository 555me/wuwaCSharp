using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymUnLockItem : UiPanelBase
{
	private class EChildType
	{
		public const int UnLockText = 0;
	}

	private LevelSequencePlayer? LevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(RootItem);
		LevelSequence.BindSequenceCloseEvent(SequenceFinishEvent);
	}

	public void RefreshLord(int lordId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
		if (lordGymConfig.HasValue)
		{
			LordGym value = lordGymConfig.Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "LordGymUnLock", new _003C_003Ez__ReadOnlySingleElementList<object>(value.GymTitle));
			LevelSequence.PlayLevelSequenceByName("Start");
		}
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			LevelSequence.PlayLevelSequenceByName("Close");
		}
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}
}
