using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackView : UiTickViewBase
{
	private enum EComponents
	{
		PnlShop,
		PnlBench,
		PnlBackpack,
		ItemCaption,
		PnlTop,
		BtnLevelDetail,
		BtnCollection,
		TogLayer,
		SpineActor,
		PnlChat,
		TxtChat,
		TxtHp,
		PnlHpAdd,
		TxtHpAdd,
		ItemFight,
		PnlMobileDrag,
		BtnMask,
		TopPos,
		BottomPos,
		ItemTips,
		PnlDragRoot,
		AchievementTips,
		EventPanel,
		ItemBag,
		ItemBagItem,
		ContentOption,
		BtnOptionRevert,
		BtnOptionSell,
		BtnOptionRotate,
		BtnOptionReplace,
		TxtOptionSellNum,
		PnlPcHotKey,
		ItemEvent01,
		ItemEvent02,
		ItemEvent03,
		BtnRoleOccupation,
		BtnChooseRecover
	}

	[Flags]
	private enum ETipsReason
	{
		None = 0,
		Selected = 1,
		Hover = 2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAchievementTips_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				DangoBrawlAchievementTips dangoBrawlAchievementTips = (dangoBrawlBackpackView.AchievementTipsPanel = new DangoBrawlAchievementTips());
				UUIItem item = dangoBrawlBackpackView.GetItem(21);
				if (item != null)
				{
					UniTask val2 = dangoBrawlAchievementTips.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAchievementTips_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_00b2;
				}
				Log.Instance.Error((ELogModule)348, (ELogAuthor)107, "CreateAchievementTips 失败：AchievementTips 组件未注册或蓝图缺失", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00b2:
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
	private struct _003CCreateBackpackPanel_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlPnlBackpack dangoBrawlPnlBackpack = (dangoBrawlBackpackView.BackpackPanel = new DangoBrawlPnlBackpack());
					dangoBrawlPnlBackpack.SetGridSize(136);
					dangoBrawlPnlBackpack.SetBagTemplate(dangoBrawlBackpackView.GetItem(23));
					dangoBrawlPnlBackpack.SetBagItemTemplate(dangoBrawlBackpackView.GetItem(24));
					UniTask val = dangoBrawlPnlBackpack.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(2)).GetOwner(), dangoBrawlBackpackView.ActData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBackpackPanel_003Ed__68>(ref val2, ref this);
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
	private struct _003CCreateBenchPanel_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlPnlBench dangoBrawlPnlBench = (dangoBrawlBackpackView.BenchPanel = new DangoBrawlPnlBench());
					dangoBrawlPnlBench.SetGridSize(136);
					dangoBrawlPnlBench.SetBagTemplate(dangoBrawlBackpackView.GetItem(23));
					dangoBrawlPnlBench.SetBagItemTemplate(dangoBrawlBackpackView.GetItem(24));
					UniTask val = dangoBrawlPnlBench.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(1)).GetOwner(), dangoBrawlBackpackView.ActData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBenchPanel_003Ed__67>(ref val2, ref this);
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
	private struct _003CCreateCaptionItem_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PopupCaptionItem popupCaptionItem = (dangoBrawlBackpackView.CaptionItem = new PopupCaptionItem());
					popupCaptionItem.SetCloseCallBack(dangoBrawlBackpackView.OnCloseBtnClick);
					popupCaptionItem.SetHelpCallBack(dangoBrawlBackpackView.OnHelpBtnCallBack);
					UniTask val = popupCaptionItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionItem_003Ed__72>(ref val2, ref this);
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
	private struct _003CCreateEventInfoPanel_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private DangoBrawlEventInfoPanel _003CeventInfoPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CeventInfoPanel_003E5__2 = new DangoBrawlEventInfoPanel();
					dangoBrawlBackpackView.EventInfoPanel = _003CeventInfoPanel_003E5__2;
					UniTask val = _003CeventInfoPanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(22)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEventInfoPanel_003Ed__71>(ref val2, ref this);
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
				_003CeventInfoPanel_003E5__2.SetUiActive(visibility: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CeventInfoPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CeventInfoPanel_003E5__2 = null;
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
	private struct _003CCreateFightPanel_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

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
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = (dangoBrawlBackpackView.FightPanel = new DangoBrawlBackpackFight()).CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(14)).GetOwner(), dangoBrawlBackpackView.ActData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFightPanel_003Ed__65>(ref val2, ref this);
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
	private struct _003CCreateItemTips_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlItemTipsBase dangoBrawlItemTipsBase = (dangoBrawlBackpackView.ItemTips = new DangoBrawlItemTipsBase());
					dangoBrawlBackpackView.ItemTips.SetMaskAttach(dangoBrawlBackpackView.GetButton(16));
					dangoBrawlBackpackView.ItemTips.OnCombineInfoClick = dangoBrawlBackpackView.OnItemTipsCombineInfoClick;
					UniTask val = dangoBrawlItemTipsBase.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(19)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTips_003Ed__69>(ref val2, ref this);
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
				dangoBrawlBackpackView.ItemTips.SetTipsVisible(isVisible: false);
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
	private struct _003CCreateOccupationBtnItem_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private DangoBrawlBackpackOccupationBtnItem _003CoccupationBtnItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CoccupationBtnItem_003E5__2 = new DangoBrawlBackpackOccupationBtnItem();
					dangoBrawlBackpackView.BtnRoleOccupation = _003CoccupationBtnItem_003E5__2;
					UniTask val = _003CoccupationBtnItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(35)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateOccupationBtnItem_003Ed__73>(ref val2, ref this);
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
				int roleId = dangoBrawlBackpackView.ActData.GetRoleId();
				Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
				DangoBrawlBackpackOccupationBtnItem dangoBrawlBackpackOccupationBtnItem = _003CoccupationBtnItem_003E5__2;
				DangoBrawlRole value = roleConfigById.Value;
				dangoBrawlBackpackOccupationBtnItem.Refresh(value.OccupationId);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CoccupationBtnItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CoccupationBtnItem_003E5__2 = null;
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
	private struct _003CCreateRoleSpine_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__2;

		private LoadAsyncPromise<USpineSkeletonDataAsset> _003CskeletonPromise_003E5__3;

		private USpineAtlasAsset _003Catlas_003E5__4;

		private Awaiter<USpineAtlasAsset> _003C_003Eu__1;

		private Awaiter<USpineSkeletonDataAsset> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter<USpineAtlasAsset> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014b;
				}
				Awaiter<USpineSkeletonDataAsset> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				}
				dangoBrawlBackpackView.CancelLoadRoleSpine();
				int roleId = dangoBrawlBackpackView.ActData.GetRoleId();
				if (roleId > 0)
				{
					Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
					if (roleConfigById.HasValue)
					{
						DangoBrawlRole value = roleConfigById.Value;
						if (!string.IsNullOrEmpty(value.SpineAtlasPath))
						{
							value = roleConfigById.Value;
							if (!string.IsNullOrEmpty(value.SpineSkeletonDataPath))
							{
								_003Cspine_003E5__2 = dangoBrawlBackpackView.GetSpine(8);
								if (_003Cspine_003E5__2 != null && ((UnrealObject)_003Cspine_003E5__2).IsValid())
								{
									value = roleConfigById.Value;
									LoadAsyncPromise<USpineAtlasAsset> loadAsyncPromise = new LoadAsyncPromise<USpineAtlasAsset>(value.SpineAtlasPath, (EResourceLoadPriority)100);
									value = roleConfigById.Value;
									_003CskeletonPromise_003E5__3 = new LoadAsyncPromise<USpineSkeletonDataAsset>(value.SpineSkeletonDataPath, (EResourceLoadPriority)100);
									dangoBrawlBackpackView.SpineAtlasPromise = loadAsyncPromise;
									dangoBrawlBackpackView.SpineSkeletonPromise = _003CskeletonPromise_003E5__3;
									val = loadAsyncPromise.Promise.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<USpineAtlasAsset>, _003CCreateRoleSpine_003Ed__75>(ref val, ref this);
										return;
									}
									goto IL_014b;
								}
							}
						}
					}
				}
				goto end_IL_000e;
				IL_014b:
				USpineAtlasAsset result = val.GetResult();
				_003Catlas_003E5__4 = result;
				val2 = _003CskeletonPromise_003E5__3.Promise.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<USpineSkeletonDataAsset>, _003CCreateRoleSpine_003Ed__75>(ref val2, ref this);
					return;
				}
				goto IL_01bc;
				IL_01bc:
				USpineSkeletonDataAsset result2 = val2.GetResult();
				if (_003Catlas_003E5__4 != null && result2 != null && ((UnrealObject)_003Cspine_003E5__2).IsValid())
				{
					((USpineSkeletonComponent)_003Cspine_003E5__2).Atlas = _003Catlas_003E5__4;
					((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData = result2;
					dangoBrawlBackpackView.SpineAtlasPromise = null;
					dangoBrawlBackpackView.SpineSkeletonPromise = null;
					_003Cspine_003E5__2.SetAnimation(0, "Idle_Fight", true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cspine_003E5__2 = null;
				_003CskeletonPromise_003E5__3 = null;
				_003Catlas_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cspine_003E5__2 = null;
			_003CskeletonPromise_003E5__3 = null;
			_003Catlas_003E5__4 = null;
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
	private struct _003CCreateShopPanel_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DangoBrawlPnlShop dangoBrawlPnlShop = (dangoBrawlBackpackView.ShopPanel = new DangoBrawlPnlShop());
					dangoBrawlPnlShop.SetRootSequencePlayer(dangoBrawlBackpackView.SequencePlayer);
					UniTask val = dangoBrawlPnlShop.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackView.GetItem(0)).GetOwner(), dangoBrawlBackpackView.ActData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateShopPanel_003Ed__66>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				if (dangoBrawlBackpackView.OpenParam is ActivityDangoBrawlData actData)
				{
					dangoBrawlBackpackView.ActData = actData;
					UniTask val2 = UniTask.WhenAll(new UniTask[10]
					{
						dangoBrawlBackpackView.CreateFightPanel(),
						dangoBrawlBackpackView.CreateShopPanel(),
						dangoBrawlBackpackView.CreateBenchPanel(),
						dangoBrawlBackpackView.CreateBackpackPanel(),
						dangoBrawlBackpackView.CreateItemTips(),
						dangoBrawlBackpackView.CreateAchievementTips(),
						dangoBrawlBackpackView.CreateEventInfoPanel(),
						dangoBrawlBackpackView.CreateRoleSpine(),
						dangoBrawlBackpackView.CreateCaptionItem(),
						dangoBrawlBackpackView.CreateOccupationBtnItem()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				dangoBrawlBackpackView.CreateSequencePlayer();
				dangoBrawlBackpackView.CreateOptionProxy();
				dangoBrawlBackpackView.CreateHotKeyProxy();
				dangoBrawlBackpackView.CreateTalkController();
				dangoBrawlBackpackView.WireTouchController();
				FVector uIWorldPosition = dangoBrawlBackpackView.GetItem(17).GetUIWorldPosition();
				FVector uIWorldPosition2 = dangoBrawlBackpackView.GetItem(18).GetUIWorldPosition();
				dangoBrawlBackpackView.BackpackPanel?.SetItemTips(dangoBrawlBackpackView.ItemTips);
				dangoBrawlBackpackView.BenchPanel?.SetItemTips(dangoBrawlBackpackView.ItemTips);
				dangoBrawlBackpackView.ShopPanel?.SetItemTips(dangoBrawlBackpackView.ItemTips);
				dangoBrawlBackpackView.BackpackPanel?.SetOffsetY(uIWorldPosition.Z);
				dangoBrawlBackpackView.BenchPanel?.SetOffsetY(uIWorldPosition2.Z);
				dangoBrawlBackpackView.ShopPanel?.SetOffsetY(uIWorldPosition.Z);
				dangoBrawlBackpackView.BindEvents();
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
	private struct _003CPlayEventChooseSeq_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int selectedIndex;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Expected Obj, but got Unknown
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0270;
				}
				if (selectedIndex >= 0)
				{
					UUIItem source = dangoBrawlBackpackView.GetItem(32 + selectedIndex);
					UUIItem val2 = source;
					UUIItem val3 = ((val2 != null) ? val2.GetParentAsUIItem() : null);
					if (source != null && ((UnrealObject)source).IsValid() && val3 != null && ((UnrealObject)val3).IsValid())
					{
						DangoBrawlEventInfoPanel eventInfoPanel = dangoBrawlBackpackView.EventInfoPanel;
						if (eventInfoPanel == null)
						{
							source.SetUIActive(false);
						}
						else
						{
							DangoBrawlInstBaseNotify? instBase = dangoBrawlBackpackView.ActData.InstBase;
							RepeatedField<int> val4 = ((instBase != null) ? instBase.ActiveEventIds : null);
							if (val4 == null || val4.Count == 0)
							{
								source.SetUIActive(false);
							}
							else
							{
								int selectedEventId = val4[val4.Count - 1];
								Nullable latestEventIconAbsPos = eventInfoPanel.GetLatestEventIconAbsPos(selectedEventId, out var iconIndex);
								if (latestEventIconAbsPos.HasValue)
								{
									FVector lGUISpaceAbsolutePosition = val3.GetLGUISpaceAbsolutePosition();
									FVector lGUISpaceAbsolutePosition2 = source.GetLGUISpaceAbsolutePosition();
									float startX = lGUISpaceAbsolutePosition2.X - lGUISpaceAbsolutePosition.X;
									float startY = lGUISpaceAbsolutePosition2.Y - lGUISpaceAbsolutePosition.Y;
									float endX = latestEventIconAbsPos.Value.X - lGUISpaceAbsolutePosition.X;
									float endY = latestEventIconAbsPos.Value.Y - lGUISpaceAbsolutePosition.Y;
									source.SetUIActive(true);
									dangoBrawlBackpackView.SequencePlayer?.PlaySequencePurely((iconIndex == 0) ? "EventGL" : "EventGR");
									dangoBrawlBackpackView.EventFlyTween?.Destroy();
									dangoBrawlBackpackView.EventFlyTween = new LguiFloatTween();
									UniTaskCompletionSource tcs = new UniTaskCompletionSource();
									dangoBrawlBackpackView.EventFlyTween.BindUpdateTween((float t) =>
									{
										//IL_0045: Unknown result type (might be due to invalid IL or missing references)
										if (((UnrealObject)source).IsValid())
										{
											source.SetUIRelativeLocation(new FVector(startX + (endX - startX) * t, startY + (endY - startY) * t, 0f));
										}
									});
									dangoBrawlBackpackView.EventFlyTween.BindCompleteTween(() =>
									{
										source.SetUIActive(false);
										tcs.TrySetResult();
									});
									dangoBrawlBackpackView.EventFlyTween.PlayTween(0f, 1f, 0.5f);
									UniTask task = tcs.Task;
									val = task.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEventChooseSeq_003Ed__123>(ref val, ref this);
										return;
									}
									goto IL_0270;
								}
								source.SetUIActive(false);
							}
						}
					}
				}
				goto end_IL_000e;
				IL_0270:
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
	private struct _003CRefreshEventInfoPanel_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				DangoBrawlInstBaseNotify? instBase = dangoBrawlBackpackView.ActData.InstBase;
				RepeatedField<int> val2 = ((instBase != null) ? instBase.ActiveEventIds : null);
				if (val2 != null && val2.Count != 0)
				{
					dangoBrawlBackpackView.EventInfoPanel?.SetUiActive(visibility: true);
					UniTask val3 = dangoBrawlBackpackView.EventInfoPanel.Refresh((IReadOnlyList<int>)val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEventInfoPanel_003Ed__122>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				dangoBrawlBackpackView.EventInfoPanel?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00bb:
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
	private struct _003CRefreshThenPlayEventFly_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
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
						goto IL_00e4;
					}
					val2 = dangoBrawlBackpackView.RefreshEventInfoPanel();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshThenPlayEventFly_003Ed__121>(ref val, ref this);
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
				int selectedIndex = DangoBrawlModel.Instance.GetDataController()?.GetLastEventSelectIndex() ?? (-1);
				val2 = dangoBrawlBackpackView.PlayEventChooseSeq(selectedIndex);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshThenPlayEventFly_003Ed__121>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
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
	private struct _003CTryExitLayerMode_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IInteractionMode ctrl;

		public DangoBrawlBackpackView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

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
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackView dangoBrawlBackpackView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = ctrl.TryExit().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryExitLayerMode_003Ed__98>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					UUIExtendToggle? togLayer = dangoBrawlBackpackView.TogLayer;
					if (togLayer != null)
					{
						togLayer.SetToggleState((EToggleState)1, false, false, false);
					}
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

	private ActivityDangoBrawlData ActData;

	private DangoBrawlBackpackFight? FightPanel;

	private DangoBrawlPnlShop? ShopPanel;

	private DangoBrawlPnlBench? BenchPanel;

	private DangoBrawlPnlBackpack? BackpackPanel;

	private DangoBrawlItemTipsBase? ItemTips;

	private DangoBrawlEventInfoPanel? EventInfoPanel;

	private DangoBrawlBackpackOccupationBtnItem? BtnRoleOccupation;

	private ETipsReason TipsReasons;

	private EDragSourceKind SelectedTipsSource;

	private EDragSourceKind HoverTipsSource;

	private int SelectedTipsUid;

	private int HoverTipsUid;

	private TimerHandle? HoverTipsHideTimer;

	private DangoBrawlAchievementTips? AchievementTipsPanel;

	private int DisplayedHp;

	private bool IsOverweight;

	private bool IsSellPanelActive;

	private DangoBrawlBackpackTalkController? TalkController;

	private UiSequencePlayer? SequencePlayer;

	private PopupCaptionItem? CaptionItem;

	private DangoBrawlBackpackOptionProxy? OptionProxy;

	private DangoBrawlBackpackHotKeyProxy? HotKeyProxy;

	private LguiFloatTween? HpTween;

	private LguiFloatTween? EventFlyTween;

	private bool EventUpdateArrived;

	private bool ThreeChooseClosed;

	private LoadAsyncPromise<USpineAtlasAsset>? SpineAtlasPromise;

	private LoadAsyncPromise<USpineSkeletonDataAsset>? SpineSkeletonPromise;

	private bool IsLayerMode => DangoBrawlModel.Instance.GetDataController()?.GetViewLayerMode() ?? false;

	private bool IsInteracting
	{
		get
		{
			DangoBrawlTouchController? touch = Touch;
			if (touch == null || !touch.IsDragging)
			{
				return Touch?.IsFsmBlocking ?? false;
			}
			return true;
		}
	}

	private IDangoBrawlItemZone? BagZone => BackpackPanel;

	private IDangoBrawlItemZone? BenchZone => BenchPanel;

	private UUIItem? PnlTop => GetItem(4);

	private UUIItem? PnlDragRoot => GetItem(20);

	private UUIExtendToggle? TogLayer => GetExtendToggle(7);

	private UUIButtonComponent? BtnChooseRecover => GetButton(36);

	private DangoBrawlItemViewRegistry? ViewRegistry => DangoBrawlModel.Instance.GetViewRegistry();

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private IInteractionMode? Layer => DangoBrawlModel.Instance.GetTouchController()?.GetLayerMode();

	public DangoBrawlBackpackView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 37;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (29, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickLevelDetail));
		num++;
		span2[num] = (6, new Action(OnClickCollection));
		num++;
		span2[num] = (7, new Action<EToggleState>(OnToggleLayer));
		num++;
		span2[num] = (16, new Action(OnMaskBtnClick));
		num++;
		span2[num] = (36, new Action(OnChooseRevoverBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__55))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ViewRegistry?.RegisterBackpackView(this);
		InitWeightView();
		InitHpDeltaView();
		UniTaskExtensions.Forget(RefreshEventInfoPanel());
		RefreshOptionButtons();
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.BattleFloat, bVisible: true);
	}

	protected override void OnBeforeHide()
	{
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.BattleFloat, bVisible: false);
	}

	protected override void OnBeforeDestroy()
	{
		ViewRegistry?.UnregisterBackpackView(this);
		UnBindEvents();
		CancelHoverTipsHideTimer();
		CancelLoadRoleSpine();
		ClearTalkController();
		ClearSequencePlayer();
		ClearOptionProxy();
		ClearHotKeyProxy();
		UnwireTouchController();
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragWillBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragWillBegin));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlDragEndAnyWay, (Action)OnDragEndAnyWay);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnLayerModeChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnDangoBrawlBagOperated));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopComposed));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlFighterAttrChanged, (Action)OnFighterAttrChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlActiveEventsUpdated, (Action)OnActiveEventsUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlThreeChooseClosed, (Action)OnThreeChooseClosed);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnRoundStartEffectsReady);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlThreeChooseStateChanged, (Delegate)new Action<bool>(OnDangoBrawlChooseUiStateChanged));
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragWillBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragWillBegin));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragBegin, (Delegate)new Action<EDragSourceKind, int>(OnDragBegin));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragEnd, (Action)OnDragEnd);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlDragEndAnyWay, (Action)OnDragEndAnyWay);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlInteractionStateChanged, (Delegate)new Action<EInteractionState>(OnInteractionStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnLayerModeChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlItemHoveredChange, (Delegate)new Action<int, EDragSourceKind>(OnItemHoveredChange));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnDangoBrawlBagOperated));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopComposed));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFighterAttrChanged, (Action)OnFighterAttrChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlActiveEventsUpdated, (Action)OnActiveEventsUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlThreeChooseClosed, (Action)OnThreeChooseClosed);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCostChanged, (Action)OnCostChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnRoundStartEffectsReady);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlThreeChooseStateChanged, (Delegate)new Action<bool>(OnDangoBrawlChooseUiStateChanged));
	}

	public UUIItem? GetBenchHitItem()
	{
		return BenchPanel?.HitItem;
	}

	public UUIItem? GetBagHitItem()
	{
		return BackpackPanel?.HitItem;
	}

	public UUIItem? GetShopHitItem()
	{
		return ShopPanel?.HitItem;
	}

	[AsyncStateMachine(typeof(_003CCreateFightPanel_003Ed__65))]
	private UniTask CreateFightPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFightPanel_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFightPanel_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateShopPanel_003Ed__66))]
	private UniTask CreateShopPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShopPanel_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShopPanel_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBenchPanel_003Ed__67))]
	private UniTask CreateBenchPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBenchPanel_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBenchPanel_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBackpackPanel_003Ed__68))]
	public UniTask CreateBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBackpackPanel_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBackpackPanel_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemTips_003Ed__69))]
	public UniTask CreateItemTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTips_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTips_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAchievementTips_003Ed__70))]
	private UniTask CreateAchievementTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAchievementTips_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAchievementTips_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEventInfoPanel_003Ed__71))]
	private UniTask CreateEventInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEventInfoPanel_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEventInfoPanel_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionItem_003Ed__72))]
	private UniTask CreateCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionItem_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionItem_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateOccupationBtnItem_003Ed__73))]
	private UniTask CreateOccupationBtnItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateOccupationBtnItem_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateOccupationBtnItem_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateHotKeyProxy()
	{
		DangoBrawlTouchController? touch = Touch;
		if (touch == null || touch.GetInputPlatform() != EInputPlatform.Mobile)
		{
			HotKeyProxy = new DangoBrawlBackpackHotKeyProxy(GetItem(31));
			HotKeyProxy.Start();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRoleSpine_003Ed__75))]
	public UniTask CreateRoleSpine()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleSpine_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleSpine_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelLoadRoleSpine()
	{
		if (SpineAtlasPromise != null)
		{
			SpineAtlasPromise.CancelAsyncLoad();
			SpineAtlasPromise = null;
		}
		if (SpineSkeletonPromise != null)
		{
			SpineSkeletonPromise.CancelAsyncLoad();
			SpineSkeletonPromise = null;
		}
	}

	private void CreateSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
			HpTween = new LguiFloatTween();
			HpTween.SetCurrentEase((LTweenEase)12);
			HpTween.BindUpdateTween(OnHpTweenUpdate);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		HpTween?.Destroy();
		HpTween = null;
		EventFlyTween?.Destroy();
		EventFlyTween = null;
	}

	private void CreateTalkController()
	{
		ClearTalkController();
		TalkController = new DangoBrawlBackpackTalkController();
		DangoBrawlBackpackTalkController? talkController = TalkController;
		ActivityDangoBrawlData actData = ActData;
		UUIItem? item = GetItem(9);
		UUIText? text = GetText(10);
		DangoBrawlInstBaseNotify? instBase = ActData.InstBase;
		talkController.Init(actData, item, text, (instBase != null) ? instBase.RoleId : 0, SequencePlayer, GetSpine(8));
	}

	private void ClearTalkController()
	{
		TalkController?.Destroy();
		TalkController = null;
	}

	private void InitHpDeltaView()
	{
		int maxHpDelta = ActData.FightersServerData.GetMaxHpDelta();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UpdateHpView(ActData.MyFighterMaxHp - maxHpDelta);
		if (maxHpDelta > 0)
		{
			UpdateHpDeltaView(maxHpDelta);
		}
	}

	private void InitWeightView()
	{
		IsOverweight = CalcOverweight();
	}

	private void UpdateInteractiveVisual()
	{
		bool flag = IsInteracting || IsLayerMode;
		FightPanel?.SetFightBtnInteractive(!flag);
		ShopPanel?.SetRefreshBtnInteractive(!flag);
		BackpackPanel?.SetCombineActive(!flag);
	}

	private void UpdateDragOtherDimView()
	{
		bool isInteracting = IsInteracting;
		IReadOnlySet<int> excludeUids = (isInteracting ? CollectDraggingUids() : null);
		BackpackPanel?.SetDragOtherVisualState(isInteracting, excludeUids);
		BenchPanel?.SetDragOtherVisualState(isInteracting, excludeUids);
	}

	private void UpdateHpView(int hp, bool animate = false)
	{
		if (animate && DisplayedHp != hp)
		{
			HpTween?.PlayTween(DisplayedHp, hp, 0.35f);
		}
		else
		{
			HpTween?.KillTween();
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "DangoBrawlBattleUIText_030", new _003C_003Ez__ReadOnlySingleElementList<object>(hp));
		}
		DisplayedHp = hp;
	}

	private void UpdateHpDeltaView(int hpDelta)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(13), "DangoBrawlBattleUIText_002", new _003C_003Ez__ReadOnlySingleElementList<object>(hpDelta));
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(hpDelta > 0);
		}
		if (hpDelta > 0)
		{
			SequencePlayer?.PlaySequencePurely("HpStart");
		}
	}

	private void UpdateOverweightView()
	{
		bool flag = CalcOverweight();
		if (flag != IsOverweight)
		{
			IsOverweight = flag;
			SequencePlayer?.PlaySequencePurely(flag ? "OverweightIn" : "OverweightOut");
		}
	}

	private void SetDragVisualState(bool active)
	{
		UUIItem? pnlTop = PnlTop;
		if (pnlTop != null)
		{
			pnlTop.SetUIActive(!active);
		}
		CaptionItem?.SetUiActive(!active);
		UUIExtendToggle? togLayer = TogLayer;
		if (togLayer != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)togLayer).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!active);
			}
		}
		BtnRoleOccupation?.SetUiActive(!active);
		UpdateInteractiveVisual();
		UpdateDragOtherDimView();
	}

	private IReadOnlySet<int>? CollectDraggingUids()
	{
		IDragVisual dragVisual = Touch?.DraggingVisual ?? Touch?.GetInteractionFsm().GetPayLoad()?.Visual;
		if (dragVisual == null)
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int> { dragVisual.SourceUid };
		DragPayloadFollower[] followers = dragVisual.Followers;
		for (int i = 0; i < followers.Length; i++)
		{
			int myUid = followers[i].View.MyUid;
			if (myUid > 0)
			{
				hashSet.Add(myUid);
			}
		}
		return hashSet;
	}

	private void WireTouchController()
	{
		if (Touch == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)107, "WireTouchController: TouchController 为空，商店交互将失效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Touch.SetDragLayer(PnlDragRoot);
		UUIItem item = GetItem(23);
		if (item != null)
		{
			ViewRegistry?.SetProxyTemplate(EDangoBrawlTemplateType.Bag, item);
		}
		UUIItem item2 = GetItem(24);
		if (item2 != null)
		{
			ViewRegistry?.SetProxyTemplate(EDangoBrawlTemplateType.Item, item2);
		}
		UUIItem bagHitItem = GetBagHitItem();
		if (bagHitItem != null && BackpackPanel != null)
		{
			Touch.RegisterDropZone(new DangoBrawlDropZone
			{
				Kind = EDragTargetKind.Bag,
				HitItem = bagHitItem,
				BagExtra = BackpackPanel
			});
			ViewRegistry?.RegisterItemZone(EDragTargetKind.Bag, BackpackPanel);
		}
		UUIItem benchHitItem = GetBenchHitItem();
		if (BenchPanel != null && benchHitItem != null)
		{
			Touch.RegisterDropZone(new DangoBrawlDropZone
			{
				Kind = EDragTargetKind.Bench,
				HitItem = benchHitItem,
				BenchExtra = BenchPanel
			});
			ViewRegistry?.RegisterItemZone(EDragTargetKind.Bench, BenchPanel);
		}
		UUIItem shopHitItem = GetShopHitItem();
		if (shopHitItem != null)
		{
			Touch.RegisterDropZone(new DangoBrawlDropZone
			{
				Kind = EDragTargetKind.Shop,
				HitItem = shopHitItem
			});
		}
	}

	private void UnwireTouchController()
	{
		ViewRegistry?.UnregisterItemZone(EDragTargetKind.Bench);
		ViewRegistry?.UnregisterItemZone(EDragTargetKind.Bag);
		Touch?.UnregisterDropZone(EDragTargetKind.Bench);
		Touch?.UnregisterDropZone(EDragTargetKind.Bag);
		Touch?.UnregisterDropZone(EDragTargetKind.Shop);
		Touch?.SetDragLayer(null);
	}

	private bool CalcOverweight()
	{
		int num = DangoBrawlModel.Instance.GetDataController()?.GetDisplayCost() ?? 0;
		int num2 = ActData.FightersServerData.GetSelfFighter()?.Cost ?? 0;
		return num > num2;
	}

	private void SetSellPanelActive(bool active, int configId)
	{
		ShopPanel?.UpdateSellPanelInfo(configId);
		if (active != IsSellPanelActive)
		{
			IsSellPanelActive = active;
			SequencePlayer?.PlaySequencePurely(active ? "Grabsellin" : "GrabsellOut");
		}
	}

	private void ClearTipsReasonHover()
	{
		CancelHoverTipsHideTimer();
		HoverTipsUid = -1;
		SetTipsReason(ETipsReason.Hover, on: false);
	}

	private void ScheduleClearTipsReasonHover()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelHoverTipsHideTimer();
		HoverTipsHideTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			HoverTipsHideTimer = null;
			HoverTipsUid = -1;
			SetTipsReason(ETipsReason.Hover, on: false);
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelHoverTipsHideTimer()
	{
		TimerHandle? hoverTipsHideTimer = HoverTipsHideTimer;
		if (hoverTipsHideTimer != null)
		{
			hoverTipsHideTimer.Remove();
		}
		HoverTipsHideTimer = null;
	}

	private void TryEnterLayerMode(IInteractionMode ctrl)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!ctrl.TryEnter())
		{
			UUIExtendToggle? togLayer = TogLayer;
			if (togLayer != null)
			{
				togLayer.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTryExitLayerMode_003Ed__98))]
	private UniTask TryExitLayerMode(IInteractionMode ctrl)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryExitLayerMode_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ctrl = ctrl;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryExitLayerMode_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int BeginSellCoinHold()
	{
		return ShopPanel?.BeginSellCoinHold() ?? 0;
	}

	public int BeginGiveCoinHold()
	{
		return ShopPanel?.BeginCoinHoldWithFlush() ?? 0;
	}

	public void SetSellRaycastActive(bool active)
	{
		ShopPanel?.SetSellRaycastActive(active);
	}

	public void CancelSell(int token)
	{
		ShopPanel?.EndSellCoinHold(token, flush: false);
	}

	public void FlushCoinHold(int token)
	{
		ShopPanel?.EndSellCoinHold(token, flush: true);
	}

	public UUIItem? GetShopGoldItem()
	{
		return ShopPanel?.GetGoldItem();
	}

	public UUIItem? GetFirstCombineItemRootItem()
	{
		return BackpackPanel?.GetFirstCombineItemRootItem();
	}

	public bool IsFightBtnInteractive()
	{
		return FightPanel?.IsFightBtnInteractive() ?? false;
	}

	public void ClickFightBtn()
	{
		FightPanel?.ClickFight();
	}

	private void CreateOptionProxy()
	{
		OptionProxy = new DangoBrawlBackpackOptionProxy(ActData, GetItem(25), GetButton(26), GetButton(27), GetButton(28), GetButton(29), GetText(30));
		OptionProxy.Start();
	}

	private void ClearOptionProxy()
	{
		OptionProxy?.Destroy();
		OptionProxy = null;
	}

	private void ClearHotKeyProxy()
	{
		HotKeyProxy?.Destroy();
		HotKeyProxy = null;
	}

	private void RefreshOptionButtons()
	{
		OptionProxy?.RefreshOptionButtons();
	}

	private void AcceptFromOperated(EBagOpKind kind, int uid)
	{
		switch (kind)
		{
		case EBagOpKind.BagToBench:
			Migrate(uid, BagZone, BenchZone);
			break;
		case EBagOpKind.BenchToBag:
			Migrate(uid, BenchZone, BagZone);
			break;
		}
	}

	private void AcceptFromProxy(int uid, bool toBench)
	{
		if (ViewRegistry?.ConsumePendingProxy(uid) is ProxyVisual proxyVisual)
		{
			IDangoBrawlItemZone dangoBrawlItemZone = (toBench ? BenchZone : BagZone);
			DangoBrawlItemBase dangoBrawlItemBase = ResolveItemData(uid, dangoBrawlItemZone);
			if (dangoBrawlItemBase == null)
			{
				proxyVisual.Destroy();
				return;
			}
			DangoBrawlViewItemBase panel = proxyVisual.DetachInnerPanel();
			dangoBrawlItemZone?.AcceptPanel(panel, dangoBrawlItemBase);
		}
	}

	private void Migrate(int uid, IDangoBrawlItemZone? from, IDangoBrawlItemZone? to)
	{
		DangoBrawlViewItemBase dangoBrawlViewItemBase = from?.DetachPanel(uid);
		DangoBrawlItemBase dangoBrawlItemBase = ResolveItemData(uid, to);
		if (dangoBrawlViewItemBase != null && dangoBrawlItemBase != null)
		{
			to?.AcceptPanel(dangoBrawlViewItemBase, dangoBrawlItemBase);
		}
		else if (to == null || !to.TryRefreshPanel(uid))
		{
			to?.FallbackAddItemPanel(uid);
		}
	}

	private DangoBrawlItemBase? ResolveItemData(int uid, IDangoBrawlItemZone? targetZone)
	{
		if (targetZone == BagZone)
		{
			return ActData.BagpackData?.GetItem(uid);
		}
		if (targetZone == BenchZone)
		{
			return ActData.BenchData?.GetItem(uid);
		}
		return null;
	}

	private void OnSelectionChanged()
	{
		DangoBrawlSelection dangoBrawlSelection = Touch?.GetContext().GetSelection();
		if (dangoBrawlSelection != null && dangoBrawlSelection.Id > 0)
		{
			SelectedTipsSource = dangoBrawlSelection.Source;
			SelectedTipsUid = dangoBrawlSelection.Id;
			SetTipsReason(ETipsReason.Selected, on: true);
		}
		else
		{
			SelectedTipsUid = -1;
			SetTipsReason(ETipsReason.Selected, on: false);
		}
	}

	private void OnItemHoveredChange(int uid, EDragSourceKind source)
	{
		if (IsInteracting)
		{
			ClearTipsReasonHover();
		}
		else if (uid > 0)
		{
			CancelHoverTipsHideTimer();
			HoverTipsSource = source;
			HoverTipsUid = uid;
			SetTipsReason(ETipsReason.Hover, on: true);
		}
		else
		{
			ScheduleClearTipsReasonHover();
		}
	}

	private void SetTipsReason(ETipsReason reason, bool on)
	{
		TipsReasons = (on ? (TipsReasons | reason) : (TipsReasons & ~reason));
		if ((TipsReasons & ETipsReason.Selected) != 0)
		{
			ShowTipsFor(SelectedTipsSource, SelectedTipsUid, EDangoBrawlTipsOperationMode.Selected);
		}
		else if ((TipsReasons & ETipsReason.Hover) != 0)
		{
			ShowTipsFor(HoverTipsSource, HoverTipsUid, EDangoBrawlTipsOperationMode.Hover);
		}
		else
		{
			ItemTips?.SetTipsVisible(isVisible: false);
		}
	}

	private void ShowTipsFor(EDragSourceKind source, int uid, EDangoBrawlTipsOperationMode operationMode)
	{
		if (uid <= 0)
		{
			ItemTips?.SetTipsVisible(isVisible: false);
			return;
		}
		switch (source)
		{
		case EDragSourceKind.Bag:
			BackpackPanel?.RefreshItemTips(uid, operationMode);
			break;
		case EDragSourceKind.Bench:
			BenchPanel?.RefreshItemTips(uid, operationMode);
			break;
		case EDragSourceKind.Shop:
			ShopPanel?.RefreshItemTips(uid, operationMode);
			break;
		default:
			ItemTips?.SetTipsVisible(isVisible: false);
			break;
		}
	}

	private void TryPlayEventFly()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (EventUpdateArrived && ThreeChooseClosed)
		{
			EventUpdateArrived = false;
			ThreeChooseClosed = false;
			UniTaskExtensions.Forget(RefreshThenPlayEventFly());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshThenPlayEventFly_003Ed__121))]
	private UniTask RefreshThenPlayEventFly()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshThenPlayEventFly_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshThenPlayEventFly_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshEventInfoPanel_003Ed__122))]
	private UniTask RefreshEventInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEventInfoPanel_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEventInfoPanel_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEventChooseSeq_003Ed__123))]
	private UniTask PlayEventChooseSeq(int selectedIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEventChooseSeq_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectedIndex = selectedIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEventChooseSeq_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnStartSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnEndSequenceEvent(string sequenceStartEvent)
	{
		if (sequenceStartEvent == "HpStart")
		{
			UpdateHpView(ActData.MyFighterMaxHp, animate: true);
		}
	}

	private void OnHpTweenUpdate(float value)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "DangoBrawlBattleUIText_030", new _003C_003Ez__ReadOnlySingleElementList<object>((int)value));
	}

	private void OnItemTipsCombineInfoClick(DangoBrawlItemTipsData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
		{
			FocusConfigId = data.ItemId,
			AllowCombine = true,
			FocusUid = data.ItemUid.GetValueOrDefault(),
			UseActData = true,
			ShowIntoSelf = true,
			ShowSelfIntoOther = true
		});
	}

	private void OnFighterAttrChanged()
	{
		if (ActData.MyFighterMaxHp > DisplayedHp)
		{
			UpdateHpDeltaView(ActData.MyFighterMaxHp - DisplayedHp);
		}
		else
		{
			UpdateHpView(ActData.MyFighterMaxHp);
		}
		UpdateOverweightView();
	}

	private void OnCostChanged()
	{
		UpdateOverweightView();
	}

	private void OnRoundStartEffectsReady()
	{
		if (ActData.FightersServerData.GetCostDelta() > 0)
		{
			SequencePlayer?.PlaySequencePurely("WeightUp");
		}
	}

	private void OnDangoBrawlChooseUiStateChanged(bool show)
	{
		UUIButtonComponent? btnChooseRecover = BtnChooseRecover;
		if (btnChooseRecover != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)btnChooseRecover).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!show);
			}
		}
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlPauseView, EDangoBrawlPauseViewFrom.BackpackView);
	}

	private void OnHelpBtnCallBack()
	{
		TutorialController.Instance.OpenExclusiveTutorial(EExclusiveTutorialType.DangoBrawl);
	}

	private void OnClickLevelDetail()
	{
		DangoBrawlInstBaseNotify? instBase = ActData.InstBase;
		int levelId = ((instBase != null) ? instBase.ChallengeId : 0);
		DangoBrawlInstBaseNotify? instBase2 = ActData.InstBase;
		int retryCount = ((instBase2 != null) ? instBase2.LoseCount : 0);
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelDetailView, new DangoBrawlLevelDetailViewOpenData
		{
			LevelId = levelId,
			RetryCount = retryCount
		});
	}

	private void OnClickCollection()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlHandBookView);
	}

	private void OnMaskBtnClick()
	{
		Touch?.TryCancelInteraction();
	}

	private void OnChooseRevoverBtnClick()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlThreeChooseRecover);
	}

	private void OnToggleLayer(EToggleState state)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (Layer == null)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)107, "OnToggleLayer: Layer 为空，忽略切换", default(ReadOnlySpan<(string, object)>));
		}
		else if ((int)state == 1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips009");
			TryEnterLayerMode(Layer);
		}
		else
		{
			UniTaskExtensions.Forget(TryExitLayerMode(Layer));
		}
	}

	private void OnShopBought(int slotIndex, int uid, int configId, bool toBench)
	{
		AcceptFromProxy(uid, toBench);
	}

	private void OnShopComposed(int mainUid, int uid, int configId, bool toBench, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		if (ActivityDangoBrawlController.Instance.ConsumeComposeFirstUnlock)
		{
			AchievementTipsPanel?.ShowTips(configId);
		}
	}

	private void OnActiveEventsUpdated()
	{
		EventUpdateArrived = true;
		TryPlayEventFly();
	}

	private void OnThreeChooseClosed()
	{
		ThreeChooseClosed = true;
		TryPlayEventFly();
		UUIButtonComponent? btnChooseRecover = BtnChooseRecover;
		if (btnChooseRecover != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)btnChooseRecover).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(false);
			}
		}
	}

	private void OnDangoBrawlBagOperated(EBagOpKind kind, int uid)
	{
		AcceptFromOperated(kind, uid);
	}

	private void OnLayerModeChanged(bool isLayerMode)
	{
		UpdateInteractiveVisual();
		SequencePlayer?.PlaySequencePurely(isLayerMode ? "BagLayerIn" : "BagLayerOut");
	}

	private void OnDragWillBegin(EDragSourceKind source, int uid)
	{
		ClearTipsReasonHover();
	}

	private void OnDragBegin(EDragSourceKind source, int configId)
	{
		SetDragVisualState(active: true);
		SetSellPanelActive(!IsLayerMode && (source == EDragSourceKind.Bag || source == EDragSourceKind.Bench), configId);
		DangoBrawlTouchController? touch = Touch;
		if (touch != null && touch.GetInputPlatform() == EInputPlatform.Mobile)
		{
			SequencePlayer?.PlaySequencePurely("TipsIn");
		}
	}

	private void OnDragEnd()
	{
		SetSellPanelActive(active: false, 0);
		SetDragVisualState(active: false);
	}

	private void OnDragEndAnyWay()
	{
		DangoBrawlTouchController? touch = Touch;
		if (touch != null && touch.GetInputPlatform() == EInputPlatform.Mobile)
		{
			SequencePlayer?.PlaySequencePurely("TipsOut");
		}
	}

	private void OnInteractionStateChanged(EInteractionState state)
	{
		switch (state)
		{
		case EInteractionState.Idle:
		{
			SetDragVisualState(active: false);
			DangoBrawlTouchController? touch = Touch;
			if (touch == null || !touch.IsDragging)
			{
				SetSellPanelActive(active: false, 0);
			}
			break;
		}
		case EInteractionState.Holding:
		case EInteractionState.Sticky:
		{
			SetDragVisualState(active: true);
			InteractionPayload interactionPayload = Touch?.GetInteractionFsm().GetPayLoad();
			EDragSourceKind? eDragSourceKind = interactionPayload?.Visual.Source;
			bool active = !IsLayerMode && (eDragSourceKind == EDragSourceKind.Bag || eDragSourceKind == EDragSourceKind.Bench);
			SetSellPanelActive(active, interactionPayload?.Visual.ConfigId ?? 0);
			break;
		}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 2 && configParams[0] == "StoreItem" && int.TryParse(configParams[1], out var result))
		{
			UUIItem val = ShopPanel?.GetGoodsSlotRootItem(result - 1);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams.Length == 2 && configParams[0] == "CombineItem" && int.TryParse(configParams[1], out var result2))
		{
			UUIItem val2 = BackpackPanel?.GetCombineItemRootItem(result2 - 1);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		if (configParams.Length == 2 && configParams[0] == "Bag" && int.TryParse(configParams[1], out var result3))
		{
			UUIItem val3 = BackpackPanel?.GetBagRootItem(result3 - 1);
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		if (configParams.Length == 1 && configParams[0] == "FirstWeaponWeight")
		{
			UUIItem val4 = BackpackPanel?.GetFirstWeaponWeightRootItem();
			if (val4 == null)
			{
				return null;
			}
			return new UUIItem[2] { val4, val4 };
		}
		return null;
	}
}
