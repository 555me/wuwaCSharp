using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrRoadNetworkMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int PanelMapRoot = 1;

		public const int PanelViewRoot = 2;

		public const int PanelUi = 3;

		public const int FireExpPanel = 4;

		public const int BtnAdd = 5;

		public const int BtnReduce = 6;

		public const int SliderScaleCtrl = 7;

		public const int TextInfo = 8;

		public const int MapItem = 9;

		public const int TextTips = 10;

		public const int TextureMask = 11;

		public const int PanelPos = 12;

		public const int PanelMsgLayout = 13;

		public const int MsgItem = 14;

		public const int BtnMask = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaption_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView infrRoadNetworkMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PopupCaptionItem caption = infrRoadNetworkMainView.Caption;
					UUIItem? item = infrRoadNetworkMainView.GetItem(0);
					UniTask val = caption.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__21>(ref val2, ref this);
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
	private struct _003CCreateFireExpItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView infrRoadNetworkMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrastructureFireExpPanel fireExpPanel = infrRoadNetworkMainView.FireExpPanel;
					UUIItem? item = infrRoadNetworkMainView.GetItem(4);
					UniTask val = fireExpPanel.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFireExpItem_003Ed__23>(ref val2, ref this);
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
	private struct _003CCreateMapPanel_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView infrRoadNetworkMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrRoadNetworkMapPanel mapPanel = infrRoadNetworkMainView.MapPanel;
					UUIDraggableComponent? draggable = infrRoadNetworkMainView.GetDraggable(9);
					UniTask val = mapPanel.CreateThenShowByActorAsync((draggable != null) ? ((UActorComponent)draggable).GetOwner() : null, infrRoadNetworkMainView.OpenParam as InfrastructureDefine.IInfrRoadNetworkOpenParam);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapPanel_003Ed__22>(ref val2, ref this);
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
				infrRoadNetworkMainView.MapPanel.SetOnClickMarkCb(infrRoadNetworkMainView.OnSelectMark);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView infrRoadNetworkMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					infrRoadNetworkMainView.SetupOpenParam(infrRoadNetworkMainView.OpenParam as InfrastructureDefine.IInfrRoadNetworkOpenParam);
					val2 = InfrastructureController.Instance.RequestInfrastructureInfoRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
						return;
					}
					goto IL_008c;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011b:
					val.GetResult();
					val3 = infrRoadNetworkMainView.RefreshCaption();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_008c:
					val2.GetResult();
					val3 = UniTask.WhenAll(new UniTask[3]
					{
						infrRoadNetworkMainView.CreateCaption(),
						infrRoadNetworkMainView.CreateMapPanel(),
						infrRoadNetworkMainView.CreateFireExpItem()
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_011b;
				}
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
	private struct _003COnClickBtnBuild_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Invalid comparison between Unknown and I4
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView infrRoadNetworkMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				if (infrRoadNetworkMainView.SelectedParam != null)
				{
					if ((int)infrRoadNetworkMainView.SelectedParam.DeliveryType == 1)
					{
						val = InfrastructureController.Instance.RequestInfrastructureRoadBuild(infrRoadNetworkMainView.SelectedParam.RoadId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickBtnBuild_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_0099;
					}
					val = InfrastructureController.Instance.RequestInfrastructureLevelUp().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickBtnBuild_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00fb;
				}
				goto end_IL_000e;
				IL_00fb:
				val.GetResult();
				goto end_IL_000e;
				IL_0099:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCaption_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMainView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals4.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals4.CloseMe();
					});
					CS_0024_003C_003E8__locals4.Caption.SetHelpCallBack(() =>
					{
						int helpIdActivity = InfrastructureConfig.Instance.GetHelpIdActivity();
						HelpController.Instance.OpenHelpById(helpIdActivity);
					});
					UniTask val = CS_0024_003C_003E8__locals4.Caption.SetCurrencyItemList(new int[3] { 80700001, 80700002, 80700003 });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCaption_003Ed__24>(ref val2, ref this);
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

	private readonly PopupCaptionItem Caption = new PopupCaptionItem();

	private readonly InfrRoadNetworkMapPanel MapPanel = new InfrRoadNetworkMapPanel();

	private readonly InfrastructureFireExpPanel FireExpPanel = new InfrastructureFireExpPanel();

	private InfrastructureDefine.IInfrMaterialsDeliveryOpenParam SelectedParam;

	private BuildingMapMoveComponent MoveComponent;

	protected LongPressButton ZoomIn;

	protected LongPressButton ZoomOut;

	private bool ShowInfoPanel;

	private TimerHandle TimerId;

	private ActionInfrastructureItemDeliveryType OpenDeliveryType = (ActionInfrastructureItemDeliveryType)1;

	private int OpenRoadId;

	private bool NeedPlayFinishSeq;

	private double PreScale = 1.0;

	private Tuple<double, double> PreOffset = new Tuple<double, double>(0.0, 0.0);

	protected override void OnRegisterComponent()
	{
		int num = 16;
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
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISliderComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnClickMask));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<InfrastructureDefine.InfrNoticeData>>(EEventName.InfrastructureRoadNoticeUpdate, OnNoticeUpdate);
		EventSystem.Instance.Add(EEventName.InfrastructureTraceRoadUpdate, (Action)OnTraceRoadUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlyList<InfrastructureDefine.InfrNoticeData>>(EEventName.InfrastructureRoadNoticeUpdate, OnNoticeUpdate);
		EventSystem.Instance.Remove(EEventName.InfrastructureTraceRoadUpdate, (Action)OnTraceRoadUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetupOpenParam(InfrastructureDefine.IInfrRoadNetworkOpenParam openParam)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (openParam != null)
		{
			OpenDeliveryType = openParam.DeliveryType;
			OpenRoadId = openParam.RoadId;
			NeedPlayFinishSeq = openParam.NeedPlayFinishSeq == true;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__21))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMapPanel_003Ed__22))]
	private UniTask CreateMapPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapPanel_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapPanel_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFireExpItem_003Ed__23))]
	private UniTask CreateFireExpItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFireExpItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFireExpItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshCaption_003Ed__24))]
	private UniTask RefreshCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCaption_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCaption_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CreateMoveComponent();
		RefreshFireExpItem();
		InitZoom();
		OnNoticeUpdate(new List<InfrastructureDefine.InfrNoticeData>());
		RefreshMapInitialParam();
	}

	protected override void OnBeforeShow()
	{
		MapPanel.RefreshMarkScale((float)MoveComponent.MapScale);
		MoveComponent.BindTouch();
		MoveComponent.AddGamepadEvent();
		SetMapMarkTraced();
	}

	protected override void OnAfterHide()
	{
		MoveComponent.UnbindTouch();
		MoveComponent.RemoveGamepadEvent();
	}

	protected override void OnAfterPlayStartSequence()
	{
		MapPanel.ShowMarkUnlock(NeedPlayFinishSeq, ShowBuildFinishSequence);
	}

	private void CreateMoveComponent()
	{
		MoveComponent = new BuildingMapMoveComponent(GetDraggable(9));
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("InfrRoadNetworkMapSizeParam");
		MoveComponent.SetScaleSafeArea(floatArrayConfig[0], floatArrayConfig[1]);
		MoveComponent.PointerBeginDragExtraCallBack = CheckInfoPanel;
		MoveComponent.PointerUpExtraCallBack = CheckInfoPanel;
		MoveComponent.SetChangeScaleCallback(OnChangeSlider);
	}

	private void InitZoom()
	{
		UUISliderComponent? slider = GetSlider(7);
		slider.SetMinValue((float)MoveComponent.MapScaleSafeArea.Min, false, false);
		slider.SetMaxValue((float)MoveComponent.MapScaleSafeArea.Max, false, false);
		slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
		ZoomIn = new LongPressButton(GetButton(5), OnZoomIn);
		ZoomOut = new LongPressButton(GetButton(6), OnZoomOut);
	}

	private void RefreshFireExpItem()
	{
		FireExpPanel.SetOnClickHelpCb(() =>
		{
			int helpIdRoadProcess = InfrastructureConfig.Instance.GetHelpIdRoadProcess();
			HelpController.Instance.OpenHelpById(helpIdRoadProcess);
		});
		if (NeedPlayFinishSeq)
		{
			FireExpPanel.RefreshExpBeforeRoadBuilt(OpenRoadId);
		}
	}

	private void SetMapMarkTraced()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is InfrastructureDefine.IInfrRoadNetworkOpenParam { NeedPlayFinishSeq: var needPlayFinishSeq } && needPlayFinishSeq != true)
		{
			MapPanel.SelectMark(OpenDeliveryType, OpenRoadId);
		}
	}

	private void ShowBuildFinishSequence()
	{
		if (!NeedPlayFinishSeq)
		{
			UUITexture? texture = GetTexture(11);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		Action allFinishFunc = () =>
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			if (NeedPlayFinishSeq)
			{
				NeedPlayFinishSeq = false;
				UUITexture? texture2 = GetTexture(11);
				if (texture2 != null)
				{
					((UUIItem)texture2).SetUIActive(false);
				}
				UiManager.Instance.OpenView(EUiViewName.InfrastructureSettleView, new InfrastructureDefine.InfrSettleViewOpenParam
				{
					DeliveryType = OpenDeliveryType,
					RoadId = OpenRoadId
				});
			}
		};
		FireExpPanel.SetOnDigitSequenceFinishCb(allFinishFunc);
		MapPanel.RefreshFinishTextureLine(OpenRoadId);
		PlaySequence("Finish", () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			MapPanel.ShowMarkFinishSeq(OpenDeliveryType, OpenRoadId, () =>
			{
				if (!FireExpPanel.UpdateExp())
				{
					allFinishFunc();
				}
			});
		});
	}

	private void RefreshMapInitialParam()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		float value = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkMapDefaultSize").Value;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("InfrRoadNetworkMapDefaultPos");
		PreScale = value;
		PreOffset = new Tuple<double, double>(intArrayConfig[0], intArrayConfig[1]);
		if (!NeedPlayFinishSeq)
		{
			MoveComponent.SetScale(value, ESetScaleSource.Other);
			MoveComponent.MoveToTarget(new double[2]
			{
				intArrayConfig[0],
				intArrayConfig[1]
			}, (LTweenEase)0, 0.0);
		}
		else
		{
			Tuple<float, float> tuple = null;
			tuple = (((int)OpenDeliveryType != 1) ? MapPanel.GetObservatoryMarkUiPosition() : MapPanel.GetMarkUiPosition(OpenRoadId));
			float? floatConfig = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkFoaclScale");
			MoveComponent.SetScale(floatConfig.Value, ESetScaleSource.Other);
			MoveComponent.MoveToTarget(new double[2] { tuple.Item1, tuple.Item2 }, (LTweenEase)0, 0.0);
		}
	}

	private void RefreshPartUiVisible()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Caption.SetUiActive(!ShowInfoPanel);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!ShowInfoPanel);
		}
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(ShowInfoPanel);
		}
		if (!ShowInfoPanel || UiManager.Instance.IsViewOpen(EUiViewName.InfrRoadNetworkInfoView))
		{
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.InfrRoadNetworkInfoView, new InfrastructureDefine.InfrRoadNetworkInfoOpenParam
		{
			InfoParam = SelectedParam,
			BuildCb = () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				OnClickBtnBuild();
			},
			CloseCb = () =>
			{
				CheckInfoPanel(null);
			}
		}, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		MoveComponent.Destroy();
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
	}

	private void OnZoomOut(float _)
	{
		MoveComponent.LongPressScroll((float)(0.0 - MoveComponent.ScaleStep));
	}

	private void OnZoomIn(float _)
	{
		MoveComponent.LongPressScroll((float)MoveComponent.ScaleStep);
	}

	private void OnSliderValueChange(float value)
	{
		MoveComponent.SliderScroll(value);
	}

	private void OnChangeSlider(ESetScaleSource source)
	{
		UUISliderComponent? slider = GetSlider(7);
		if (slider != null)
		{
			slider.SetValue((float)MoveComponent.MapScale, true);
		}
		MapPanel.RefreshMarkScale((float)MoveComponent.MapScale);
	}

	private void CheckInfoPanel(ULGUIPointerEventData data)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (ShowInfoPanel)
		{
			ShowInfoPanel = false;
			SelectedParam = null;
			UiManager.Instance.CloseView(EUiViewName.InfrRoadNetworkInfoView);
			MapPanel.DeselectMark();
			PlaySequence("ShowView");
			float value = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkFocalTime").Value;
			MoveComponent.ScaleToTarget(PreScale, new float[2]
			{
				(float)PreOffset.Item1,
				(float)PreOffset.Item2
			}, (LTweenEase)0, value);
		}
		FVector2D anchorOffset = MapPanel.GetRootItem().GetAnchorOffset();
		PreOffset = new Tuple<double, double>((double)(0f - anchorOffset.X) / PreScale, (double)(0f - anchorOffset.Y) / PreScale);
		RefreshPartUiVisible();
	}

	private void OnSelectMark(InfrastructureDefine.IInfrMaterialsDeliveryOpenParam param)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedParam == null)
		{
			PlaySequence("SweepCarrier");
		}
		SelectedParam = param;
		ShowInfoPanel = true;
		InfrastructureDefine.InfrRoadNetworkInfoOpenParam infrRoadNetworkInfoOpenParam = new InfrastructureDefine.InfrRoadNetworkInfoOpenParam
		{
			InfoParam = param,
			BuildCb = () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				OnClickBtnBuild();
			},
			CloseCb = () =>
			{
				CheckInfoPanel(null);
			}
		};
		if (!UiManager.Instance.IsViewOpen(EUiViewName.InfrRoadNetworkInfoView))
		{
			UiManager.Instance.OpenView(EUiViewName.InfrRoadNetworkInfoView, infrRoadNetworkInfoOpenParam, (bool isSuccess, int viewId) =>
			{
				if (isSuccess)
				{
					AddChildViewById(viewId);
				}
			});
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.InfrastructureSelectRoadNetworkMark, (InfrastructureDefine.IInfrRoadNetworkInfoOpenParam)infrRoadNetworkInfoOpenParam);
		}
		PreScale = MoveComponent.MapScale;
		FVector2D anchorOffset = MapPanel.GetRootItem().GetAnchorOffset();
		PreOffset = new Tuple<double, double>((double)(0f - anchorOffset.X) / PreScale, (double)(0f - anchorOffset.Y) / PreScale);
		float value = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkFocalTime").Value;
		Tuple<float, float> tuple = null;
		tuple = (((int)param.DeliveryType != 1) ? MapPanel.GetObservatoryMarkUiPosition() : MapPanel.GetMarkUiPosition(param.RoadId));
		UUIItem? item = GetItem(12);
		Nullable val = ((item != null) ? new Nullable(item.GetUIWorldPosition()) : ((Nullable)null));
		float value2 = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkFoaclScale").Value;
		tuple = new Tuple<float, float>(tuple.Item1 - val.Value.X / value2, tuple.Item2 - val.Value.Y / value2);
		MoveComponent.ScaleToTarget(value2, new float[2] { tuple.Item1, tuple.Item2 }, (LTweenEase)0, value, ETweenScaleType.PreventOverScaling);
		RefreshPartUiVisible();
	}

	private void OnNoticeUpdate(IReadOnlyList<InfrastructureDefine.InfrNoticeData> notices)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (notices.Count == 0)
		{
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.ShowTextNew("BuildRoadNet_SmsNotReceived");
			}
			UUIText? text2 = GetText(10);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			return;
		}
		UUIText? text3 = GetText(10);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
		}
		InfrastructureDefine.InfrNoticeData infrNoticeData = notices[0];
		for (int i = 1; i < notices.Count; i++)
		{
			if (notices[i].CreateTime > infrNoticeData.CreateTime)
			{
				infrNoticeData = notices[i];
			}
		}
		Nullable infrPasserConfigById = InfrastructureConfig.Instance.GetInfrPasserConfigById(infrNoticeData.PasserId);
		Nullable roadConfigById = InfrastructureConfig.Instance.GetRoadConfigById(infrNoticeData.RoadId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text4 = GetText(8);
		object[] array = new object[3];
		InfrPasser value = infrPasserConfigById.Value;
		array[0] = new TableTextArgNew(value.Name);
		InfrRoadBuild value2 = roadConfigById.Value;
		array[1] = new TableTextArgNew(value2.Name);
		array[2] = infrNoticeData.GiftCount;
		instance.SetLocalTextNew(text4, "BuildRoad_InfrPasser", new _003C_003Ez__ReadOnlyArray<object>(array));
	}

	[AsyncStateMachine(typeof(_003COnClickBtnBuild_003Ed__44))]
	private UniTask OnClickBtnBuild()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickBtnBuild_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickBtnBuild_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTraceRoadUpdate()
	{
		MapPanel.RefreshAllMarks();
	}

	private void OnClickMask()
	{
		CheckInfoPanel(null);
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "RoadMark")
		{
			return MapPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
