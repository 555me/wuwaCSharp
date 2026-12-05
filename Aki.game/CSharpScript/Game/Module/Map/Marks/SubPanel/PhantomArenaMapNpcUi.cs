using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.SubPanel;

public class PhantomArenaMapNpcUi : UiPanelBase
{
	public static class EComponents
	{
		public const int SelfItem = 0;

		public const int TextNum = 1;

		public const int TexNpc = 2;

		public const int PnlLock = 3;

		public const int PnlDone = 4;

		public const int TexBg = 5;

		public const int TexDoneBg = 6;
	}

	private UiSequencePlayer? LevelSequencePlayer;

	private bool IsNeedUnlockEffect;

	private int MarkId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new UiSequencePlayer(RootItem);
		LevelSequencePlayer.BindOnEndSequenceEvent(OnEndSequence);
	}

	private void OnEndSequence(string sequenceName)
	{
		if (sequenceName == "Start" && IsNeedUnlockEffect)
		{
			LevelSequencePlayer?.PlaySequence("Unlock");
			IsNeedUnlockEffect = false;
		}
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlaySequence("Start");
	}

	public void SetData(int markId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		if (MarkId == markId)
		{
			return;
		}
		MarkId = markId;
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleChallengeByMarkId(markId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "PhantomArenaMapNpcUi找不到对应的挑战数据", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			return;
		}
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		EChallengeState? eChallengeState;
		PhantomBattleChallenge value;
		if (instance == null)
		{
			eChallengeState = null;
		}
		else
		{
			value = val.Value;
			eChallengeState = instance.GetPermanentChallengeStateById(value.Id);
		}
		EChallengeState? eChallengeState2 = eChallengeState;
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(eChallengeState2 == EChallengeState.Finish);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(eChallengeState2 == EChallengeState.Finish);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(eChallengeState2 == EChallengeState.Lock);
		}
		PhantomArenaModel instance2 = PhantomArenaModel.Instance;
		bool? flag;
		if (instance2 == null)
		{
			flag = null;
		}
		else
		{
			value = val.Value;
			PhantomBattleChallengeInfo? permanentChallengeData = instance2.GetPermanentChallengeData(value.Id);
			flag = ((permanentChallengeData != null) ? new bool?(permanentChallengeData.IsUncover) : ((bool?)null));
		}
		string text;
		if (!(flag ?? true))
		{
			text = UiResourceConfig.Instance.GetResourcePath("MysteryNpcHead");
		}
		else
		{
			value = val.Value;
			text = value.NpcMapHead;
		}
		string path = text;
		TrySetTextureByPath(path, GetTexture(2));
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			value = val.Value;
			text2.SetText(value.NpcNumber, true);
		}
		HashSet<int> hashSet = PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.GetCurrentUnlockChallengeIds();
		if (hashSet != null)
		{
			value = val.Value;
			if (hashSet.Contains(value.Id))
			{
				IsNeedUnlockEffect = true;
				value = val.Value;
				hashSet.Remove(value.Id);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}
}
