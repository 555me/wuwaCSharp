using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineSelectPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineSelectPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineSelectPanel questMultiLineSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					questMultiLineSelectPanel.LeftNormalItem = new QuestMultiLineNormalItem();
					list.Add(questMultiLineSelectPanel.LeftNormalItem.CreateByActorAsync(((UActorComponent)questMultiLineSelectPanel.GetItem(1)).GetOwner()));
					questMultiLineSelectPanel.RightNormalItem = new QuestMultiLineNormalItem();
					list.Add(questMultiLineSelectPanel.RightNormalItem.CreateByActorAsync(((UActorComponent)questMultiLineSelectPanel.GetItem(3)).GetOwner()));
					questMultiLineSelectPanel.LeftSelectItem = new QuestMultiLineSelectItem();
					list.Add(questMultiLineSelectPanel.LeftSelectItem.CreateByActorAsync(((UActorComponent)questMultiLineSelectPanel.GetItem(2)).GetOwner()));
					questMultiLineSelectPanel.RightSelectItem = new QuestMultiLineSelectItem();
					list.Add(questMultiLineSelectPanel.RightSelectItem.CreateByActorAsync(((UActorComponent)questMultiLineSelectPanel.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private Action<int, int>? ClickFunction;

	private Action<int, int>? EnsureFunction;

	private QuestMultiLineBranchPageData? BranchPageData;

	private QuestMultiLineNormalItem? LeftNormalItem;

	private QuestMultiLineNormalItem? RightNormalItem;

	private QuestMultiLineSelectItem? LeftSelectItem;

	private QuestMultiLineSelectItem? RightSelectItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AdjustItemsWidth();
	}

	private void AdjustItemsWidth()
	{
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(6);
		if (item == null || item2 == null)
		{
			return;
		}
		float num = item.GetWidth() - item2.GetWidth();
		if (num <= 0f)
		{
			return;
		}
		float num2 = num / 2f;
		int[] array = new int[4] { 1, 2, 3, 4 };
		foreach (int name in array)
		{
			UUIItem item3 = GetItem(name);
			if (item3 != null)
			{
				item3.SetWidth(item3.GetWidth() + num2);
			}
		}
	}

	public void RefreshPanel(QuestMultiLineTimePointData timePoint)
	{
		ResetButton();
		QuestMultiLineBranchPageData branchPageData = timePoint.BranchPageData;
		if (branchPageData != null)
		{
			BranchPageData = branchPageData;
			List<QuestMultiLineBranchData> list = branchPageData.BranchData ?? new List<QuestMultiLineBranchData>();
			if (list.Count != 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("pageId", branchPageData.Id);
				buffer[1] = ("count", list.Count);
				instance.Error((ELogModule)344, (ELogAuthor)106, "QuestMultiLineSelectPanel: 分线数据数量异常，应为2条", (ReadOnlySpan<(string, object)>)buffer);
			}
			QuestMultiLineBranchData branchData = list[0];
			QuestMultiLineBranchData branchData2 = list[1];
			LeftNormalItem.RefreshItem(branchData);
			LeftNormalItem.SetClickFunction(OnClickItem);
			LeftSelectItem.RefreshItem(branchData);
			LeftSelectItem.SetClickFunction(OnClickEnsure);
			RightNormalItem.RefreshItem(branchData2);
			RightNormalItem.SetClickFunction(OnClickItem);
			RightSelectItem.RefreshItem(branchData2);
			RightSelectItem.SetClickFunction(OnClickEnsure);
		}
	}

	public void RefreshButton(int branchId)
	{
		bool flag = branchId == BranchPageData.BranchData[0].BranchId;
		bool flag2 = branchId == BranchPageData.BranchData[1].BranchId;
		LeftNormalItem.SetUiActive(!flag);
		LeftSelectItem.SetUiActive(flag);
		RightNormalItem.SetUiActive(!flag2);
		RightSelectItem.SetUiActive(flag2);
	}

	public void SetClickFunction(Action<int, int> clickFunction)
	{
		ClickFunction = clickFunction;
	}

	public void SetEnsureFunction(Action<int, int> clickFunction)
	{
		EnsureFunction = clickFunction;
	}

	private void ResetButton()
	{
		LeftNormalItem.SetUiActive(visibility: true);
		LeftNormalItem.ResetFinishIcon();
		LeftSelectItem.SetUiActive(visibility: false);
		RightNormalItem.SetUiActive(visibility: true);
		RightNormalItem.ResetFinishIcon();
		RightSelectItem.SetUiActive(visibility: false);
	}

	private void OnClickItem(int branchId)
	{
		RefreshButton(branchId);
		ClickFunction?.Invoke(BranchPageData.Id, branchId);
	}

	private void OnClickEnsure(int branchId)
	{
		EnsureFunction?.Invoke(BranchPageData.Id, branchId);
	}
}
