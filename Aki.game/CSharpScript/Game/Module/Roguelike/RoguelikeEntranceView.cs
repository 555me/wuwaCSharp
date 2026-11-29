using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeEntranceView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int PopularEntriesPanel = 1;

		public const int PopularEntriesDescPanel = 2;

		public const int RoleSelectPanel = 3;

		public const int PanelEntriesGroupNewUnlock = 4;

		public const int TxtLastGroup = 5;

		public const int TxtNewGroup = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitEntriesDescPanel_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceView roguelikeEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010a;
					}
					roguelikeEntranceView.EntriesDescPanel = new RoguelikePopularEntriesDescPanel();
					roguelikeEntranceView.EntriesDescPanel.OnMultiplierChange = roguelikeEntranceView.OnMultiplierChange;
					val2 = roguelikeEntranceView.EntriesDescPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeEntranceView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEntriesDescPanel_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = roguelikeEntranceView.EntriesDescPanel.Init(roguelikeEntranceView.Vm);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEntriesDescPanel_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_010a;
				IL_010a:
				val.GetResult();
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
	private struct _003CInitEntriesPanel_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceView roguelikeEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeEntranceView.EntriesPanel = new RoguelikePopularEntriesPanel();
					UniTask val = roguelikeEntranceView.EntriesPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeEntranceView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEntriesPanel_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roguelikeEntranceView.EntriesPanel.Refresh(roguelikeEntranceView.Vm);
				roguelikeEntranceView.Vm.CurrentSelectEntryData?.SetEntryToggleState?.Invoke(arg1: true, arg2: false);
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
	private struct _003CInitRoleSelectPanel_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceView roguelikeEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeEntranceView.RoleSelectPanel = new RoguelikeRoleSelectPanel();
					roguelikeEntranceView.RoleSelectPanel.ClickRoleItemFunc = roguelikeEntranceView.OnClickRoleItemFunc;
					roguelikeEntranceView.RoleSelectPanel.ClickEntranceFunc = roguelikeEntranceView.OnEnterInst;
					UniTask val = roguelikeEntranceView.RoleSelectPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeEntranceView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleSelectPanel_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				roguelikeEntranceView.RoleSelectPanel.Refresh(roguelikeEntranceView.Vm);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceView roguelikeEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					}
					RoguelikeModel.Instance.ClearEntranceViewModel();
					roguelikeEntranceView.Vm = RoguelikeModel.Instance.GetEntranceViewModel();
					int instanceId = (int)roguelikeEntranceView.OpenParam;
					val2 = roguelikeEntranceView.Vm.InitAsync(instanceId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				roguelikeEntranceView.Vm.OnClickEntry = roguelikeEntranceView.OnClickEntry;
				roguelikeEntranceView.NewUnlockEntriesGroupId = roguelikeEntranceView.Vm.GetNewUnlockEntriesGroupId();
				List<UniTask> list = new List<UniTask>();
				roguelikeEntranceView.CaptionItem = new PopupCaptionItem(roguelikeEntranceView.GetItem(0));
				roguelikeEntranceView.CaptionItem.SetCloseCallBack(roguelikeEntranceView.OnBtnBack);
				list.Add(roguelikeEntranceView.InitEntriesDescPanel());
				list.Add(roguelikeEntranceView.InitEntriesPanel());
				list.Add(roguelikeEntranceView.InitRoleSelectPanel());
				roguelikeEntranceView.UnlockLevelSequencePlayer = new LevelSequencePlayer(roguelikeEntranceView.GetItem(4));
				roguelikeEntranceView.GetItem(4).SetUIActive(false);
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0190;
				IL_0190:
				val.GetResult();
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
	private struct _003CShowNewUnlockEntriesGroupId_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceView _003C_003E4__this;

		public (int, int) groupId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceView roguelikeEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f9;
					}
					RogueHotEntryGroup config = roguelikeEntranceView.Vm.EntriesDataGroupMap[groupId.Item1].GetConfig();
					roguelikeEntranceView.GetText(5).SetText((float)config.Rate / 100f + "%", true);
					((UUIItem)roguelikeEntranceView.GetText(5)).SetColor(FColor.FromHex(config.RateColor));
					RogueHotEntryGroup config2 = roguelikeEntranceView.Vm.EntriesDataGroupMap[groupId.Item2].GetConfig();
					roguelikeEntranceView.GetText(6).SetText((float)config2.Rate / 100f + "%", true);
					((UUIItem)roguelikeEntranceView.GetText(6)).SetColor(FColor.FromHex(config2.RateColor));
					UUIItem? item = roguelikeEntranceView.GetItem(4);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					if (roguelikeEntranceView.UnlockLevelSequencePlayer == null)
					{
						goto IL_0200;
					}
					val2 = roguelikeEntranceView.UnlockLevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNewUnlockEntriesGroupId_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = roguelikeEntranceView.UnlockLevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNewUnlockEntriesGroupId_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_01f9;
				IL_01f9:
				val.GetResult();
				goto IL_0200;
				IL_0200:
				UUIItem? item2 = roguelikeEntranceView.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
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

	private PopupCaptionItem? CaptionItem;

	private RoguelikePopularEntriesDescPanel? EntriesDescPanel;

	private RoguelikePopularEntriesPanel? EntriesPanel;

	private RoguelikeRoleSelectPanel? RoleSelectPanel;

	private RoguelikeEntranceViewModel Vm;

	private (int, int)? NewUnlockEntriesGroupId;

	private LevelSequencePlayer? UnlockLevelSequencePlayer;

	public RoguelikeEntranceView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleSelectPanel.ShowNewUnlockRole(Vm.ShowNewUnlockRole);
		if (Vm.HasMultiAvailableEntriesGroup())
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoguelikeEntranceCanSetMultiplier");
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoguelikeEntranceLockSetMultiplier");
		}
	}

	protected override void OnBeforeShow()
	{
		int? num = Vm.CurrentSelectEntryData?.GroupId;
		if (num.HasValue && num != 0)
		{
			EntriesPanel.ScrollToGroup(num.Value);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (NewUnlockEntriesGroupId.HasValue)
		{
			UniTaskExtensions.Forget(ShowNewUnlockEntriesGroupId(NewUnlockEntriesGroupId.Value));
			NewUnlockEntriesGroupId = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnlockLevelSequencePlayer = null;
		RoguelikeModel.Instance.ClearEntranceViewModel();
	}

	private void OnBtnBack()
	{
		InstanceDungeonEntranceController.Instance.RevertEntranceFlowStep();
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CInitEntriesPanel_003Ed__16))]
	private UniTask InitEntriesPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEntriesPanel_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEntriesPanel_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEntriesDescPanel_003Ed__17))]
	private UniTask InitEntriesDescPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEntriesDescPanel_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEntriesDescPanel_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnMultiplierChange(bool isAdd)
	{
		int currentEntriesGroupIndex = Vm.CurrentEntriesGroupIndex;
		Vm.CurrentEntriesGroupIndex += (isAdd ? 1 : (-1));
		if (currentEntriesGroupIndex != Vm.CurrentEntriesGroupIndex)
		{
			EntriesDescPanel.Refresh(Vm);
			EntriesPanel.Refresh(Vm);
			EntriesPanel.ScrollToGroup(Vm.EntriesDataGroupList[Vm.CurrentEntriesGroupIndex].Id);
		}
	}

	private void OnClickEntry(bool isSelect, RoguelikeEntryData data)
	{
		if (Vm.CurrentSelectEntryData != data && isSelect)
		{
			if (Vm.CurrentSelectEntryData != null)
			{
				Vm.CurrentSelectEntryData.SetEntryToggleState?.Invoke(arg1: false, arg2: false);
				Vm.CurrentSelectEntryData = null;
			}
			Vm.SetCurrentSelectEntryData(data);
			EntriesPanel.RefreshSelectEntry(Vm, data, isSwitch: true);
		}
	}

	[AsyncStateMachine(typeof(_003CShowNewUnlockEntriesGroupId_003Ed__20))]
	public UniTask ShowNewUnlockEntriesGroupId((int, int) groupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNewUnlockEntriesGroupId_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.groupId = groupId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNewUnlockEntriesGroupId_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleSelectPanel_003Ed__21))]
	private UniTask InitRoleSelectPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleSelectPanel_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleSelectPanel_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickRoleItemFunc(int index)
	{
		int selectRoleId = Vm.FormationIdList[index];
		Action<int> confirmFunction = (int roleId) =>
		{
			if (selectRoleId == roleId)
			{
				Vm.FormationIdList[index] = 0;
			}
			else
			{
				int value = selectRoleId;
				for (int i = 0; i < Vm.FormationIdList.Count; i++)
				{
					if (Vm.FormationIdList[i] == roleId)
					{
						Vm.FormationIdList[i] = value;
						break;
					}
				}
				Vm.FormationIdList[index] = roleId;
			}
			Vm.CacheRoleSelect();
			RoleSelectPanel.Refresh(Vm);
		};
		Func<int, string> getConfirmButtonTextCallBack = (int roleConfigId) =>
		{
			if (roleConfigId == 0)
			{
				return (string?)null;
			}
			if (selectRoleId == 0)
			{
				return "JoinText";
			}
			return (selectRoleId == roleConfigId) ? "GoDownText" : "ChangeText";
		};
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, selectRoleId, Vm.GetFormationRoleDataList(), confirmFunction, null, index + 1);
		teamRoleSelectViewData.FormationRoleList = Vm.FormationIdList.ToArray();
		teamRoleSelectViewData.IsNeedRevive = IsNeedRevive;
		teamRoleSelectViewData.GetConfirmButtonTextCallBack = getConfirmButtonTextCallBack;
		teamRoleSelectViewData.GetDetailButtonVisible = GetDetailButtonVisible;
		teamRoleSelectViewData.GetConfirmButtonEnableCallBack = CanJoinTeam;
		teamRoleSelectViewData.CanJoinTeam = CanJoinTeam;
		if (index != 0)
		{
			teamRoleSelectViewData.GetCustomSkillShowData = Vm.GetSupportCustomSkillShowData;
		}
		teamRoleSelectViewData.OverrideGridProxyCreate = () => new TeamRoleGridRoguelike();
		RoleController.Instance.OpenTeamRoleSelectView(teamRoleSelectViewData);
		if (Vm.ShowNewUnlockRole)
		{
			RoleSelectPanel.ShowNewUnlockRole(isShow: false);
			Vm.CacheNewUnlockRoleId();
		}
	}

	private bool IsNeedRevive(int roleConfigId)
	{
		if (RoleModel.Instance.GetRoleDataById(roleConfigId)?.IsTrialRole() != true && FormationModel.Instance.IsRoleDead(roleConfigId))
		{
			return true;
		}
		return false;
	}

	private bool GetDetailButtonVisible(int roleId)
	{
		return false;
	}

	private bool CanJoinTeam(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		bool? flag = roleDataById?.IsTrialRole();
		foreach (int formationId in Vm.FormationIdList)
		{
			RoleDataBase roleDataById2 = RoleModel.Instance.GetRoleDataById(formationId);
			if (roleDataById2 != null && roleDataById2.IsTrialRole() && roleDataById2.GetRoleId() == roleId)
			{
				return false;
			}
			if (roleDataById != null && flag == true && roleDataById.GetRoleId() == formationId)
			{
				return false;
			}
		}
		return true;
	}

	private void OnEnterInst()
	{
		Action action = () =>
		{
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		};
		if (Vm.FormationIdList[0] == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoguelikeInstEnterEmptyTips");
			return;
		}
		bool flag = false;
		foreach (int formationId in Vm.FormationIdList)
		{
			if (formationId == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeInstEnterConfirm);
			confirmBoxDataNew.FunctionMap[2] = action;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			action();
		}
	}
}
