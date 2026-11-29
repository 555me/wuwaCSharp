using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.RecallQuest.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RecallQuest.Views;

public class RecallTopPanel : BattleVisibleChildView
{
	private class EComponentDefine
	{
		public const int SettingBtn = 0;

		public const int PhotoBtn = 1;

		public const int TimeBtn = 2;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public EFunctionType? functionType;

		internal void _003CNewBattleEntranceButton_003Eb__0()
		{
			FunctionController.Instance.OpenFunctionRelateView(functionType.Value);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RecallTopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RecallTopPanel recallTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					recallTopPanel.InitChildType(EBattleUiChild.TopButton);
					recallTopPanel.FunctionIndexMap.Clear();
					recallTopPanel.FunctionIndexMap[10049] = 1;
					recallTopPanel.FunctionIndexMap[10018] = 2;
					recallTopPanel.ButtonList = new List<BattleEntranceButton>();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						recallTopPanel.NewFunctionButton(10019),
						recallTopPanel.NewFunctionButton(10049),
						recallTopPanel.NewFunctionButton(10018)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CNewBattleEntranceButton_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleEntranceButton> _003C_003Et__builder;

		public EFunctionType? functionType;

		public ERedDotName? redDotName;

		public EBattleUiChild childType;

		public bool hideInGamepad;

		public bool hideByRoleConfig;

		public UUIItem uiItem;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		public RecallTopPanel _003C_003E4__this;

		private BattleEntranceButton _003Cbutton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RecallTopPanel recallTopPanel = _003C_003E4__this;
			BattleEntranceButton result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass9_0();
					_003C_003E8__1.functionType = functionType;
					EntranceButtonParameter param = new EntranceButtonParameter
					{
						RedDotName = redDotName,
						FunctionType = _003C_003E8__1.functionType,
						ChildType = childType,
						HideInGamepad = hideInGamepad,
						HideByRoleConfig = hideByRoleConfig
					};
					_003Cbutton_003E5__2 = new BattleEntranceButton();
					UniTask val = _003Cbutton_003E5__2.NewByRootActorAsync(((UActorComponent)uiItem).GetOwner(), param);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBattleEntranceButton_003Ed__9>(ref val2, ref this);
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
				_003Cbutton_003E5__2.BindOnClicked(() =>
				{
					FunctionController.Instance.OpenFunctionRelateView(_003C_003E8__1.functionType.Value);
				});
				recallTopPanel.ButtonList.Add(_003Cbutton_003E5__2);
				recallTopPanel.FunctionMap[(int)_003C_003E8__1.functionType.Value] = _003Cbutton_003E5__2;
				result = _003Cbutton_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cbutton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cbutton_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNewFunctionButton_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RecallTopPanel _003C_003E4__this;

		public int functionId;

		private Awaiter<BattleEntranceButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RecallTopPanel recallTopPanel = _003C_003E4__this;
			try
			{
				Awaiter<BattleEntranceButton> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				if (recallTopPanel.FunctionIndexMap.ContainsKey(functionId))
				{
					int name = recallTopPanel.FunctionIndexMap[functionId];
					UUIItem item = recallTopPanel.GetItem(name);
					val = recallTopPanel.NewBattleEntranceButton(item, null, (EFunctionType)functionId, hideInGamepad: true, hideByRoleConfig: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleEntranceButton>, _003CNewFunctionButton_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				goto end_IL_000e;
				IL_00b7:
				val.GetResult();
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

	private readonly Dictionary<int, int> FunctionIndexMap = new Dictionary<int, int>();

	private readonly Dictionary<int, BattleEntranceButton> FunctionMap = new Dictionary<int, BattleEntranceButton>();

	private List<BattleEntranceButton>? ButtonList;

	private List<int>? CurrentShowFunctionIds;

	private bool EventListenState;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__7))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewFunctionButton_003Ed__8))]
	private UniTask NewFunctionButton(int functionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFunctionButton_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.functionId = functionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFunctionButton_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleEntranceButton_003Ed__9))]
	private UniTask<BattleEntranceButton> NewBattleEntranceButton(UUIItem uiItem, ERedDotName? redDotName = null, EFunctionType? functionType = null, bool hideInGamepad = false, bool hideByRoleConfig = true, EBattleUiChild childType = EBattleUiChild.TopButton)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleEntranceButton_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleEntranceButton>.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.redDotName = redDotName;
		obj.functionType = functionType;
		obj.hideInGamepad = hideInGamepad;
		obj.hideByRoleConfig = hideByRoleConfig;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleEntranceButton_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowBattleChildView()
	{
		AddEvents();
		RefreshButtonState();
	}

	protected override void OnHideBattleChildView()
	{
		RemoveEvents();
	}

	private void AddEvents()
	{
		if (!EventListenState)
		{
			EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
			EventListenState = true;
		}
	}

	private void RemoveEvents()
	{
		if (EventListenState)
		{
			EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
			EventListenState = false;
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 3)
		{
			bool flag = false;
			if (RecallQuestModel.Instance.GetCurrentRecallFunctionIds().Count != CurrentShowFunctionIds?.Count)
			{
				flag = true;
			}
			if (flag)
			{
				RefreshButtonState();
			}
		}
	}

	private void RefreshButtonState()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (ButtonList == null)
		{
			return;
		}
		foreach (BattleEntranceButton button in ButtonList)
		{
			button.SetVisible(0, bVisible: false);
			button.HideBattleVisibleChildView();
		}
		List<int> list = (CurrentShowFunctionIds = RecallQuestModel.Instance.GetCurrentRecallFunctionIds());
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			Nullable recallFunctionConfig = RecallQuestConfig.Instance.GetRecallFunctionConfig(item);
			Dictionary<int, BattleEntranceButton> functionMap = FunctionMap;
			RecallFunction value = recallFunctionConfig.Value;
			if (functionMap.TryGetValue(value.FunctionId, out BattleEntranceButton value2))
			{
				value2.SetVisible(0, bVisible: true);
				value2.ShowBattleVisibleChildView();
			}
		}
	}
}
