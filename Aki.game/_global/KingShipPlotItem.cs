using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class KingShipPlotItem : UiPanelBase
{
	private class EKingShipPlotItemDefine
	{
		public const int NpcName = 0;

		public const int NpcTitle = 1;

		public const int Content = 2;

		public const int LineItem = 3;

		public const int PlotItem = 4;

		public const int LeftPoint = 5;

		public const int RightPoint = 6;

		public const int CenterPoint = 7;

		public const int TextScrollView = 8;

		public const int OptionPanel = 9;

		public const int OptionLayout = 10;

		public const int OptionItem = 11;

		public const int OptionLimitBar = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyPortraitItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KingShipPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KingShipPlotItem kingShipPlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kingShipPlotItem.CommonLogic.DestroyPortraitItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyPortraitItem_003Ed__11>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KingShipPlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KingShipPlotItem kingShipPlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kingShipPlotItem.MaskButton = new DynamicMaskButton();
					kingShipPlotItem.MaskButton.SetButtonFunction(kingShipPlotItem.OnMaskBtnClick);
					UniTask val = kingShipPlotItem.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				kingShipPlotItem.MaskButton.GetRootItem().SetAsFirstHierarchy();
				kingShipPlotItem.MaskButton.SetUiActive(visibility: true);
				UUIScrollViewComponent scrollView = kingShipPlotItem.GetScrollView(8);
				if (scrollView != null)
				{
					scrollView.SetCanScroll(false);
				}
				if (scrollView != null)
				{
					scrollView.SetRayCastTargetForScrollView(false);
				}
				kingShipPlotItem.CommonLogic = new PlotTextCommonLogic(kingShipPlotItem.GetItem(4), kingShipPlotItem.GetText(0), kingShipPlotItem.GetText(1), kingShipPlotItem.GetText(2), kingShipPlotItem.GetItem(3), scrollView);
				((ULGUIBehaviour)kingShipPlotItem.GetSlider(12)).GetRootComponent().SetUIActive(false);
				kingShipPlotItem.GetItem(9).SetUIActive(false);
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

	private List<ITalkItem> PlotDataList = new List<ITalkItem>();

	private int CurrentShowPlotIndex;

	private DynamicMaskButton? MaskButton;

	private PlotTextCommonLogic? CommonLogic;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIScrollViewComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUILayoutBase)),
			(11, typeof(UUIItem)),
			(12, typeof(UUISliderComponent))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshPlot(List<string> flowId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		PlotDataList.Clear();
		CurrentShowPlotIndex = 0;
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowId[0], int.Parse(flowId[1]), int.Parse(flowId[2]));
		if (flowStateActions != null)
		{
			foreach (ActionInfo item in flowStateActions)
			{
				if ((int)item.Name != 85)
				{
					continue;
				}
				foreach (ITalkItem talkItem in ((ShowTalk)item.Params).TalkItems)
				{
					PlotDataList.Add(talkItem);
				}
			}
		}
		ShowPlot();
	}

	public void ShowPlot()
	{
		int count = PlotDataList.Count;
		if (CurrentShowPlotIndex >= count)
		{
			MaskButton?.SetUiActive(visibility: false);
			UiManager.Instance.CloseView(EUiViewName.KingShipPlotView);
		}
		else
		{
			ITalkItem inPlotSubtitleInfo = PlotDataList[CurrentShowPlotIndex];
			CommonLogic?.UpdatePlotSubtitle(inPlotSubtitleInfo);
		}
	}

	private void OnMaskBtnClick()
	{
		CurrentShowPlotIndex++;
		ShowPlot();
		AudioSystem.Instance.PostEvent("play_ui_ia_com_confirm");
	}

	protected override void OnBeforeDestroy()
	{
		MaskButton?.Destroy();
		CommonLogic?.Clear();
	}

	[AsyncStateMachine(typeof(_003CDestroyPortraitItem_003Ed__11))]
	public UniTask DestroyPortraitItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyPortraitItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyPortraitItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
