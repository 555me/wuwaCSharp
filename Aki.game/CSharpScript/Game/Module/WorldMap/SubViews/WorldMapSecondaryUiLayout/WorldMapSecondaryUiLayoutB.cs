using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;

public class WorldMapSecondaryUiLayoutB : WorldMapSecondaryUi
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAutoPilotContext_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiLayoutB _003C_003E4__this;

		public WorldMapSecondaryUiContext layoutContext;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiLayoutB worldMapSecondaryUiLayoutB = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					worldMapSecondaryUiLayoutB.AutoPilotContext = new WorldMapSecondaryUiAutoPilotContext(layoutContext);
					worldMapSecondaryUiLayoutB.AutoPilotContext.SetCloseSecondaryUiFunction(worldMapSecondaryUiLayoutB.Close);
					worldMapSecondaryUiLayoutB.AutoPilotContext.SetDownStateBtnRoot(worldMapSecondaryUiLayoutB.GetItem(15));
					worldMapSecondaryUiLayoutB.AutoPilotContext.SetUiParent(worldMapSecondaryUiLayoutB.GetItem(14));
					worldMapSecondaryUiLayoutB.AutoPilotContext.RefreshPanelCallback = worldMapSecondaryUiLayoutB.RefreshPanel;
					UniTask val = worldMapSecondaryUiLayoutB.AutoPilotContext.InitAutoPilotUi();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAutoPilotContext_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapSecondaryUiLayoutB _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapSecondaryUiLayoutB worldMapSecondaryUiLayoutB = _003C_003E4__this;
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
						goto IL_0123;
					}
					val2 = ((WorldMapSecondaryUi)worldMapSecondaryUiLayoutB).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				worldMapSecondaryUiLayoutB.InitButtons();
				worldMapSecondaryUiLayoutB.MapTipsActivateTipPanel = new MapTipsActivateTipPanel();
				worldMapSecondaryUiLayoutB.InitLayoutContext();
				List<UniTask> list = new List<UniTask>();
				if (worldMapSecondaryUiLayoutB.LayoutContext != null)
				{
					list.Add(worldMapSecondaryUiLayoutB.InitAutoPilotContext(worldMapSecondaryUiLayoutB.LayoutContext));
				}
				list.Add(worldMapSecondaryUiLayoutB.MapTipsActivateTipPanel.CreateByActorAsync(((UActorComponent)worldMapSecondaryUiLayoutB.GetItem(16)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_0123;
				IL_0123:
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

	protected ButtonItem? LeftConfirmBtn;

	protected ButtonItem? RightConfirmBtn;

	protected ButtonItem? MiddleCenterBtn;

	protected WorldMapSecondaryUiContext? LayoutContext;

	protected WorldMapSecondaryUiAutoPilotContext? AutoPilotContext;

	protected MapTipsActivateTipPanel? MapTipsActivateTipPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = WorldMapDefine.SecondaryUiPanelComponentsRegisterInfoB;
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (10, new Action(OnDelBtnClick));
		BtnBindInfo = list;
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

	private void InitButtons()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		LeftConfirmBtn = new ButtonItem(GetItem(7));
		LeftConfirmBtn.SetFunction(OnLeftConfirmBtnClick);
		RightConfirmBtn = new ButtonItem(GetItem(8));
		RightConfirmBtn.SetFunction(OnRightConfirmBtnClick);
		MiddleCenterBtn = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(12)).RootUIComp));
		MiddleCenterBtn.SetFunction(OnMiddleCenterBtnClick);
	}

	private void InitLayoutContext()
	{
		LayoutContext = new WorldMapSecondaryUiContext();
		LayoutContext.TrackButtonItem = LeftConfirmBtn;
		LayoutContext.MapTipsActivateTipPanel = MapTipsActivateTipPanel;
	}

	[AsyncStateMachine(typeof(_003CInitAutoPilotContext_003Ed__10))]
	private UniTask InitAutoPilotContext(WorldMapSecondaryUiContext layoutContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAutoPilotContext_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.layoutContext = layoutContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAutoPilotContext_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootItem.SetRaycastTarget(false);
		SetDelBtnActive(active: false);
	}

	protected override void OnBeforeDestroy()
	{
		LeftConfirmBtn.Destroy();
		RightConfirmBtn.Destroy();
		MiddleCenterBtn.Destroy();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		MapTipsActivateTipPanel?.SetUiActive(visibility: false);
		AutoPilotContext?.SetMap(Map);
		AutoPilotContext?.SetDownStateBtnRootActive(isActive: true);
		AutoPilotContext?.SetAutoPilotNavBtnActive(isActive: false);
		AutoPilotContext?.RefreshAutoPilotTrackBtnGroup(isAutoPilotTrack: false);
	}

	protected virtual void OnLeftConfirmBtnClick(int index)
	{
	}

	protected virtual void OnRightConfirmBtnClick(int index)
	{
	}

	protected virtual void OnMiddleCenterBtnClick(int index)
	{
	}

	protected virtual void OnDelBtnClick()
	{
	}

	protected void SetDelBtnActive(bool active)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(active);
	}

	protected void SetDelBtnSelfInteractive(bool interactive)
	{
		((UUISelectableComponent)GetButton(10)).SetSelfInteractive(interactive);
	}

	protected override void OnAfterShowWorldMapSecondaryUi()
	{
		AutoPilotContext?.UpdateAutoPilotState();
	}

	private void RefreshPanel(MarkItem? selectedMarkItem = null)
	{
		OnRefreshPanel(selectedMarkItem);
	}

	protected virtual void OnRefreshPanel(MarkItem? selectedMarkItem = null)
	{
	}
}
