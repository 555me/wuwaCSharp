using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GolemHackingLevelGroupTab : GridProxyAbstract<GolemHackingLevelGroupInfo>
{
	private enum EDefine
	{
		PanelTopLine,
		PanelBottomLine,
		Btn,
		TexState,
		TxtTitle,
		ArtTxt,
		TxtProgress,
		PanelFinishedState,
		PanelLockState,
		TxtLockTips,
		RedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTexTransition_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EGolemHackingGroupState curState;

		public GolemHackingLevelGroupTab _003C_003E4__this;

		private string _003CpathHold_003E5__2;

		private string _003CpathPress_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GolemHackingLevelGroupTab golemHackingLevelGroupTab = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					EGolemHackingGroupState key = curState;
					if (curState == EGolemHackingGroupState.Normal && golemHackingLevelGroupTab.CurData.Group == 7)
					{
						key = EGolemHackingGroupState.Bonus;
					}
					string[] array = GolemHackingDefineStaticData.GolemHackingTexResourceMap[key];
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(array[0]);
					_003CpathHold_003E5__2 = UiResourceConfig.Instance.GetResourcePath(array[1]);
					_003CpathPress_003E5__3 = UiResourceConfig.Instance.GetResourcePath(array[2]);
					val2 = golemHackingLevelGroupTab.SetTextureTransitionByPath(resourcePath, golemHackingLevelGroupTab.GetUiTextureTransitionComponent(3), (EUISelectableSelectionState)0);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTexTransition_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0156:
					val.GetResult();
					val2 = golemHackingLevelGroupTab.SetTextureTransitionByPath(_003CpathPress_003E5__3, golemHackingLevelGroupTab.GetUiTextureTransitionComponent(3), (EUISelectableSelectionState)2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTexTransition_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_00e6:
					val.GetResult();
					val2 = golemHackingLevelGroupTab.SetTextureTransitionByPath(_003CpathHold_003E5__2, golemHackingLevelGroupTab.GetUiTextureTransitionComponent(3), (EUISelectableSelectionState)1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTexTransition_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpathHold_003E5__2 = null;
				_003CpathPress_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpathHold_003E5__2 = null;
			_003CpathPress_003E5__3 = null;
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

	public Action<GolemHackingLevelGroupInfo, int>? OnClickedCallback;

	public bool NeedTick;

	protected GolemHackingLevelGroupInfo CurData;

	protected LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIArtText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(GolemHackingLevelGroupInfo data, bool isSelected, int gridIndex)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		CurData = data;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(gridIndex % 2 == 0);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(gridIndex % 2 != 0);
		}
		GolemHackingActivityData activityData = GolemHackingController.Instance.GetActivityData();
		(EGolemHackingGroupState, int, int) groupState = activityData.GetGroupState(data.Group);
		EGolemHackingGroupState item3 = groupState.Item1;
		int item4 = groupState.Item2;
		int item5 = groupState.Item3;
		UUIItem? item6 = GetItem(10);
		if (item6 != null)
		{
			item6.SetUIActive(activityData.CheckGroupRedDot(data.Group));
		}
		UniTaskExtensions.Forget(RefreshTexTransition(item3));
		UUIItem? item7 = GetItem(7);
		if (item7 != null)
		{
			item7.SetUIActive(item3 == EGolemHackingGroupState.Clear);
		}
		UUIItem? item8 = GetItem(8);
		if (item8 != null)
		{
			item8.SetUIActive(item3 == EGolemHackingGroupState.Locked);
		}
		GolemCrack value = ConfigGolemCrackById.GetConfig(data.LevelGroup[0], true).Value;
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew(value.Title);
		}
		UUIArtText? artText = GetArtText(5);
		if (artText != null)
		{
			artText.SetText($"0{data.Group + 1}");
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(item3 == EGolemHackingGroupState.Normal);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "IntrusionProtocolActivity_LevelProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { item4, item5 }));
		UUIText? text3 = GetText(9);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(item3 == EGolemHackingGroupState.Locked);
		}
		if (item3 == EGolemHackingGroupState.Locked)
		{
			(bool, string) groupLockTxt = activityData.GetGroupLockTxt(data.Group);
			bool item9 = groupLockTxt.Item1;
			string item10 = groupLockTxt.Item2;
			NeedTick = item9;
			UUIText? text4 = GetText(9);
			if (text4 != null)
			{
				text4.SetText(item10, true);
			}
		}
		DoAnimLogic();
	}

	protected void DoAnimLogic()
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("P_Start"))
		{
			SequencePlayer?.StopSequenceByKey("P_Glitch");
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("P_Glitch"))
		{
			SequencePlayer?.StopSequenceByKey("P_Start");
		}
		if (CurData.Group == 7)
		{
			if (!LocalStorage.GetPlayer(ELocalStoragePlayerKey.GolemHackingBonusLevelGroupPlayed, defaultValue: false))
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.GolemHackingBonusLevelGroupPlayed, value: true);
				SequencePlayer?.PlayOrReplaySequenceByName("P_Start");
			}
			else
			{
				SequencePlayer?.PlayOrReplaySequenceByName("P_Glitch");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTexTransition_003Ed__9))]
	protected UniTask RefreshTexTransition(EGolemHackingGroupState curState)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTexTransition_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curState = curState;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTexTransition_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick()
	{
		if (!NeedTick)
		{
			return;
		}
		GolemHackingActivityData activityData = GolemHackingController.Instance.GetActivityData();
		(bool, string) groupLockTxt = activityData.GetGroupLockTxt(CurData.Group);
		bool item = groupLockTxt.Item1;
		string item2 = groupLockTxt.Item2;
		NeedTick = item;
		if (item)
		{
			UUIText? text = GetText(9);
			if (text != null)
			{
				text.SetText(item2, true);
			}
		}
		else
		{
			activityData.CheckIsUnlockWhenTimeUnlock(CurData.Group);
			Refresh(CurData, isSelected: false, GridIndex);
		}
	}

	private void OnClicked()
	{
		OnClickedCallback?.Invoke(CurData, GridIndex);
	}
}
