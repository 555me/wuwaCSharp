using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BossBuffNumItem : BattleVisibleChildView
{
	private enum EChildType
	{
		NumText
	}

	private readonly struct CueInfo(int entityId, int handleId)
	{
		public readonly int EntityId = entityId;

		public readonly int HandleId = handleId;
	}

	private UUIText? NumText;

	private IActiveBuff? Buff;

	private int CurrentNum;

	private EStatusPanel CurrentStatusPanel = EStatusPanel.None;

	private EBossBuffNumMode Mode;

	private Func<int, int, IActiveBuff?>? BuffFinder;

	private LevelSequencePlayer? SequencePlayer;

	private string? LastStatusSequence;

	private CueInfo? PresenceCue;

	private CueInfo? StackCue;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitChildType(EBattleUiChild.RoleState);
		NumText = GetText(0);
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		Buff = null;
		PresenceCue = null;
		StackCue = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		base.OnBeforeDestroy();
	}

	public override void Reset()
	{
		Buff = null;
		CurrentNum = 0;
		CurrentStatusPanel = EStatusPanel.None;
		Mode = EBossBuffNumMode.StackMode;
		BuffFinder = null;
		PresenceCue = null;
		StackCue = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		base.Reset();
	}

	public void SetBuffFinder(Func<int, int, IActiveBuff?> finder)
	{
		BuffFinder = finder;
	}

	public void OnCueChanged(int handleId, int entityId, EBossBuffNumMode mode, bool isAdd)
	{
		if (isAdd)
		{
			AddCue(handleId, entityId, mode);
		}
		else
		{
			RemoveCue(handleId, mode);
		}
		RefreshDisplay();
	}

	public void Tick(float delta)
	{
		if (Buff == null)
		{
			TryResolvePendingBuff();
		}
		else if (Mode != EBossBuffNumMode.PresenceMode)
		{
			RefreshStackCount();
		}
	}

	private void AddCue(int handleId, int entityId, EBossBuffNumMode mode)
	{
		if (mode == EBossBuffNumMode.PresenceMode)
		{
			if (PresenceCue.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("existingHandleId", $"{PresenceCue.Value.HandleId}");
				buffer[1] = ("newHandleId", $"{handleId}");
				instance.Error((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.AddCue: PresenceMode 重复添加!", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PresenceCue = new CueInfo(entityId, handleId);
			}
		}
		else if (!PresenceCue.HasValue)
		{
			Log instance2 = Log.Instance;
			(string, object) reference = ("handleId", $"{handleId}");
			instance2.Error((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.AddCue: 添加 StackMode 前必须先有 PresenceMode 实例!", new ReadOnlySpan<(string, object)>(in reference));
		}
		else if (StackCue.HasValue)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("existingHandleId", $"{StackCue.Value.HandleId}");
			buffer2[1] = ("newHandleId", $"{handleId}");
			instance3.Error((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.AddCue: StackMode 重复添加!", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			StackCue = new CueInfo(entityId, handleId);
		}
	}

	private void RemoveCue(int handleId, EBossBuffNumMode mode)
	{
		if (mode == EBossBuffNumMode.PresenceMode)
		{
			if (!PresenceCue.HasValue || PresenceCue.Value.HandleId != handleId)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("expected", $"{PresenceCue?.HandleId}");
				buffer[1] = ("actual", $"{handleId}");
				instance.Warn((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.RemoveCue: PresenceMode handleId 不匹配", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				if (StackCue.HasValue)
				{
					StackCue = null;
				}
				PresenceCue = null;
			}
		}
		else if (!StackCue.HasValue || StackCue.Value.HandleId != handleId)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("expected", $"{StackCue?.HandleId}");
			buffer2[1] = ("actual", $"{handleId}");
			instance2.Warn((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.RemoveCue: StackMode handleId 不匹配", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			StackCue = null;
		}
	}

	private void RefreshDisplay()
	{
		CueInfo? cueInfo = StackCue ?? PresenceCue;
		if (!cueInfo.HasValue)
		{
			Deactivate();
			return;
		}
		CueInfo value = cueInfo.Value;
		EBossBuffNumMode mode = ((!StackCue.HasValue) ? EBossBuffNumMode.PresenceMode : EBossBuffNumMode.StackMode);
		IActiveBuff activeBuff = BuffFinder?.Invoke(value.EntityId, value.HandleId);
		Mode = mode;
		Buff = activeBuff;
		if (activeBuff != null)
		{
			ApplyBuffDisplay(activeBuff);
			return;
		}
		ShowBattleVisibleChildView();
		PlaySequence("Start");
	}

	private void TryResolvePendingBuff()
	{
		CueInfo? cueInfo = StackCue ?? PresenceCue;
		if (cueInfo.HasValue && BuffFinder != null)
		{
			CueInfo value = cueInfo.Value;
			IActiveBuff activeBuff = BuffFinder(value.EntityId, value.HandleId);
			if (activeBuff != null)
			{
				Mode = ((!StackCue.HasValue) ? EBossBuffNumMode.PresenceMode : EBossBuffNumMode.StackMode);
				Buff = activeBuff;
				ApplyBuffDisplay(activeBuff);
			}
		}
	}

	private void ApplyBuffDisplay(IActiveBuff buff)
	{
		bool flag = CurrentStatusPanel == EStatusPanel.None;
		int num = ((Mode != EBossBuffNumMode.PresenceMode) ? buff.StackCount : 0);
		if (flag)
		{
			SetNumText(num);
			CurrentNum = num;
			CurrentStatusPanel = EStatusPanel.Inactive;
			ShowBattleVisibleChildView();
			PlaySequence("Start");
			if (num > 0)
			{
				ApplyNumChange(0, num);
			}
		}
		else
		{
			ApplyNumChange(CurrentNum, num);
			ShowBattleVisibleChildView();
		}
	}

	private void Deactivate()
	{
		Buff = null;
		if (CurrentStatusPanel != EStatusPanel.None)
		{
			PlaySequence("Close");
		}
		CurrentNum = 0;
		CurrentStatusPanel = EStatusPanel.None;
		HideBattleVisibleChildView();
	}

	private void SetNumText(int num)
	{
		if (NumText != null)
		{
			NumText.SetText((num <= 0) ? "0" : num.ToString(), true);
		}
	}

	private void RefreshStackCount()
	{
		if (Buff != null)
		{
			int stackCount = Buff.StackCount;
			if (stackCount != CurrentNum)
			{
				ApplyNumChange(CurrentNum, stackCount);
			}
		}
	}

	private void ApplyNumChange(int oldNum, int newNum)
	{
		SetNumText(newNum);
		CurrentNum = newNum;
		if (newNum > oldNum && oldNum >= 0)
		{
			PlaySequence("LvUp");
		}
		int maxStack = Buff?.Config?.StackLimitCount ?? 1;
		EStatusPanel eStatusPanel = CalculateStatusPanel(oldNum, maxStack);
		EStatusPanel eStatusPanel2 = CalculateStatusPanel(newNum, maxStack);
		if (eStatusPanel != eStatusPanel2)
		{
			PlayStatusTransition(eStatusPanel, eStatusPanel2);
		}
	}

	private void PlayStatusTransition(EStatusPanel from, EStatusPanel to)
	{
		string statusTransitionSequence = GetStatusTransitionSequence(from, to);
		if (statusTransitionSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("from", $"{from}");
			buffer[1] = ("to", $"{to}");
			instance.Error((ELogModule)35, (ELogAuthor)103, "BossBuffNumItem.PlayStatusTransition: 非法状态转换!", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (LastStatusSequence != null)
			{
				SequencePlayer?.StopSequenceByKey(LastStatusSequence, needEvent: false, toLastFrame: true);
			}
			CurrentStatusPanel = to;
			LastStatusSequence = statusTransitionSequence;
			PlaySequence(statusTransitionSequence);
		}
	}

	private static string? GetStatusTransitionSequence(EStatusPanel from, EStatusPanel to)
	{
		if (from == EStatusPanel.Inactive && to == EStatusPanel.Active)
		{
			return "Status1to2";
		}
		if (from == EStatusPanel.Active && to == EStatusPanel.Max)
		{
			return "Status2to3";
		}
		if (from == EStatusPanel.Max && to == EStatusPanel.Inactive)
		{
			return "Status3to1";
		}
		return null;
	}

	private static EStatusPanel CalculateStatusPanel(int num, int maxStack)
	{
		if (num >= maxStack && maxStack > 0)
		{
			return EStatusPanel.Max;
		}
		if (num >= 1)
		{
			return EStatusPanel.Active;
		}
		return EStatusPanel.Inactive;
	}

	private void PlaySequence(string sequenceName)
	{
		SequencePlayer?.PlayLevelSequenceByName(sequenceName);
	}
}
