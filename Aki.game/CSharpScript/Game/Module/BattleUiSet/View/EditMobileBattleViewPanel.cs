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

public class EditMobileBattleViewPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializePanelItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditMobileBattleViewPanel _003C_003E4__this;

		public BattleUiSetPanelData panelData;

		public AUIBaseActor battleViewBaseActor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditMobileBattleViewPanel editMobileBattleViewPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					editMobileBattleViewPanel.PanelData = panelData;
					editMobileBattleViewPanel.BattleViewBaseActor = battleViewBaseActor;
					UActorComponent componentByClass = ((AActor)editMobileBattleViewPanel.RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
					editMobileBattleViewPanel.LguiComponentsRegistry = (ULGUIComponentsRegistry?)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
					List<UniTask> list = new List<UniTask>();
					IReadOnlyDictionary<int, BattleUiSetPanelItemData> readOnlyDictionary = panelData?.GetPanelItemDataMap();
					BattleUiSetPanelData battleUiSetPanelData = panelData;
					if (battleUiSetPanelData != null && battleUiSetPanelData.IsOnlyPanelEdit)
					{
						BattleUiSetPanelItemData panelItemData = readOnlyDictionary[-1];
						PanelItemParams parameters = new PanelItemParams
						{
							PanelItemData = panelItemData,
							PanelItem = editMobileBattleViewPanel.RootItem,
							BattleViewBaseActor = editMobileBattleViewPanel.BattleViewBaseActor
						};
						EditMobileBattleViewPanelItem editMobileBattleViewPanelItem = new EditMobileBattleViewPanelItem();
						UniTask item = editMobileBattleViewPanelItem.CreateThenShowByActorAsync((AActor)(object)editMobileBattleViewPanel.RootActor, parameters);
						list.Add(item);
						editMobileBattleViewPanel.PanelItemMap[-1] = editMobileBattleViewPanelItem;
					}
					else
					{
						TArray<AActor> components = editMobileBattleViewPanel.LguiComponentsRegistry.Components;
						for (int i = 0; i < components.Num(); i++)
						{
							AActor val = components.Get(i);
							if (val != null && ((AUIBaseActor)((val is AUIBaseActor) ? val : null)).GetUIItem().IsUIActiveSelf() && val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass())) is ULGUIComponentsRegistry)
							{
								BattleUiSetPanelItemData panelItemData2 = ((readOnlyDictionary != null) ? readOnlyDictionary.GetValueOrDefault(i) : null);
								PanelItemParams parameters2 = new PanelItemParams
								{
									PanelItemData = panelItemData2,
									PanelItem = editMobileBattleViewPanel.RootItem,
									BattleViewBaseActor = editMobileBattleViewPanel.BattleViewBaseActor
								};
								EditMobileBattleViewPanelItem editMobileBattleViewPanelItem2 = new EditMobileBattleViewPanelItem();
								UniTask item2 = editMobileBattleViewPanelItem2.CreateThenShowByActorAsync(val, parameters2);
								list.Add(item2);
								editMobileBattleViewPanel.PanelItemMap[i] = editMobileBattleViewPanelItem2;
							}
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializePanelItem_003Ed__6>(ref val3, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditMobileBattleViewPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditMobileBattleViewPanel editMobileBattleViewPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!(editMobileBattleViewPanel.OpenParam is PanelParams panelParams))
					{
						throw new InvalidCastException();
					}
					UniTask val = editMobileBattleViewPanel.InitializePanelItem(panelParams.PanelData, panelParams.BattleViewBaseActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private AUIBaseActor? BattleViewBaseActor;

	public BattleUiSetPanelData? PanelData;

	private readonly Dictionary<int, EditMobileBattleViewPanelItem> PanelItemMap = new Dictionary<int, EditMobileBattleViewPanelItem>();

	private ULGUIComponentsRegistry? LguiComponentsRegistry;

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

	protected override void OnBeforeDestroy()
	{
		LguiComponentsRegistry = null;
		PanelData = null;
		BattleViewBaseActor = null;
		PanelItemMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CInitializePanelItem_003Ed__6))]
	private UniTask InitializePanelItem(BattleUiSetPanelData? panelData, AUIBaseActor battleViewBaseActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializePanelItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panelData = panelData;
		obj.battleViewBaseActor = battleViewBaseActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializePanelItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetAllPanelItem()
	{
		foreach (EditMobileBattleViewPanelItem value in PanelItemMap.Values)
		{
			if (value.PanelItemData != null)
			{
				value.Reset();
			}
		}
	}

	public void SavePanelItem()
	{
		foreach (EditMobileBattleViewPanelItem value in PanelItemMap.Values)
		{
			value.OnSave();
		}
	}

	public EditMobileBattleViewPanelItem? GetPanelItem(int panelItemIndex)
	{
		return PanelItemMap.GetValueOrDefault(panelItemIndex);
	}

	public void RefreshHierarchyIndex(int panelHierarchyIndex)
	{
		foreach (EditMobileBattleViewPanelItem value in PanelItemMap.Values)
		{
			BattleUiSetPanelItemData panelItemData = value.PanelItemData;
			if (panelItemData != null)
			{
				UUIItem rootItem = value.GetRootItem();
				panelItemData.EditorHierarchyIndex = rootItem.GetHierarchyIndex();
			}
		}
	}

	public bool IsAnyItemOverlap(UUIItem item)
	{
		TArray<AActor> components = LguiComponentsRegistry.Components;
		for (int i = 0; i < components.Num(); i++)
		{
			EditMobileBattleViewPanelItem panelItem = GetPanelItem(i);
			if (panelItem == null)
			{
				continue;
			}
			BattleUiSetPanelItemData panelItemData = panelItem.PanelItemData;
			if (panelItemData != null && !panelItemData.IsCheckOverlap)
			{
				continue;
			}
			AActor val = components.Get(i);
			AUIBaseActor val2 = (AUIBaseActor)(object)((val is AUIBaseActor) ? val : null);
			if (val2 != null)
			{
				UUIItem uIItem = val2.GetUIItem();
				if (uIItem.IsUIActiveInHierarchy() && uIItem.IsRaycastTarget() && uIItem != item && uIItem.GetOverlapWith(item))
				{
					return true;
				}
			}
		}
		return false;
	}
}
