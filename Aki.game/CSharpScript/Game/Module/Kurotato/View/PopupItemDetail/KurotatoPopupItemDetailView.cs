using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.Overview;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;

public class KurotatoPopupItemDetailView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		Caption,
		PanelCost,
		BtnBack,
		TipItem,
		HorizontalLayout,
		WeaponItem,
		BtnCompose,
		BtnSell,
		BtnClose
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBtnComposeAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals5.BtnComposeItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBtnComposeAsync_003Ed__16>(ref val2, ref this);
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
				UUIButtonComponent? btn = CS_0024_003C_003E8__locals5.BtnComposeItem.GetBtn();
				if (btn != null)
				{
					((UUISelectableComponent)btn).SetCanClickWhenDisable(true);
				}
				CS_0024_003C_003E8__locals5.BtnComposeItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals5.OnClickCompose();
				});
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
	private struct _003CCreateBtnSellAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals5.BtnSellItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBtnSellAsync_003Ed__17>(ref val2, ref this);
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
				UUIButtonComponent? btn = CS_0024_003C_003E8__locals5.BtnSellItem.GetBtn();
				if (btn != null)
				{
					((UUISelectableComponent)btn).SetCanClickWhenDisable(true);
				}
				CS_0024_003C_003E8__locals5.BtnSellItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals5.OnClickSell();
				});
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
	private struct _003CCreateCaptionAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView CS_0024_003C_003E8__locals6 = _003C_003E4__this;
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
						goto IL_0100;
					}
					val2 = CS_0024_003C_003E8__locals6.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals6.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionAsync_003Ed__14>(ref val, ref this);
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
				CS_0024_003C_003E8__locals6.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals6.CloseMe();
				});
				CS_0024_003C_003E8__locals6.CaptionItem.SetHelpBtnActive(state: false);
				val2 = CS_0024_003C_003E8__locals6.CreateCurrencyAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0100;
				IL_0100:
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
	private struct _003CCreateCurrencyAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private int _003CcurrencyItemId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView kurotatoPopupItemDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem costContent = kurotatoPopupItemDetailView.CaptionItem.GetCostContent();
					_003CcurrencyItemId_003E5__2 = KurotatoModel.Instance.GetRogueCurrencyItemId();
					UniTask val = kurotatoPopupItemDetailView.CurrencyItem.Init(costContent, EKurotatoSystemVarType.Gold);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCurrencyAsync_003Ed__18>(ref val2, ref this);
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
				kurotatoPopupItemDetailView.CurrencyItem.ShowWithoutText(_003CcurrencyItemId_003E5__2);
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
	private struct _003CCreateWeaponTipAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView kurotatoPopupItemDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoPopupItemDetailView.ItemTip.CreateThenShowByActorAsync(((UActorComponent)kurotatoPopupItemDetailView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWeaponTipAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003CDoSellWeapon_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int weaponIncId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KurotatoController.Instance.RequestKurotatoSellWeapon(weaponIncId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoSellWeapon_003Ed__35>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Sellsucceed");
				}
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupItemDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupItemDetailView kurotatoPopupItemDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoPopupItemDetailView.CreateItemLayout();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						kurotatoPopupItemDetailView.CreateCaptionAsync(),
						kurotatoPopupItemDetailView.CreateWeaponTipAsync(),
						kurotatoPopupItemDetailView.CreateBtnComposeAsync(),
						kurotatoPopupItemDetailView.CreateBtnSellAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private readonly PopupCaptionItem CaptionItem = new PopupCaptionItem();

	private GenericLayout<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? ItemLayout;

	private KurotatoWeaponSmallItemGrid? SelectItem;

	private readonly KurotatoItemInfoTipPanel ItemTip = new KurotatoItemInfoTipPanel();

	private readonly ButtonItem BtnComposeItem = new ButtonItem();

	private readonly ButtonItem BtnSellItem = new ButtonItem();

	private readonly KurotatoCurrencyItem CurrencyItem = new KurotatoCurrencyItem();

	private List<IKurotatoCardTip> CardData = new List<IKurotatoCardTip>();

	private List<int> Price = new List<int>();

	private int Index;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionAsync_003Ed__14))]
	private UniTask CreateCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWeaponTipAsync_003Ed__15))]
	private UniTask CreateWeaponTipAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeaponTipAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeaponTipAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBtnComposeAsync_003Ed__16))]
	private UniTask CreateBtnComposeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBtnComposeAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBtnComposeAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBtnSellAsync_003Ed__17))]
	private UniTask CreateBtnSellAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBtnSellAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBtnSellAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCurrencyAsync_003Ed__18))]
	private UniTask CreateCurrencyAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCurrencyAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCurrencyAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateItemLayout()
	{
		ItemLayout = new GenericLayout<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>((UUILayoutBase)(object)GetHorizontalLayout(4), () =>
		{
			KurotatoWeaponSmallItemGrid kurotatoWeaponSmallItemGrid = new KurotatoWeaponSmallItemGrid(needComposeFx: true);
			kurotatoWeaponSmallItemGrid.BindCallback(OnClickGrid);
			return kurotatoWeaponSmallItemGrid;
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Add<int>(EEventName.KurotatoOnWeaponRefined, OnWeaponRefined);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Remove<int>(EEventName.KurotatoOnWeaponRefined, OnWeaponRefined);
	}

	protected override void OnStart()
	{
		IKurotatoPopupItemDetailOpenParam kurotatoPopupItemDetailOpenParam = (IKurotatoPopupItemDetailOpenParam)OpenParam;
		CardData = new List<IKurotatoCardTip>(kurotatoPopupItemDetailOpenParam.CardData);
		Index = kurotatoPopupItemDetailOpenParam.Index;
		Price = kurotatoPopupItemDetailOpenParam.Price ?? new List<int>();
		RefreshItemLayout();
		RefreshBtn();
	}

	private void SyncWeaponDataAndRefresh(int? composeIncId = null)
	{
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		List<IKurotatoCardTip> list = new List<IKurotatoCardTip>();
		List<int> list2 = new List<int>();
		foreach (IKurotatoWeaponData item in holdWeaponData)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Weapon,
				SelectId = item.IncId
			});
			list2.Add(item.SellPrice);
		}
		if (!composeIncId.HasValue && IsCardDataSame(list) && IsPriceSame(list2))
		{
			return;
		}
		CardData = list;
		Price = list2;
		if (composeIncId.HasValue)
		{
			int num = CardData.FindIndex((IKurotatoCardTip card) => card.CardType == EKurotatoCardType.Weapon && card.SelectId == composeIncId.Value);
			if (num >= 0)
			{
				Index = num;
			}
		}
		Index = Math.Min(Index, Math.Max(CardData.Count - 1, 0));
		RefreshItemLayout(composeIncId);
	}

	private bool IsCardDataSame(List<IKurotatoCardTip> newCardData)
	{
		if (CardData.Count != newCardData.Count)
		{
			return false;
		}
		for (int i = 0; i < newCardData.Count; i++)
		{
			if (CardData[i].CardType != newCardData[i].CardType || CardData[i].SelectId != newCardData[i].SelectId)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsPriceSame(List<int> newPrice)
	{
		if (Price.Count != newPrice.Count)
		{
			return false;
		}
		for (int i = 0; i < newPrice.Count; i++)
		{
			if (Price[i] != newPrice[i])
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshBtn()
	{
		if (((IKurotatoPopupItemDetailOpenParam)OpenParam).IsOutSide == true)
		{
			BtnComposeItem.GetRootItem().SetUIActive(false);
			BtnSellItem.GetRootItem().SetUIActive(false);
			return;
		}
		string text = ((Index < Price.Count) ? Price[Index].ToString() : "0");
		BtnSellItem.SetLocalTextNew("PrefabTextItem_3275109564_Text", "+" + text);
		if (Index >= 0 && Index < CardData.Count)
		{
			IKurotatoCardTip kurotatoCardTip = CardData[Index];
			if (kurotatoCardTip != null && kurotatoCardTip.CardType == EKurotatoCardType.Weapon)
			{
				BtnComposeItem.SetEnableClick(CanCompose(kurotatoCardTip.SelectId));
				List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
				BtnSellItem.SetEnableClick(holdWeaponData.Count > 1);
			}
		}
	}

	private bool CanCompose(int weaponIncId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		IKurotatoWeaponData weaponDataByIncId = KurotatoModel.Instance.GetWeaponDataByIncId(weaponIncId);
		if (weaponDataByIncId == null)
		{
			return false;
		}
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(weaponDataByIncId.WeaponId);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return false;
		}
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		int maxQualityByGroupId = instance.GetMaxQualityByGroupId(value.GroupId);
		value = weaponConfigByWeaponId.Value;
		if (value.Quality >= maxQualityByGroupId)
		{
			return false;
		}
		foreach (IKurotatoWeaponData holdWeaponDatum in KurotatoModel.Instance.GetHoldWeaponData())
		{
			if (holdWeaponDatum.IncId == weaponDataByIncId.IncId)
			{
				continue;
			}
			Nullable weaponConfigByWeaponId2 = instance.GetWeaponConfigByWeaponId(holdWeaponDatum.WeaponId);
			if (!weaponConfigByWeaponId2.HasValue)
			{
				continue;
			}
			value = weaponConfigByWeaponId2.Value;
			int groupId = value.GroupId;
			value = weaponConfigByWeaponId.Value;
			if (groupId == value.GroupId)
			{
				value = weaponConfigByWeaponId2.Value;
				int quality = value.Quality;
				value = weaponConfigByWeaponId.Value;
				if (quality == value.Quality)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshItemLayout(int? composeIncId = null)
	{
		KurotatoModel instance = KurotatoModel.Instance;
		HashSet<int> bagPairArrowIncIds = instance.GetComposeHighlight().BagPairArrowIncIds;
		List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>();
		foreach (IKurotatoCardTip cardDatum in CardData)
		{
			int id = ((cardDatum.IsConfigId == true) ? cardDatum.SelectId : instance.GetWeaponDataByIncId(cardDatum.SelectId).WeaponId);
			list.Add(new KurotatoSmallItemGridData
			{
				Type = cardDatum.CardType,
				Id = id,
				IncId = cardDatum.SelectId,
				Count = 0,
				PlayComposeFx = (composeIncId.HasValue && cardDatum.CardType == EKurotatoCardType.Weapon && cardDatum.SelectId == composeIncId.Value),
				ShowArrow = (cardDatum.IsConfigId != true && cardDatum.CardType == EKurotatoCardType.Weapon && bagPairArrowIncIds.Contains(cardDatum.SelectId))
			});
		}
		ItemLayout.RefreshByData(list, () =>
		{
			RefreshItemTip();
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		});
	}

	private void RefreshItemTip()
	{
		Index = Math.Max(0, Math.Min(Index, CardData.Count - 1));
		if (CardData.Count != 0)
		{
			SelectItem?.SetSelected(bSelected: false);
			SelectItem = ItemLayout.GetLayoutItemByIndex(Index);
			ItemTip.Refresh(CardData[Index].CardType, CardData[Index].SelectId, tipShowLeft: false, showBuildInfo: false);
			SelectItem?.SetSelected(bSelected: true);
			RefreshBtn();
		}
	}

	private void OnClickCompose()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		IKurotatoCardTip kurotatoCardTip = CardData[Index];
		if (kurotatoCardTip.CardType != EKurotatoCardType.Weapon)
		{
			return;
		}
		IKurotatoWeaponData weaponDataByIncId = KurotatoModel.Instance.GetWeaponDataByIncId(kurotatoCardTip.SelectId);
		if (weaponDataByIncId == null)
		{
			return;
		}
		KurotatoConfig instance = KurotatoConfig.Instance;
		Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(weaponDataByIncId.WeaponId);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return;
		}
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		int maxQualityByGroupId = instance.GetMaxQualityByGroupId(value.GroupId);
		value = weaponConfigByWeaponId.Value;
		if (value.Quality >= maxQualityByGroupId)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Weapon_Level_Max");
			return;
		}
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		bool flag = false;
		foreach (IKurotatoWeaponData item in holdWeaponData)
		{
			if (item.IncId == weaponDataByIncId.IncId)
			{
				continue;
			}
			Nullable weaponConfigByWeaponId2 = instance.GetWeaponConfigByWeaponId(item.WeaponId);
			if (!weaponConfigByWeaponId2.HasValue)
			{
				continue;
			}
			value = weaponConfigByWeaponId2.Value;
			int groupId = value.GroupId;
			value = weaponConfigByWeaponId.Value;
			if (groupId == value.GroupId)
			{
				value = weaponConfigByWeaponId2.Value;
				int quality = value.Quality;
				value = weaponConfigByWeaponId.Value;
				if (quality == value.Quality)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Weapon_Synthesis_Failed");
		}
		else
		{
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoRefineWeapon(kurotatoCardTip.SelectId));
		}
	}

	private void OnClickSell()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		IKurotatoCardTip kurotatoCardTip = CardData[Index];
		if (KurotatoModel.Instance.GetHoldWeaponData().Count <= 1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Weapon_Quantity_Min");
		}
		else if (kurotatoCardTip.CardType == EKurotatoCardType.Weapon)
		{
			if (KurotatoModel.Instance.HideSellWeaponConfirmBox)
			{
				UniTaskExtensions.Forget(DoSellWeapon(kurotatoCardTip.SelectId));
			}
			else
			{
				OpenSellWeaponConfirm(kurotatoCardTip.SelectId);
			}
		}
	}

	private void OpenSellWeaponConfirm(int weaponIncId)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoSellWeaponConfirm);
		string text = ((Index < Price.Count) ? Price[Index].ToString() : "0");
		confirmBoxDataNew.SetTextArgs(text ?? "");
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "Text_ItemRecycleConfirmToggle_text";
		confirmBoxDataNew.SetToggleFunction(OnToggleSellWeaponConfirm);
		Action value = () =>
		{
			KurotatoModel.Instance.HideSellWeaponConfirmBox = false;
		};
		confirmBoxDataNew.FunctionMap[0] = value;
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(DoSellWeapon(weaponIncId));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnToggleSellWeaponConfirm(bool isSelectedOn)
	{
		KurotatoModel.Instance.HideSellWeaponConfirmBox = isSelectedOn;
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CDoSellWeapon_003Ed__35))]
	private UniTask DoSellWeapon(int weaponIncId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoSellWeapon_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.weaponIncId = weaponIncId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoSellWeapon_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnUpdateWeapon()
	{
		SyncWeaponDataAndRefresh();
	}

	private void OnWeaponRefined(int newWeaponIncId)
	{
		SyncWeaponDataAndRefresh(newWeaponIncId);
	}

	private void OnClickGrid(IKurotatoSmallItemGridData data, EToggleState state, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectItem?.SetSelected(bSelected: false);
			Index = gridIndex;
			RefreshItemTip();
		}
	}
}
