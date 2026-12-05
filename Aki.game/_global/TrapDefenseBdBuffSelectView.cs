using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBdBuffSelectView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int LayoutBd = 1;

		public const int BtnBdSum = 2;

		public const int ItemBdBuff1 = 3;

		public const int ItemBdBuff2 = 4;

		public const int ItemBdBuff3 = 5;

		public const int ItemBtnRefresh = 6;

		public const int ItemBtnSure = 7;

		public const int ItemTagTip = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPlayUpStageEffect_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectView trapDefenseBdBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiLayer.Instance.SetShowNormalMaskLayer(show: true);
					List<UniTask> list = new List<UniTask>();
					List<TrapDefenseBdBuffSelectBdItem>.Enumerator enumerator = trapDefenseBdBuffSelectView.LayoutBd.GetLayoutItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							TrapDefenseBdBuffSelectBdItem current = enumerator.Current;
							list.Add(current.CheckPlayUpStageEffect());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayUpStageEffect_003Ed__38>(ref val2, ref this);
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
				UiLayer.Instance.SetShowNormalMaskLayer(show: false);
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
	private struct _003CCreateBdBuffPanel_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectView _003C_003E4__this;

		public int key;

		private TrapDefenseBdSumBuffDescPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectView trapDefenseBdBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = trapDefenseBdBuffSelectView.GetItem(key);
					_003Cpanel_003E5__2 = new TrapDefenseBdSumBuffDescPanel();
					trapDefenseBdBuffSelectView.BdBuffPanelList.Add(_003Cpanel_003E5__2);
					UniTask val = _003Cpanel_003E5__2.Init(item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBdBuffPanel_003Ed__16>(ref val2, ref this);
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
				_003Cpanel_003E5__2.OnCanClickCallback = trapDefenseBdBuffSelectView.OnCanSelectBdBuff;
				_003Cpanel_003E5__2.OnSelectCallback = trapDefenseBdBuffSelectView.OnSelectBdBuff;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CInitGoldCostItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectView trapDefenseBdBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseBdBuffSelectView.GoldCostItem = new TrapDefenseGoldCostItem();
					UniTask val = trapDefenseBdBuffSelectView.GoldCostItem.Init(trapDefenseBdBuffSelectView.PopupCaption.GetCostContent());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGoldCostItem_003Ed__15>(ref val2, ref this);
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
				trapDefenseBdBuffSelectView.GoldCostItem.ShowWithoutText(trapDefenseBdBuffSelectView.RefreshBuffCostId);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectView trapDefenseBdBuffSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				UUIItem item2;
				UUIItem item3;
				UUILayoutBase layoutBase;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)trapDefenseBdBuffSelectView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0083;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f6;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0271;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0271:
					val.GetResult();
					trapDefenseBdBuffSelectView.BtnAndCostItem.SetFunction(trapDefenseBdBuffSelectView.OnClickRefreshBuff);
					item = trapDefenseBdBuffSelectView.GetItem(7);
					trapDefenseBdBuffSelectView.BtnItem = new ButtonItem(item);
					trapDefenseBdBuffSelectView.BtnItem.SetFunction(trapDefenseBdBuffSelectView.OnClickBtnSure);
					item2 = trapDefenseBdBuffSelectView.GetItem(8);
					trapDefenseBdBuffSelectView.BtnTagTips = new TrapDefenseBtnTagTips();
					val2 = trapDefenseBdBuffSelectView.BtnTagTips.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_0083:
					val.GetResult();
					trapDefenseBdBuffSelectView.RefreshBuffCostId = trapDefenseBdBuffSelectView.ViewModel.GetRefreshBuffCostId();
					trapDefenseBdBuffSelectView.PopupCaption = new PopupCaptionItem(trapDefenseBdBuffSelectView.GetItem(0));
					trapDefenseBdBuffSelectView.PopupCaption.SetCloseCallBack(trapDefenseBdBuffSelectView.OnBtnClose);
					trapDefenseBdBuffSelectView.PopupCaption.SetHelpBtnActive(state: true);
					trapDefenseBdBuffSelectView.PopupCaption.SetHelpCallBack(trapDefenseBdBuffSelectView.OnBtnHelp);
					val2 = trapDefenseBdBuffSelectView.InitGoldCostItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0142;
					IL_01f6:
					val.GetResult();
					item3 = trapDefenseBdBuffSelectView.GetItem(6);
					trapDefenseBdBuffSelectView.BtnAndCostItem = new ButtonAndCostItem();
					val2 = trapDefenseBdBuffSelectView.BtnAndCostItem.Init(item3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0271;
					IL_0142:
					val.GetResult();
					layoutBase = trapDefenseBdBuffSelectView.GetLayoutBase(1);
					trapDefenseBdBuffSelectView.LayoutBd = new GenericLayout<TrapDefenseBdBuffSelectBdItem, TrapDefenseBdData>(layoutBase, trapDefenseBdBuffSelectView.CreateItemBd);
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						trapDefenseBdBuffSelectView.CreateBdBuffPanel(3),
						trapDefenseBdBuffSelectView.CreateBdBuffPanel(4),
						trapDefenseBdBuffSelectView.CreateBdBuffPanel(5)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_01f6;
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
	private struct _003CSureBuffSelect_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectView trapDefenseBdBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00dd;
					}
					val2 = trapDefenseBdBuffSelectView.ViewModel.RequestSureBuffSelect().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSureBuffSelect_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					UniTask val3 = trapDefenseBdBuffSelectView.CheckPlayUpStageEffect();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSureBuffSelect_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				goto end_IL_000e;
				IL_00dd:
				val.GetResult();
				trapDefenseBdBuffSelectView.CloseMe();
				TrapDefenseBdBuffData? curSelectBdBuffData = trapDefenseBdBuffSelectView.ViewModel.CurSelectBdBuffData;
				if (curSelectBdBuffData != null && curSelectBdBuffData.IsStrengthenFinish())
				{
					trapDefenseBdBuffSelectView.ViewModel.Model.OpenViewBdBuffStrengthen(trapDefenseBdBuffSelectView.ViewModel.CurSelectBdBuffData.Id, isCheckBdProgress: false);
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.BdBuffSelectAfterTips.ToString());
				}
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

	public PopupCaptionItem PopupCaption;

	public GenericLayout<TrapDefenseBdBuffSelectBdItem, TrapDefenseBdData> LayoutBd;

	public List<TrapDefenseBdSumBuffDescPanel> BdBuffPanelList = new List<TrapDefenseBdSumBuffDescPanel>();

	public ButtonAndCostItem BtnAndCostItem;

	public ButtonItem BtnItem;

	public TrapDefenseBtnTagTips BtnTagTips;

	public TrapDefenseBdBuffSelectViewModel ViewModel = TrapDefenseModel.Instance.ViewModeBdBuffSelect;

	public int RefreshBuffCostId;

	public int RefreshBuffCostNum;

	public int RefreshBuffMaxTimes;

	public TrapDefenseGoldCostItem GoldCostItem;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnBdSum));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitGoldCostItem_003Ed__15))]
	public UniTask InitGoldCostItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGoldCostItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGoldCostItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBdBuffPanel_003Ed__16))]
	public UniTask CreateBdBuffPanel(int key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBdBuffPanel_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.key = key;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBdBuffPanel_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BtnItem.SetActive(visibility: true);
		BtnAndCostItem.SetActive(visibility: true);
		string refreshBuffCostIconPath = ViewModel.GetRefreshBuffCostIconPath(RefreshBuffCostId);
		BtnAndCostItem.UpdateCostIcon(refreshBuffCostIconPath);
		UpdateCostNum();
	}

	public void UpdateCostNum()
	{
		RefreshBuffCostNum = ViewModel.RefreshBuffCostNum;
		BtnAndCostItem.UpdateCostNum(RefreshBuffCostNum);
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnAfterDestroy()
	{
		ViewModel.OnViewClose();
	}

	private void OnClickBtnBdSum()
	{
		ViewModel.Model.OpenViewBdSum(true, ETrapDefenseBdTabType.BdProgress);
	}

	public void UpdateData()
	{
		LayoutBd.RefreshByData(ViewModel.GetShowBdDataList(), null, playGridAnim: true);
		List<TrapDefenseBdBuffData> bdBuffDataList = ViewModel.BdBuffDataList;
		TrapDefenseBdBuffData curSelectBdBuffData = ViewModel.CurSelectBdBuffData;
		for (int i = 0; i < BdBuffPanelList.Count; i++)
		{
			TrapDefenseBdSumBuffDescPanel trapDefenseBdSumBuffDescPanel = BdBuffPanelList[i];
			TrapDefenseBdBuffData trapDefenseBdBuffData = ((i < bdBuffDataList.Count) ? bdBuffDataList[i] : null);
			trapDefenseBdSumBuffDescPanel.SetActive(trapDefenseBdBuffData != null);
			if (trapDefenseBdBuffData != null)
			{
				trapDefenseBdSumBuffDescPanel.UpdateDataSelectMode(trapDefenseBdBuffData);
				trapDefenseBdSumBuffDescPanel.SetSelect(trapDefenseBdBuffData == curSelectBdBuffData);
			}
		}
		UpdateCost();
		CheckBdActiveNewQuality();
		UpdateSureBtnEnable();
	}

	public void UpdateCost()
	{
		RefreshBuffMaxTimes = ViewModel.MaxRefreshCount;
		ETrapDefenseTextKey bdBuffSelectRefreshDesc = ETrapDefenseTextKey.BdBuffSelectRefreshDesc;
		int remainRefreshCount = ViewModel.RemainRefreshCount;
		BtnAndCostItem.SetLocalTextNew(bdBuffSelectRefreshDesc.ToString(), remainRefreshCount, RefreshBuffMaxTimes);
		BtnAndCostItem.UpdateCostColor(!ViewModel.RefreshBuffIsEnoughCost());
		BtnAndCostItem.SetEnableClick(remainRefreshCount > 0);
		BtnAndCostItem.SetActive(RefreshBuffMaxTimes > 0);
	}

	public void CheckBdActiveNewQuality()
	{
		BtnTagTips.SetActive(visibility: false);
	}

	public void UpdateSureBtnEnable()
	{
		bool enableClick = ViewModel.CurSelectBdBuffData != null || ViewModel.BdBuffDataList.Count <= 0;
		BtnItem?.SetEnableClick(enableClick);
	}

	private TrapDefenseBdBuffSelectBdItem CreateItemBd()
	{
		return new TrapDefenseBdBuffSelectBdItem
		{
			ClickCallBack = OnClickBdItem
		};
	}

	private void OnClickBdItem(TrapDefenseBdData data)
	{
		ViewModel.Model.OpenViewBdSum(true, ETrapDefenseBdTabType.BdProgress, data.Id);
	}

	private bool OnCanSelectBdBuff()
	{
		return true;
	}

	private void OnSelectBdBuff(TrapDefenseBdBuffData data)
	{
		ViewModel.SetSelectBuff(data);
		UpdateCost();
		UpdateBuffPanelSelectState();
		CheckBdActiveNewQuality();
		UpdateSureBtnEnable();
		LayoutBd.RefreshWithoutDataSync();
	}

	public void UpdateBuffPanelSelectState()
	{
		TrapDefenseBdBuffData curSelectBdBuffData = ViewModel.CurSelectBdBuffData;
		foreach (TrapDefenseBdSumBuffDescPanel bdBuffPanel in BdBuffPanelList)
		{
			bdBuffPanel.SetSelect(curSelectBdBuffData == bdBuffPanel.BdBuffData);
		}
	}

	private void OnBtnClose()
	{
		if (ViewModel.BdBuffDataList.Count <= 0)
		{
			CloseMe();
		}
	}

	private void OnBtnHelp()
	{
		int helpIdBdBuffSelect = TrapDefenseConfig.Instance.GetHelpIdBdBuffSelect();
		HelpController.Instance.OpenHelpById(helpIdBdBuffSelect);
	}

	private void OnClickBtnSure(int _)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel.BdBuffDataList.Count <= 0)
		{
			CloseMe();
		}
		else
		{
			UniTaskExtensions.Forget(SureBuffSelect());
		}
	}

	[AsyncStateMachine(typeof(_003CSureBuffSelect_003Ed__37))]
	public UniTask SureBuffSelect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSureBuffSelect_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSureBuffSelect_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckPlayUpStageEffect_003Ed__38))]
	public UniTask CheckPlayUpStageEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPlayUpStageEffect_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPlayUpStageEffect_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickRefreshBuff(int _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(ViewModel.RequestUpdateBdBuffList(), (Action<bool>)((bool ok) =>
		{
			if (ok)
			{
				UpdateCostNum();
				UpdateData();
				PlaySequence("Start");
			}
		}));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BdList")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			if (!int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			if (result < 0 || result >= LayoutBd.GetDatas().Count)
			{
				return null;
			}
			UUIItem itemByIndex = LayoutBd.GetItemByIndex(result);
			if (itemByIndex == null)
			{
				return null;
			}
			return new UUIItem[2] { itemByIndex, itemByIndex };
		}
		return null;
	}
}
