using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int TexBoss = 0;

		public const int CaptionItem = 1;

		public const int BossSwitchItem = 2;

		public const int BossListItem = 3;

		public const int DebuffListItem = 4;

		public const int ConfirmButtonItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeBossChallengeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeBossChallengeView roguelikeBossChallengeView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roguelikeBossChallengeView.CaptionItem = new PopupCaptionItem(roguelikeBossChallengeView.GetItem(1));
					roguelikeBossChallengeView.CaptionItem.SetCloseCallBack(roguelikeBossChallengeView.OnCloseClick);
					roguelikeBossChallengeView.BossSwitchPanel = new RoguelikeBossChallengeSwitchItem();
					val2 = roguelikeBossChallengeView.BossSwitchPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeBossChallengeView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00be;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_013a:
					val.GetResult();
					roguelikeBossChallengeView.DebuffListPanel = new RoguelikeBossChallengeDebuffListItem();
					val2 = roguelikeBossChallengeView.DebuffListPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeBossChallengeView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_00be:
					val.GetResult();
					roguelikeBossChallengeView.BossListPanel = new RoguelikeBossChallengeListItem();
					val2 = roguelikeBossChallengeView.BossListPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeBossChallengeView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_013a;
				}
				val.GetResult();
				roguelikeBossChallengeView.ConfirmButtonItem = new ButtonItem(roguelikeBossChallengeView.GetItem(5));
				roguelikeBossChallengeView.ConfirmButtonItem.SetFunction(roguelikeBossChallengeView.OnConfirmClick);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string SWITCH_LEFT_SEQUENCE_NAME = "SwitchL";

	private const string SWITCH_RIGHT_SEQUENCE_NAME = "SwitchR";

	private PopupCaptionItem? CaptionItem;

	private RoguelikeBossChallengeSwitchItem? BossSwitchPanel;

	private RoguelikeBossChallengeListItem? BossListPanel;

	private RoguelikeBossChallengeDebuffListItem? DebuffListPanel;

	private ButtonItem? ConfirmButtonItem;

	private List<RoguelikeBossChallengeBossData> SortedBossDataList = new List<RoguelikeBossChallengeBossData>();

	private List<int> SelectableBossIds = new List<int>();

	private int FinishedBossCount;

	private int? PendingBossId;

	private AUIBaseActor? TexBossActor;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BossSwitchPanel.SetOnBossChangedCallback(OnBossIndexChanged);
		AActor owner = ((UActorComponent)GetTexture(0)).GetOwner();
		TexBossActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		TexBossActor.OnSequencePlayEvent.Bind((Action<string, string>)OnBossSequenceEvent);
		InitBossData();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? texBossActor = TexBossActor;
		if (texBossActor != null)
		{
			((FScriptDelegate)texBossActor.OnSequencePlayEvent).Unbind();
		}
		TexBossActor = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)OnDescModelChange);
	}

	private void InitBossData()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is List<RogueTowerTrialBossInfo> { Count: not 0 } list))
		{
			return;
		}
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		Nullable val = RoguelikeConfig.Instance?.GetRogueInstConfig(instanceId);
		int num;
		if (val.HasValue)
		{
			RogueInst val2 = val.GetValueOrDefault();
			_ = val2.SpecialBossIndex;
			if (true)
			{
				val2 = val.Value;
				num = val2.SpecialBossIndex - 1;
				goto IL_0074;
			}
		}
		num = -1;
		goto IL_0074;
		IL_0074:
		int num2 = num;
		List<RoguelikeBossChallengeBossData> list2 = new List<RoguelikeBossChallengeBossData>();
		for (int i = 0; i < list.Count; i++)
		{
			RogueTowerTrialBossInfo val3 = list[i];
			RoguelikeBossChallengeBossData roguelikeBossChallengeBossData = new RoguelikeBossChallengeBossData();
			roguelikeBossChallengeBossData.Id = val3.Id;
			roguelikeBossChallengeBossData.State = RoguelikeBossChallengeDefine.ConvertProtoToBossState(val3.State);
			roguelikeBossChallengeBossData.IsSpecial = i == num2;
			list2.Add(roguelikeBossChallengeBossData);
		}
		SortedBossDataList = RoguelikeBossChallengeDefine.SortBossDataListStable(list2);
		SelectableBossIds = new List<int>();
		foreach (RoguelikeBossChallengeBossData sortedBossData in SortedBossDataList)
		{
			if (sortedBossData.State == ERoguelikeBossChallengeBossState.Processing)
			{
				SelectableBossIds.Add(sortedBossData.Id);
			}
		}
		FinishedBossCount = 0;
		foreach (RoguelikeBossChallengeBossData sortedBossData2 in SortedBossDataList)
		{
			if (sortedBossData2.State == ERoguelikeBossChallengeBossState.Finished)
			{
				FinishedBossCount++;
			}
		}
		BossSwitchPanel.RefreshBossList(SelectableBossIds);
		RefreshBossListBySelectedBoss();
		RefreshCurrentBossDisplayNoAnim();
	}

	private List<RoguelikeBossChallengeBossData> BuildDisplayBossDataList(int selectedBossId)
	{
		List<RoguelikeBossChallengeBossData> list = new List<RoguelikeBossChallengeBossData>();
		foreach (RoguelikeBossChallengeBossData sortedBossData in SortedBossDataList)
		{
			if (sortedBossData.State == ERoguelikeBossChallengeBossState.Finished)
			{
				list.Add(sortedBossData);
			}
		}
		foreach (RoguelikeBossChallengeBossData sortedBossData2 in SortedBossDataList)
		{
			if (sortedBossData2.State == ERoguelikeBossChallengeBossState.Processing && sortedBossData2.Id == selectedBossId)
			{
				list.Add(sortedBossData2);
				break;
			}
		}
		foreach (RoguelikeBossChallengeBossData sortedBossData3 in SortedBossDataList)
		{
			if (sortedBossData3.State != ERoguelikeBossChallengeBossState.Finished && (sortedBossData3.State != ERoguelikeBossChallengeBossState.Processing || sortedBossData3.Id != selectedBossId))
			{
				RoguelikeBossChallengeBossData roguelikeBossChallengeBossData = new RoguelikeBossChallengeBossData();
				roguelikeBossChallengeBossData.Id = sortedBossData3.Id;
				roguelikeBossChallengeBossData.State = ERoguelikeBossChallengeBossState.Locked;
				roguelikeBossChallengeBossData.IsSpecial = sortedBossData3.IsSpecial;
				list.Add(roguelikeBossChallengeBossData);
			}
		}
		return list;
	}

	private void RefreshBossListBySelectedBoss()
	{
		int num = BossSwitchPanel?.GetCurrentBossId() ?? 0;
		List<RoguelikeBossChallengeBossData> dataList = BuildDisplayBossDataList(num);
		BossListPanel.RefreshBossList(dataList, num);
	}

	private void RefreshCurrentBossDisplayNoAnim()
	{
		int num = BossSwitchPanel?.GetCurrentBossId() ?? 0;
		if (num != 0)
		{
			RefreshBossTexture(num);
			RefreshDebuffList(num);
		}
	}

	private void RefreshCurrentBossDisplayWithAnim(ERoguelikeBossChallengeSwitchDirection direction)
	{
		int num = BossSwitchPanel?.GetCurrentBossId() ?? 0;
		if (num != 0)
		{
			if (IsBossSwitchSequencePlaying())
			{
				StopCurrentBossSwitchSequence();
				RefreshBossTexture(PendingBossId);
			}
			PlayBossSwitchSequence(direction, num);
			RefreshDebuffList(num);
		}
	}

	private void PlayBossSwitchSequence(ERoguelikeBossChallengeSwitchDirection direction, int bossId)
	{
		string bossSwitchSequenceName = GetBossSwitchSequenceName(direction);
		PendingBossId = bossId;
		UiViewSequence?.PlayOrReplaySequenceByName(bossSwitchSequenceName, blockClick: true);
	}

	private void RefreshBossTexture(int? bossId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!bossId.HasValue)
		{
			return;
		}
		PendingBossId = null;
		Nullable val = RoguelikeConfig.Instance?.GetRogueTowerConfig(bossId.Value);
		if (val.HasValue)
		{
			RogueTower value = val.Value;
			if (!string.IsNullOrEmpty(value.Stand))
			{
				value = val.Value;
				SetTextureByPath(value.Stand, GetTexture(0));
			}
		}
	}

	private void RefreshDebuffList(int currentBossId)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		List<RoguelikeBossChallengeBuffData> list = new List<RoguelikeBossChallengeBuffData>();
		int num = FinishedBossCount - 1;
		for (int num2 = SortedBossDataList.Count - 1; num2 >= 0; num2--)
		{
			RoguelikeBossChallengeBossData roguelikeBossChallengeBossData = SortedBossDataList[num2];
			if (roguelikeBossChallengeBossData.State != ERoguelikeBossChallengeBossState.Locked)
			{
				RogueTower val2;
				if (roguelikeBossChallengeBossData.State == ERoguelikeBossChallengeBossState.Finished)
				{
					Nullable val = RoguelikeConfig.Instance?.GetRogueTowerConfig(roguelikeBossChallengeBossData.Id);
					int? num3 = null;
					object obj;
					if (!val.HasValue)
					{
						obj = null;
					}
					else
					{
						val2 = val.GetValueOrDefault();
						obj = val2.Buffs();
					}
					if (obj != null)
					{
						int num4 = num;
						val2 = val.Value;
						if (num4 < val2.BuffsLength)
						{
							val2 = val.Value;
							num3 = val2.Buffs()[num];
						}
					}
					if (num3.HasValue && num3 != 0)
					{
						RoguelikeBossChallengeBuffData roguelikeBossChallengeBuffData = new RoguelikeBossChallengeBuffData();
						roguelikeBossChallengeBuffData.BossId = roguelikeBossChallengeBossData.Id;
						roguelikeBossChallengeBuffData.Id = num3.Value;
						roguelikeBossChallengeBuffData.IsNew = false;
						list.Add(roguelikeBossChallengeBuffData);
					}
					num--;
				}
				if (roguelikeBossChallengeBossData.State == ERoguelikeBossChallengeBossState.Processing && roguelikeBossChallengeBossData.Id == currentBossId)
				{
					Nullable val3 = RoguelikeConfig.Instance?.GetRogueTowerConfig(roguelikeBossChallengeBossData.Id);
					int? num5 = null;
					object obj2;
					if (!val3.HasValue)
					{
						obj2 = null;
					}
					else
					{
						val2 = val3.GetValueOrDefault();
						obj2 = val2.Buffs();
					}
					if (obj2 != null)
					{
						int finishedBossCount = FinishedBossCount;
						val2 = val3.Value;
						if (finishedBossCount < val2.BuffsLength)
						{
							val2 = val3.Value;
							num5 = val2.Buffs()[FinishedBossCount];
						}
					}
					if (num5.HasValue && num5 != 0)
					{
						RoguelikeBossChallengeBuffData roguelikeBossChallengeBuffData2 = new RoguelikeBossChallengeBuffData();
						roguelikeBossChallengeBuffData2.BossId = roguelikeBossChallengeBossData.Id;
						roguelikeBossChallengeBuffData2.Id = num5.Value;
						roguelikeBossChallengeBuffData2.IsNew = true;
						list.Add(roguelikeBossChallengeBuffData2);
					}
				}
			}
		}
		DebuffListPanel?.RefreshDebuffList(list, currentBossId);
	}

	private string GetBossSwitchSequenceName(ERoguelikeBossChallengeSwitchDirection direction)
	{
		if (direction != ERoguelikeBossChallengeSwitchDirection.Left)
		{
			return "SwitchR";
		}
		return "SwitchL";
	}

	private bool IsBossSwitchSequencePlaying()
	{
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence == null || !uiViewSequence.HasSequenceNameInPlaying("SwitchL"))
		{
			return UiViewSequence?.HasSequenceNameInPlaying("SwitchR") ?? false;
		}
		return true;
	}

	private bool StopCurrentBossSwitchSequence()
	{
		bool result = false;
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying("SwitchL"))
		{
			UiViewSequence?.StopSequenceByKey("SwitchL", needEvent: false, toLastFrame: true);
			result = true;
		}
		UiBehaviorLevelSequence? uiViewSequence2 = UiViewSequence;
		if (uiViewSequence2 != null && uiViewSequence2.HasSequenceNameInPlaying("SwitchR"))
		{
			UiViewSequence?.StopSequenceByKey("SwitchR", needEvent: false, toLastFrame: true);
			result = true;
		}
		return result;
	}

	private void OnBossSequenceEvent(string sequenceName, string eventName)
	{
		RefreshBossTexture(PendingBossId);
	}

	private void OnBossIndexChanged(ERoguelikeBossChallengeSwitchDirection direction)
	{
		RefreshBossListBySelectedBoss();
		RefreshCurrentBossDisplayWithAnim(direction);
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnConfirmClick(int _)
	{
		int num = BossSwitchPanel?.GetCurrentBossId() ?? 0;
		if (num == 0)
		{
			return;
		}
		RoguelikeController.Instance.RoguelikeBossChallengeSelectBossRequest(num, (bool success) =>
		{
			if (success)
			{
				CloseMe();
			}
		});
	}

	private void OnDescModelChange()
	{
		DebuffListPanel?.OnDescModelChange();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (((configParams.Length != 0) ? configParams[0] : null) == "RogueLikeBossChallengeDebuffDetail")
		{
			int.TryParse((configParams.Length > 1) ? configParams[1] : null, out var result);
			RoguelikeBossChallengeDebuffListItem debuffListPanel = DebuffListPanel;
			if (debuffListPanel == null)
			{
				return null;
			}
			RoguelikeBossChallengeDebuffItem uiItemByIndex = debuffListPanel.GetUiItemByIndex(result);
			if (uiItemByIndex == null)
			{
				return null;
			}
			UUIButtonComponent? detailBtn = uiItemByIndex.GetDetailBtn();
			UUIItem val = ((detailBtn != null) ? ((ULGUIBehaviour)detailBtn).GetRootComponent() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
