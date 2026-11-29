using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUiSet.View;

public class EditMobileBattleView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializePanel_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditMobileBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditMobileBattleView editMobileBattleView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					IReadOnlyDictionary<int, BattleUiSetPanelData> panelDataMap = BattleUiSetModel.Instance.GetPanelDataMap();
					UActorComponent componentByClass = ((AActor)editMobileBattleView.RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
					TArray<AActor> components = ((ULGUIComponentsRegistry)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null)).Components;
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < components.Num(); i++)
					{
						AActor val = components.Get(i);
						if (val != null && ((AUIBaseActor)((val is AUIBaseActor) ? val : null)).GetUIItem().IsUIActiveSelf() && panelDataMap.TryGetValue(i, out var value))
						{
							PanelParams parameters = new PanelParams
							{
								PanelData = value,
								BattleViewBaseActor = editMobileBattleView.RootActor
							};
							EditMobileBattleViewPanel editMobileBattleViewPanel = new EditMobileBattleViewPanel();
							UniTask item = editMobileBattleViewPanel.CreateThenShowByActorAsync(val, parameters);
							list.Add(item);
							editMobileBattleView.PanelMap[i] = editMobileBattleViewPanel;
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializePanel_003Ed__4>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditMobileBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditMobileBattleView editMobileBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = editMobileBattleView.InitializePanel();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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

	private readonly Dictionary<int, EditMobileBattleViewPanel> PanelMap = new Dictionary<int, EditMobileBattleViewPanel>();

	public EditMobileBattleView(UUIItem parentItem)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiView_FightEdit", parentItem));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		BattleUiSetModel instance = BattleUiSetModel.Instance;
		foreach (BattleUiSetPanelItemData value in instance.GetPanelItemDataMap().Values)
		{
			if (value.IsDefaultSelected)
			{
				instance.SetPanelItemSelected(value);
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitializePanel_003Ed__4))]
	private UniTask InitializePanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializePanel_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializePanel_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetAllPanelItem()
	{
		foreach (EditMobileBattleViewPanel value in PanelMap.Values)
		{
			value.ResetAllPanelItem();
		}
	}

	public void SavePanelItem()
	{
		foreach (EditMobileBattleViewPanel value in PanelMap.Values)
		{
			value.SavePanelItem();
		}
	}

	public EditMobileBattleViewPanel? GetPanel(int panelIndex)
	{
		return PanelMap.GetValueOrDefault(panelIndex);
	}

	public EditMobileBattleViewPanelItem? GetPanelItem(BattleUiSetPanelItemData panelItemData)
	{
		if (!PanelMap.TryGetValue(panelItemData.PanelIndex, out EditMobileBattleViewPanel value))
		{
			return null;
		}
		return value.GetPanelItem(panelItemData.PanelItemIndex);
	}

	public void RefreshHierarchyIndex()
	{
		foreach (EditMobileBattleViewPanel value in PanelMap.Values)
		{
			if (value.PanelData != null)
			{
				int hierarchyIndex = value.GetRootItem().GetHierarchyIndex();
				value.RefreshHierarchyIndex(hierarchyIndex);
			}
		}
	}

	public bool IsAnyItemOverlap(UUIItem item)
	{
		foreach (EditMobileBattleViewPanel value in PanelMap.Values)
		{
			if (value.IsAnyItemOverlap(item))
			{
				return true;
			}
		}
		return false;
	}
}
