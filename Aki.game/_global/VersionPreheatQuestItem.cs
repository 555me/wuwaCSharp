using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class VersionPreheatQuestItem : UiPanelBase
{
	internal class EItemComponent
	{
		public const int Root = 0;

		public const int LockItem = 1;

		public const int ContentRoot = 2;

		public const int ContentNumText = 3;

		public const int ContentTitleText = 4;

		public const int ContentDoneMarkItem = 5;

		public const int RedDotItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleOnClickInternalAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatQuestItem _003C_003E4__this;

		private int _003Cid_003E5__2;

		private VersionPreheatModel _003Cmodel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatQuestItem versionPreheatQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0139;
				}
				if (versionPreheatQuestItem.PassData.State != EVersionPreheatQuestState.Lock)
				{
					_003Cid_003E5__2 = versionPreheatQuestItem.PassData.Id;
					_003Cmodel_003E5__3 = VersionPreheatModel.Instance;
					_003Cmodel_003E5__3.SetQuestClickedById(_003Cid_003E5__2);
					if (versionPreheatQuestItem.PassData.State >= EVersionPreheatQuestState.AfterVote)
					{
						UniTask val3 = ActivityVersionPreheatController.Instance.RequestPreheatSignSurveyInfoRequest(_003Cid_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleOnClickInternalAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00c7;
					}
					goto IL_00ce;
				}
				double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
				if ((double)versionPreheatQuestItem.PassData.UnlockTimestamp > serverTimeStamp)
				{
					ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(TimeUtil.Instance.SetTimeSecond((double)versionPreheatQuestItem.PassData.UnlockTimestamp - serverTimeStamp));
					ScrollingTipsController.Instance.ShowTipsByTextId("Preheating_NoJoinTips02", remainTimeDataFormat.CountDownText);
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Preheating_NoJoinTips01");
				}
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				goto IL_00ce;
				IL_00ce:
				val2 = ActivityVersionPreheatController.Instance.OpenTargetViewAsyncById(_003Cid_003E5__2, fromTree: false).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleOnClickInternalAsync_003Ed__8>(ref val2, ref this);
					return;
				}
				goto IL_0139;
				IL_0139:
				val2.GetResult();
				_003Cmodel_003E5__3.CurrentUsingVersionPreheatId = _003Cid_003E5__2;
				ActivityVersionPreheatController.Instance.SendDetailClickLogData(_003Cid_003E5__2);
				_003Cmodel_003E5__3 = null;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatQuestItem _003C_003E4__this;

		private void MoveNext()
		{
			VersionPreheatQuestItem versionPreheatQuestItem = _003C_003E4__this;
			try
			{
				versionPreheatQuestItem.Player = new UiSequencePlayer(versionPreheatQuestItem.GetRootItem().GetParentAsUIItem());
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshExternalAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VersionPreheatQuestItem _003C_003E4__this;

		public VersionPreheatQuestData data;

		private VersionPreheatModel _003Cmodel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VersionPreheatQuestItem versionPreheatQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016b;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e5;
				}
				versionPreheatQuestItem.PassData = data;
				if (data.State != EVersionPreheatQuestState.Lock)
				{
					_003Cmodel_003E5__2 = VersionPreheatModel.Instance;
					if (_003Cmodel_003E5__2.GetQuestStateById(data.Id) != EVersionPreheatQuestState.Lock && !_003Cmodel_003E5__2.IsQuestPlayedById(data.Id) && !_003Cmodel_003E5__2.IsQuestClickedById(data.Id))
					{
						UUIItem? item = versionPreheatQuestItem.GetItem(1);
						if (item != null)
						{
							item.SetUIActive(true);
						}
						UUIItem? item2 = versionPreheatQuestItem.GetItem(2);
						if (item2 != null)
						{
							item2.SetUIActive(false);
						}
						UUIItem? item3 = versionPreheatQuestItem.GetItem(6);
						if (item3 != null)
						{
							item3.SetUIActive(false);
						}
						UniTask val3 = TimerSystem.GameplayTimeInstance.Wait(800f, (Stat)null);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshExternalAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_016b;
					}
					UUIItem? item4 = versionPreheatQuestItem.GetItem(1);
					if (item4 != null)
					{
						item4.SetUIActive(false);
					}
					versionPreheatQuestItem.RefreshWhenUnlock(data);
					goto IL_0224;
				}
				UUIItem? item5 = versionPreheatQuestItem.GetItem(1);
				if (item5 != null)
				{
					item5.SetUIActive(true);
				}
				UUIItem? item6 = versionPreheatQuestItem.GetItem(2);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				UUIItem? item7 = versionPreheatQuestItem.GetItem(6);
				if (item7 != null)
				{
					item7.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0224:
				_003Cmodel_003E5__2 = null;
				goto end_IL_000e;
				IL_016b:
				val.GetResult();
				versionPreheatQuestItem.RefreshWhenUnlock(data);
				val2 = versionPreheatQuestItem.Player.LitePlayAsync("Unlock").GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshExternalAsync_003Ed__5>(ref val2, ref this);
					return;
				}
				goto IL_01e5;
				IL_01e5:
				val2.GetResult();
				_003Cmodel_003E5__2.SetQuestPlayedById(data.Id);
				goto IL_0224;
				end_IL_000e:;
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

	private VersionPreheatQuestData PassData;

	private UiSequencePlayer Player;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(HandleOnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshExternalAsync_003Ed__5))]
	public UniTask RefreshExternalAsync(VersionPreheatQuestData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshExternalAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshExternalAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshWhenUnlock(VersionPreheatQuestData data)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!VersionPreheatModel.Instance.IsQuestClickedById(data.Id));
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.NumberTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(data.NumberTextArg));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TitleTextId);
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(data.State == EVersionPreheatQuestState.QuestCompleted);
		}
	}

	private void HandleOnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HandleOnClickInternalAsync();
	}

	[AsyncStateMachine(typeof(_003CHandleOnClickInternalAsync_003Ed__8))]
	private UniTask HandleOnClickInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleOnClickInternalAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleOnClickInternalAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
