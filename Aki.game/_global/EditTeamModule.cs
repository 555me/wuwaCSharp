using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class EditTeamModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Scroll = 0;

		public const int ScrollItem = 1;

		public const int TitleItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditTeamModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditTeamModule editTeamModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = editTeamModule.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)editTeamModule.GetItem(1)).GetOwner();
					editTeamModule.LoopScroll = new LoopScrollView<EditTeamItem, EditTeamData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), editTeamModule.InitScrollItem, isAsync: true);
					UniTask val = editTeamModule.LoopScroll?.RefreshByDataAsync(editTeamModule.DataList, keepContentPosition: false, playGridAnim: true) ?? UniTask.CompletedTask;
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CRefreshEditTeamModule_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditTeamModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditTeamModule editTeamModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = editTeamModule.LoopScroll?.RefreshByDataAsync(editTeamModule.DataList, keepContentPosition: false, playGridAnim: true) ?? UniTask.CompletedTask;
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEditTeamModule_003Ed__8>(ref val2, ref this);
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

	protected LoopScrollView<EditTeamItem, EditTeamData>? LoopScroll;

	protected TEditTeamClick OnClickEvent;

	protected TEditTeamCanExecuteChange? CanExecuteChange;

	protected TEditTeamItemSelected? IsItemSelected;

	protected List<EditTeamData> DataList = new List<EditTeamData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshEditTeamModule_003Ed__8))]
	public UniTask RefreshEditTeamModule()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEditTeamModule_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEditTeamModule_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private EditTeamItem InitScrollItem()
	{
		EditTeamItem editTeamItem = new EditTeamItem();
		editTeamItem.SetClickEvent(OnClickEvent);
		editTeamItem.SetCanExecuteChange(CanExecuteChange);
		editTeamItem.SetIsItemSelected(IsItemSelected);
		return editTeamItem;
	}

	public void SetClickEvent(TEditTeamClick onClickEvent)
	{
		OnClickEvent = onClickEvent;
	}

	public void SetCanExecuteChange(TEditTeamCanExecuteChange? canExecuteChange)
	{
		CanExecuteChange = canExecuteChange;
	}

	public void SetIsItemSelected(TEditTeamItemSelected? isItemSelected)
	{
		IsItemSelected = isItemSelected;
	}

	public void SelectEditTeamItem(int index, bool fireEvent = false)
	{
		LoopScroll?.SelectGridProxy(index, fireEvent);
	}

	public void SetEditTeamDataList(List<EditTeamData> dataList)
	{
		DataList = dataList;
	}

	public int GetDataLength()
	{
		return DataList.Count;
	}

	public int GetSelectGridIndex()
	{
		int selectedGridIndex = LoopScroll.GetSelectedGridIndex();
		if (selectedGridIndex != -1)
		{
			return selectedGridIndex;
		}
		return 0;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "Helper".ToString())
		{
			int num = -1;
			for (int i = 0; i < DataList.Count; i++)
			{
				if (DataList[i].GetTeamDataUnLockState() == EEditTeamDataUnLockState.TaskUnFinish)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return null;
			}
			UUIItem val = LoopScroll?.GetGrid(num);
			if (val == null)
			{
				return null;
			}
			LoopScroll?.ScrollToGridIndex(num);
			return new UUIItem[2] { val, val };
		}
		if (text == "Delegation".ToString() || text == "HelperFirst".ToString())
		{
			UUIItem val2 = LoopScroll?.GetGrid(0);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}

	public void SetTitleItemActive(bool value)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}
}
