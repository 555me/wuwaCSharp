using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridEventView(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateComponentChoice_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int stepId;

		public MapRogueGridEventView _003C_003E4__this;

		public IList<EventOption> options;

		private GridEventChoice _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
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
						goto IL_013a;
					}
					_003Ccomponent_003E5__2 = new GridEventChoice(stepId);
					_003Ccomponent_003E5__2.CanInteractCallback = mapRogueGridEventView.CanInteractCallback;
					_003Ccomponent_003E5__2.ExecuteStep = mapRogueGridEventView.ExecuteStep;
					mapRogueGridEventView.StepItemList.Add(_003Ccomponent_003E5__2);
					val2 = _003Ccomponent_003E5__2.CreateByResourceIdAsync("UiItem_RandomEventChoose", mapRogueGridEventView.GetParentItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateComponentChoice_003Ed__42>(ref val, ref this);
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
				val2 = _003Ccomponent_003E5__2.Refresh(options);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateComponentChoice_003Ed__42>(ref val, ref this);
					return;
				}
				goto IL_013a;
				IL_013a:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CCreateComponentDesc_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int stepId;

		public MapRogueGridEventView _003C_003E4__this;

		private GridEventCompDesc _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ccomponent_003E5__2 = new GridEventCompDesc(stepId);
					_003Ccomponent_003E5__2.CanInteractCallback = mapRogueGridEventView.CanInteractCallback;
					mapRogueGridEventView.StepItemList.Add(_003Ccomponent_003E5__2);
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync("UiItem_RandomEventDesc", mapRogueGridEventView.GetParentItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateComponentDesc_003Ed__43>(ref val2, ref this);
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
				_003Ccomponent_003E5__2.Refresh(mapRogueGridEventView.AutoState);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CCreateComponentEnding_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int stepId;

		public MapRogueGridEventView _003C_003E4__this;

		private GridEventCompEnding _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ccomponent_003E5__2 = new GridEventCompEnding(stepId);
					_003Ccomponent_003E5__2.CanInteractCallback = mapRogueGridEventView.CanInteractCallback;
					mapRogueGridEventView.StepItemList.Add(_003Ccomponent_003E5__2);
					UniTask val = _003Ccomponent_003E5__2.CreateByResourceIdAsync("UiItem_RandomEventEnd", mapRogueGridEventView.GetParentItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateComponentEnding_003Ed__44>(ref val2, ref this);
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
				_003Ccomponent_003E5__2.Refresh();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CInitCaption_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGridEventView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueGridEventView.CaptionItem = new PopupCaptionItem();
					UniTask val = mapRogueGridEventView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mapRogueGridEventView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__20>(ref val2, ref this);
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
				mapRogueGridEventView.CaptionItem.SetCloseCallBack(mapRogueGridEventView.OnBackBtnClick);
				mapRogueGridEventView.CaptionItem.SetCurrencyItemList(new int[1] { MapRogueModel.Instance.GetRogueCurrencyItemId() });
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGridEventView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueGridEventView.OpIncId = (int)mapRogueGridEventView.OpenParam;
					mapRogueGridEventView.OpData = MapRogueModel.Instance.GetOpData(mapRogueGridEventView.OpIncId) as MapRogueOpGridEvent;
					mapRogueGridEventView.OpData.EventStepUpdateFunc = mapRogueGridEventView.OnGridEventStepUpdate;
					((ULGUIBehaviour)mapRogueGridEventView.GetButton(8)).RootUIComp.Get().SetUIActive(false);
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = mapRogueGridEventView.GetScrollViewWithScrollbar(2);
					((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)mapRogueGridEventView.OnPointerBeginDragCallBack);
					((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)mapRogueGridEventView.OnPointerEndDragCallBack);
					mapRogueGridEventView.GetItem(5).SetUIActive(false);
					mapRogueGridEventView.GetItem(6).SetUIActive(false);
					List<UniTask> list = new List<UniTask> { mapRogueGridEventView.InitCaption() };
					if (mapRogueGridEventView.OpData.IsInPlot)
					{
						list.Add(mapRogueGridEventView.StepStart(mapRogueGridEventView.OpData.CurrentStepId));
					}
					mapRogueGridEventView.PanelLv = new MapRoguePanelLv();
					list.Add(mapRogueGridEventView.PanelLv.CreateThenShowByActorAsync(((UActorComponent)mapRogueGridEventView.GetItem(13)).GetOwner()));
					mapRogueGridEventView.MoodBar = new MapRogueMoodBar();
					list.Add(mapRogueGridEventView.MoodBar.CreateThenShowByResourceIdAsync("UiItem_MoodBar", mapRogueGridEventView.GetItem(12)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				Nullable rogueEventPlotById = MapRogueConfig.Instance.GetRogueEventPlotById(mapRogueGridEventView.OpData.CurrentPlotId);
				if (rogueEventPlotById.HasValue)
				{
					PopupCaptionItem? captionItem = mapRogueGridEventView.CaptionItem;
					RogueResEventPlot value = rogueEventPlotById.Value;
					captionItem.SetTitleLocalText(value.Title);
				}
				mapRogueGridEventView.UpdateBg(mapRogueGridEventView.OpData.CurrentPlotBgId, needAnim: false);
				mapRogueGridEventView.UpdateBgm(mapRogueGridEventView.OpData.CurrentPlotBgmId);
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
	private struct _003CStepStart_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int stepId;

		public MapRogueGridEventView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEventView mapRogueGridEventView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem val3;
				switch (num)
				{
				default:
					if (stepId != 0)
					{
						Nullable rogueEventStepById = MapRogueConfig.Instance.GetRogueEventStepById(stepId);
						if (rogueEventStepById.HasValue)
						{
							mapRogueGridEventView.ViewState = EViewState.Wait;
							((ULGUIBehaviour)mapRogueGridEventView.GetButton(8)).RootUIComp.Get().SetUIActive(true);
							RogueResEventStep value = rogueEventStepById.Value;
							switch (value.Type)
							{
							case 1:
								break;
							case 2:
								goto IL_0193;
							case 3:
								goto IL_0212;
							case 4:
								goto IL_022b;
							default:
								goto IL_029c;
							}
							val2 = mapRogueGridEventView.CreateComponentDesc(stepId);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStepStart_003Ed__48>(ref val, ref this);
								return;
							}
							goto IL_0133;
						}
						Log.Instance.Error((ELogModule)221, (ELogAuthor)38, "[MapRogue] 无法查询到对应步骤,结束执行", new ReadOnlySpan<(string, object)>(("StepId", (object)stepId)));
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0293;
					}
					IL_0212:
					mapRogueGridEventView.AutoState = false;
					mapRogueGridEventView.ExecuteStep(stepId, 0);
					break;
					IL_0193:
					mapRogueGridEventView.AutoState = false;
					val2 = mapRogueGridEventView.CreateComponentChoice(stepId, mapRogueGridEventView.OpData.CurrentOptions);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStepStart_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_0206;
					IL_0133:
					val.GetResult();
					if (!mapRogueGridEventView.AutoState)
					{
						mapRogueGridEventView.GetItem(5).SetUIActive(true);
						mapRogueGridEventView.GetItem(6).SetUIActive(false);
						break;
					}
					val3 = mapRogueGridEventView.GetCurrentStepItem()?.GetOriginalItem();
					if (val3 != null)
					{
						mapRogueGridEventView.ScrollToBottom(val3);
					}
					mapRogueGridEventView.ExecuteStep(stepId, 0);
					goto end_IL_000e;
					IL_029c:
					mapRogueGridEventView.AutoState = false;
					Log.Instance.Error((ELogModule)221, (ELogAuthor)38, "[MapRogue] 步骤类型生成错误", new ReadOnlySpan<(string, object)>(("StepId", (object)stepId)));
					break;
					IL_022b:
					mapRogueGridEventView.AutoState = false;
					val2 = mapRogueGridEventView.CreateComponentEnding(stepId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStepStart_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_0293;
					IL_0206:
					val.GetResult();
					break;
					IL_0293:
					val.GetResult();
					break;
				}
				UUIItem val4 = mapRogueGridEventView.GetCurrentStepItem()?.GetOriginalItem();
				if (val4 != null)
				{
					mapRogueGridEventView.ScrollToBottom(val4);
				}
				mapRogueGridEventView.ViewState = EViewState.Anim;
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

	private const string SPINE_DEFAULT_ANIM_NAME = "idle";

	private int TempMood;

	private PopupCaptionItem? CaptionItem;

	private MapRoguePanelLv? PanelLv;

	private MapRogueMoodBar? MoodBar;

	private readonly List<IEventStepItem> StepItemList = new List<IEventStepItem>();

	private EViewState ViewStateInternal;

	private bool VisibleState = true;

	protected bool AutoState;

	private int OpIncId;

	protected MapRogueOpGridEvent? OpData;

	protected int CurrentBgId;

	protected int CurrentBgmId;

	private bool IsDragging;

	protected EViewState ViewState
	{
		get
		{
			return ViewStateInternal;
		}
		set
		{
			if (ViewStateInternal != value)
			{
				ViewStateInternal = value;
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(USpineSkeletonAnimationComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(SetVisible)),
			(8, new Action(OnMaskBtnClick)),
			(9, new Action(SetAuto))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshLv(needAnim: false);
		RefreshMood(needAnim: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
		EventSystem.Instance.Add<int>(EEventName.RogueResTeamLvChange, OnRogueResTeamLvChange);
		EventSystem.Instance.Add<int, int, int>(EEventName.RogueResMoodChange, OnRogueResMoodChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.RogueResTeamLvChange, (Delegate)new Action<int>(OnRogueResTeamLvChange));
		EventSystem.Instance.Remove(EEventName.RogueResMoodChange, (Delegate)new Action<int, int, int>(OnRogueResMoodChange));
	}

	protected override void OnBeforeDestroy()
	{
		if (OpData != null)
		{
			OpData.EventStepUpdateFunc = null;
			OpData = null;
		}
		StepItemList.Clear();
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__20))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetVisible()
	{
		VisibleState = !VisibleState;
		GetItem(7).SetUIActive(VisibleState);
		GetItem(1).SetUIActive(VisibleState);
	}

	private void SetAuto()
	{
		IEventStepItem currentStepItem = GetCurrentStepItem();
		if (currentStepItem != null && currentStepItem.StepType == EStepType.Desc)
		{
			AutoState = true;
			if (ViewState == EViewState.Anim)
			{
				OnMaskBtnClick();
				OnMaskBtnClick();
			}
			else if (ViewState == EViewState.CanInteract)
			{
				OnMaskBtnClick();
			}
		}
	}

	private void OnBackBtnClick()
	{
		if (ViewState != EViewState.Forbidden)
		{
			MapRogueController.Instance.OpenExploreEnd();
		}
	}

	private void UpdateBg(int newBgId, bool needAnim)
	{
		if (newBgId != 0 && CurrentBgId != newBgId)
		{
			CurrentBgId = newBgId;
			if (!needAnim)
			{
				RefreshBg();
			}
			else if (!UiViewSequence.HasSequenceNameInPlaying("Switch"))
			{
				UiViewSequence.PlaySequence("Switch");
			}
			else
			{
				RefreshBg();
			}
		}
	}

	private void RefreshLv(bool needAnim)
	{
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			PanelLv.SetLv(gameInfo.TeamLv, needAnim);
		}
	}

	private void RefreshMood(bool needAnim)
	{
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			MoodBar.SetLimit(gameInfo.MoodMin, gameInfo.MoodMax);
			if (!needAnim)
			{
				TempMood = gameInfo.Mood;
				MoodBar.SetCurrentValue(gameInfo.Mood);
			}
			else
			{
				int changeValue = gameInfo.Mood - TempMood;
				MoodBar.ShowPreviewValue(changeValue, gameInfo.Mood);
				TempMood = gameInfo.Mood;
			}
		}
	}

	private void OnActivitySequenceEmitEvent(string eventName)
	{
		if (!(eventName != "Change"))
		{
			RefreshBg();
		}
	}

	private void OnRogueResTeamLvChange(int lv)
	{
		RefreshLv(needAnim: true);
	}

	private void OnRogueResMoodChange(int curMood, int minMood, int maxMood)
	{
		RefreshMood(needAnim: true);
	}

	private void RefreshBg()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		Nullable eventBgById = MapRogueConfig.Instance.GetEventBgById(CurrentBgId);
		if (!eventBgById.HasValue)
		{
			return;
		}
		UUITexture texBg = GetTexture(0);
		UUIItem? item = GetItem(11);
		USpineSkeletonAnimationComponent spine = GetSpine(10);
		RogueResEventBg value = eventBgById.Value;
		int num;
		if (StringUtils.IsEmpty(value.BgPath))
		{
			value = eventBgById.Value;
			num = ((!StringUtils.IsEmpty(value.BgFemalePath)) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		if (flag)
		{
			string text;
			if (playerGender != EPlayerGender.Female)
			{
				value = eventBgById.Value;
				text = value.BgPath;
			}
			else
			{
				value = eventBgById.Value;
				text = value.BgFemalePath;
			}
			string path = text;
			SetTextureByPath(path, texBg, null, (bool _) =>
			{
				((UUITextureBase)texBg).SetSizeFromTexture();
			});
		}
		else
		{
			string text2;
			if (playerGender != EPlayerGender.Female)
			{
				value = eventBgById.Value;
				text2 = value.BgSpineAtlasPath;
			}
			else
			{
				value = eventBgById.Value;
				text2 = value.BgSpineAtlasFemalePath;
			}
			string atlasPath = text2;
			string text3;
			if (playerGender != EPlayerGender.Female)
			{
				value = eventBgById.Value;
				text3 = value.BgSpineSkeletonPath;
			}
			else
			{
				value = eventBgById.Value;
				text3 = value.BgSpineSkeletonFemalePath;
			}
			string skeletonPath = text3;
			SetSpineAssetByPath(atlasPath, skeletonPath, spine);
			spine.SetAnimation(0, "idle", true);
		}
		((UUIItem)texBg).SetUIActive(flag);
		item.SetUIActive(!flag);
	}

	private void UpdateBgm(int newBgmId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (newBgmId != 0 && CurrentBgmId != newBgmId)
		{
			CurrentBgmId = newBgmId;
			Nullable eventBgmById = MapRogueConfig.Instance.GetEventBgmById(newBgmId);
			if (eventBgmById.HasValue)
			{
				RogueResEventBgm value = eventBgmById.Value;
				string bgmPath = value.BgmPath;
				AudioSystem.Instance.PostEvent(bgmPath);
			}
		}
	}

	private bool OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		IsDragging = true;
		return true;
	}

	private bool OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		IsDragging = false;
		return true;
	}

	private void OnMaskBtnClick()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (IsDragging)
		{
			return;
		}
		IEventStepItem currentStepItem = GetCurrentStepItem();
		if (currentStepItem == null)
		{
			return;
		}
		switch (currentStepItem.StepType)
		{
		case EStepType.Desc:
			if (ViewState == EViewState.Anim)
			{
				currentStepItem.MaskClick();
			}
			else if (ViewState == EViewState.CanInteract)
			{
				GetItem(5).SetUIActive(false);
				GetItem(6).SetUIActive(false);
				((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
				ExecuteStep(currentStepItem.StepId, 0);
			}
			break;
		case EStepType.Ending:
			if (ViewState == EViewState.CanInteract)
			{
				((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
				ExecuteStep(currentStepItem.StepId, 0);
			}
			break;
		case EStepType.Choose:
		case EStepType.ChooseEffect:
			break;
		}
	}

	private UUIItem GetParentItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetVerticalLayout(3)).RootUIComp.Get();
	}

	private IEventStepItem? GetCurrentStepItem()
	{
		int count = StepItemList.Count;
		if (count > 0)
		{
			return StepItemList[count - 1];
		}
		return null;
	}

	private void ScrollToBottom(UUIItem item)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		UUIScrollViewWithScrollbarComponent scrollView = GetScrollViewWithScrollbar(2);
		FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollView).ContentUIItem.Get()).RelativeLocation;
		FVector2D pos = new FVector2D(ref relativeLocation);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			scrollView.ScrollToBottom(ref pos, item, false);
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CCreateComponentChoice_003Ed__42))]
	protected UniTask CreateComponentChoice(int stepId, IList<EventOption> options)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateComponentChoice_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj.options = options;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateComponentChoice_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateComponentDesc_003Ed__43))]
	protected UniTask CreateComponentDesc(int stepId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateComponentDesc_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateComponentDesc_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateComponentEnding_003Ed__44))]
	protected UniTask CreateComponentEnding(int stepId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateComponentEnding_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateComponentEnding_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CanInteractCallback(int stepId, EStepType type)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case EStepType.Desc:
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(true);
			break;
		case EStepType.Choose:
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			break;
		case EStepType.Ending:
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			break;
		}
		ViewState = EViewState.CanInteract;
	}

	private void ExecuteStep(int stepId, int optionId)
	{
		OpData?.ExecuteStep(stepId, optionId);
	}

	private void OnGridEventStepUpdate(int stepId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UpdateBg(OpData.CurrentPlotBgId, needAnim: true);
		UpdateBgm(OpData.CurrentPlotBgmId);
		StepStart(stepId);
	}

	[AsyncStateMachine(typeof(_003CStepStart_003Ed__48))]
	private UniTask StepStart(int stepId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStepStart_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStepStart_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
