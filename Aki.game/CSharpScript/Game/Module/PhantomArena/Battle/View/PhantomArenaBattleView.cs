using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Area;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.Opponent;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaBattleView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int OwnHandItem = 0;

		public const int OwnFunctionalItem = 1;

		public const int OpponentHandItem = 2;

		public const int OpponentFunctionalItem = 3;

		public const int DragRootItem = 4;

		public const int HideLayoutBtn = 5;

		public const int SkillTriggerAttachItem = 6;

		public const int TimeEndBtn = 7;

		public const int CardLibrary = 8;

		public const int AttachItem = 9;

		public const int OwnRoleItem = 10;

		public const int OpponentRoleItem = 11;

		public const int OwnCardLibraryNum = 12;

		public const int OpponentCardLibraryNum = 13;

		public const int TipsItem = 14;

		public const int CaptionItem = 15;

		public const int RoundNum = 16;

		public const int OwnCardLibraryItem = 17;

		public const int OpponentCardLibraryItem = 18;

		public const int LimitText = 19;

		public const int RoundEffect = 20;

		public const int HeadItem = 21;

		public const int OwnFiledItem = 22;

		public const int OpponentFiledItem = 23;

		public const int OpponentLibrarySprite = 24;

		public const int OwnLibrarySprite = 25;

		public const int DesktopBg = 26;

		public const int FieldBg = 27;

		public const int FieldAttachItem = 28;

		public const int NiagaraPlayer = 29;

		public const int NiagaraNpc = 30;

		public const int NiagaraNpcStart = 31;

		public const int NiagaraPlayerElement = 32;

		public const int AttachDetailsTipsItem = 33;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCardLibrary_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.CardRecycle = new PhantomArenaCardRecycle();
					phantomArenaBattleView.Proxy.CardRecycle.RegisterViewProxy(phantomArenaBattleView.Proxy);
					UniTask val = phantomArenaBattleView.Proxy.CardRecycle.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCardLibrary_003Ed__12>(ref val2, ref this);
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
	private struct _003CInitChooseCardPanel_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.ChooseCardPanel = new PhantomArenaChooseCardPanel();
					phantomArenaBattleView.Proxy.ChooseCardPanel.RegisterViewProxy(phantomArenaBattleView.Proxy);
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "UiView_CardChoose" : "UiView_CardChooseNew");
					UniTask val = phantomArenaBattleView.Proxy.ChooseCardPanel.CreateByResourceIdAsync(resourceId, phantomArenaBattleView.GetItem(9));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChooseCardPanel_003Ed__17>(ref val2, ref this);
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
	private struct _003CInitDesktopBg_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "OldPnlDesktopBg" : "NewPnlDesktopBg");
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					val = phantomArenaBattleView.LoadPrefabAsync(resourcePath, phantomArenaBattleView.GetItem(26)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitDesktopBg_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				phantomArenaBattleView.DesktopBg = result;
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
	private struct _003CInitDetailsTips_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.DetailsTipsItem = new PhantomArenaBattleDetailsTips();
					phantomArenaBattleView.Proxy.DetailsTipsItem.SetMaskAttach(phantomArenaBattleView.GetItem(21));
					UniTask val = phantomArenaBattleView.Proxy.DetailsTipsItem.CreateByResourceIdAsync("PnlCardTips", phantomArenaBattleView.GetItem(33));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDetailsTips_003Ed__14>(ref val2, ref this);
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
	private struct _003CInitDiscardPanel_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.DiscardPanel = new PhantomArenaDiscardCardPanel();
					phantomArenaBattleView.Proxy.DiscardPanel.RegisterViewProxy(phantomArenaBattleView.Proxy);
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "UiView_CardBusted" : "UiView_CardBustedNew");
					UniTask val = phantomArenaBattleView.Proxy.DiscardPanel.CreateByResourceIdAsync(resourceId, phantomArenaBattleView.GetItem(9));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDiscardPanel_003Ed__16>(ref val2, ref this);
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
	private struct _003CInitLibrarySprite_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				if (!PhantomArenaBattleModel.Instance.IsOldBvb)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_DesktopCardAll");
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleView.SetSpriteAsync(resourcePath, phantomArenaBattleView.GetSprite(24), setSize: true),
						phantomArenaBattleView.SetSpriteAsync(resourcePath, phantomArenaBattleView.GetSprite(25), setSize: true)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLibrarySprite_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00bd;
				}
				goto end_IL_000e;
				IL_00bd:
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
	private struct _003CInitOpponentArea_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.OpponentArea = new OpponentArea();
					phantomArenaBattleView.Proxy.OpponentArea.RegisterViewProxy(phantomArenaBattleView.Proxy);
					UniTask val = phantomArenaBattleView.Proxy.OpponentArea.InitArea(phantomArenaBattleView.GetLayoutBase(2), phantomArenaBattleView.GetItem(3), phantomArenaBattleView.GetItem(11), phantomArenaBattleView.GetItem(23));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOpponentArea_003Ed__11>(ref val2, ref this);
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
	private struct _003CInitOwnArea_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.OwnArea = new PhantomArenaOwnArea();
					phantomArenaBattleView.Proxy.OwnArea.RegisterViewProxy(phantomArenaBattleView.Proxy);
					UniTask val = phantomArenaBattleView.Proxy.OwnArea.InitArea(phantomArenaBattleView.GetItem(0), phantomArenaBattleView.GetItem(1), phantomArenaBattleView.GetItem(10), phantomArenaBattleView.GetItem(22));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOwnArea_003Ed__10>(ref val2, ref this);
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
	private struct _003CInitSkillTips_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.SkillTipsItem = new PhantomArenaBattleSkillTips();
					UniTask val = phantomArenaBattleView.Proxy.SkillTipsItem.CreateByResourceIdAsync("PnlSkillTips", phantomArenaBattleView.GetItem(14));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillTips_003Ed__15>(ref val2, ref this);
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
	private struct _003CInitSkillTriggerMask_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.SkillTriggerMask = new PhantomArenaSkillTriggerMask();
					phantomArenaBattleView.Proxy.SkillTriggerMask.RegisterViewProxy(phantomArenaBattleView.Proxy);
					UniTask val = phantomArenaBattleView.Proxy.SkillTriggerMask.CreateByResourceIdAsync("UiItem_SkillRelease", phantomArenaBattleView.GetItem(6));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSkillTriggerMask_003Ed__18>(ref val2, ref this);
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
	private struct _003CInitTipsItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.Proxy.TipsItem = new PhantomArenaBattleTips();
					string resourceId = (PhantomArenaBattleModel.Instance.IsOldBvb ? "UiItem_CardTips" : "UiItem_CardTipsNew");
					UniTask val = phantomArenaBattleView.Proxy.TipsItem.CreateByResourceIdAsync(resourceId, phantomArenaBattleView.GetItem(14));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTipsItem_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleView.InitCaption();
					UniTask val = UniTask.WhenAll(new UniTask[11]
					{
						phantomArenaBattleView.InitDesktopBg(),
						phantomArenaBattleView.InitLibrarySprite(),
						phantomArenaBattleView.InitOwnArea(),
						phantomArenaBattleView.InitOpponentArea(),
						phantomArenaBattleView.InitCardLibrary(),
						phantomArenaBattleView.InitTipsItem(),
						phantomArenaBattleView.InitDetailsTips(),
						phantomArenaBattleView.InitSkillTips(),
						phantomArenaBattleView.InitDiscardPanel(),
						phantomArenaBattleView.InitChooseCardPanel(),
						phantomArenaBattleView.InitSkillTriggerMask()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				phantomArenaBattleView.Proxy.ProcessManager.InitStateMap();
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
	private struct _003CPlayShowFieldEffect_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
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
						goto IL_0131;
					}
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaBattleView.RefreshPlayerTexture(),
						phantomArenaBattleView.RefreshNiagaraPlayer()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowFieldEffect_003Ed__36>(ref val, ref this);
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
				PhantomArenaFieldData fieldData = PhantomArenaBattleModel.Instance.OwnData.FieldData;
				if (fieldData != null)
				{
					AudioSystem.Instance.PostEvent(fieldData.FieldAudio);
				}
				phantomArenaBattleView.SetNiagaraPlayerActive(value: true);
				val2 = phantomArenaBattleView.UiViewSequence.PlaySequenceAsync("FieldRelease", new CustomPromise<bool>());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowFieldEffect_003Ed__36>(ref val, ref this);
					return;
				}
				goto IL_0131;
				IL_0131:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.OnPhantomArenaPlayFieldEffect);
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
	private struct _003CRefreshNiagaraPlayer_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				PhantomArenaFieldData fieldData = PhantomArenaBattleModel.Instance.OwnData.FieldData;
				if (fieldData != null)
				{
					UUINiagara uiNiagara = phantomArenaBattleView.GetUiNiagara(29);
					if (!StringUtils.IsBlank(fieldData.BaseColor))
					{
						FColor val2 = FColor.FromHex(fieldData.BaseColor);
						FLinearColor val3 = new FLinearColor(ref val2);
						uiNiagara.SetNiagaraVarLinearColor("Base_Color", val3);
					}
					if (!StringUtils.IsBlank(fieldData.BackGroundColor))
					{
						FColor val2 = FColor.FromHex(fieldData.BackGroundColor);
						FLinearColor val4 = new FLinearColor(ref val2);
						uiNiagara.SetNiagaraVarLinearColor("Background_Color", val4);
					}
					UUINiagara uiNiagara2 = phantomArenaBattleView.GetUiNiagara(32);
					UniTask val5 = phantomArenaBattleView.SetNiagaraSystemByPathAsync(fieldData.FieldElementNiagara, uiNiagara2);
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNiagaraPlayer_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				goto end_IL_000e;
				IL_00ff:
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
	private struct _003CRefreshPlayerTexture_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleView _003C_003E4__this;

		private PhantomArenaFieldData _003CfieldData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleView phantomArenaBattleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				_003CfieldData_003E5__2 = PhantomArenaBattleModel.Instance.OwnData.FieldData;
				UniTask val2;
				if (_003CfieldData_003E5__2 != null)
				{
					if (_003CfieldData_003E5__2.FieldActivateMaterial != null)
					{
						val2 = phantomArenaBattleView.SetTextureCustomMaterialAsync(_003CfieldData_003E5__2.FieldActivateMaterial, phantomArenaBattleView.GetTexture(27));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerTexture_003Ed__43>(ref val, ref this);
							return;
						}
						goto IL_00b4;
					}
					goto IL_00bb;
				}
				goto end_IL_000e;
				IL_00bb:
				if (_003CfieldData_003E5__2.FieldBg != null)
				{
					val2 = phantomArenaBattleView.SetTextureAsync(_003CfieldData_003E5__2.FieldBg, phantomArenaBattleView.GetTexture(27));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerTexture_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				goto end_IL_000e;
				IL_00b4:
				val.GetResult();
				goto IL_00bb;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfieldData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfieldData_003E5__2 = null;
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

	private PhantomArenaBattleProxy Proxy;

	protected AActor DesktopBg;

	protected bool FirstShowDirty = true;

	protected LguiFloatTween DissolveTween;

	protected override void OnRegisterComponent()
	{
		Proxy = new PhantomArenaBattleProxy();
		Proxy.RegisterView(this);
		OpenParam = Proxy;
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUISprite)),
			(25, typeof(UUISprite)),
			(26, typeof(UUIItem)),
			(27, typeof(UUITexture)),
			(28, typeof(UUIItem)),
			(29, typeof(UUINiagara)),
			(30, typeof(UUINiagara)),
			(31, typeof(UUINiagara)),
			(32, typeof(UUINiagara)),
			(33, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(Proxy.HideLayoutClick)),
			(7, new Action(Proxy.TimeEndClick))
		};
	}

	[AsyncStateMachine(typeof(_003CInitLibrarySprite_003Ed__7))]
	private UniTask InitLibrarySprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLibrarySprite_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLibrarySprite_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDesktopBg_003Ed__8))]
	private UniTask InitDesktopBg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDesktopBg_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDesktopBg_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitCaption()
	{
		Proxy.CaptionItem = new PopupCaptionItem(GetItem(15));
		Proxy.CaptionItem.SetCloseCallBack(Proxy.CloseClick);
		Proxy.CaptionItem.SetHelpCallBack(Proxy.HelpClick);
	}

	[AsyncStateMachine(typeof(_003CInitOwnArea_003Ed__10))]
	private UniTask InitOwnArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOwnArea_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOwnArea_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitOpponentArea_003Ed__11))]
	private UniTask InitOpponentArea()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOpponentArea_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOpponentArea_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCardLibrary_003Ed__12))]
	private UniTask InitCardLibrary()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCardLibrary_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCardLibrary_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTipsItem_003Ed__13))]
	private UniTask InitTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTipsItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTipsItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDetailsTips_003Ed__14))]
	private UniTask InitDetailsTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDetailsTips_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDetailsTips_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillTips_003Ed__15))]
	private UniTask InitSkillTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillTips_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillTips_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDiscardPanel_003Ed__16))]
	private UniTask InitDiscardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDiscardPanel_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDiscardPanel_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChooseCardPanel_003Ed__17))]
	private UniTask InitChooseCardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChooseCardPanel_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChooseCardPanel_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSkillTriggerMask_003Ed__18))]
	private UniTask InitSkillTriggerMask()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSkillTriggerMask_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSkillTriggerMask_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnStart()
	{
		DissolveTween = new LguiFloatTween();
		DissolveTween.SetCurrentEase((LTweenEase)12);
		DissolveTween.BindUpdateTween(OnDissolveTweenUpdate);
		SetNiagaraNpcActive(value: false);
		SetNiagaraPlayerActive(value: false);
		SetNiagaraNpcStartActive(value: false);
		Proxy.BanButtonClickModule.RegisterButton(GetButton(7));
		Proxy.BanButtonClickModule.RegisterButton(Proxy.CaptionItem.GetCloseBtn());
		Proxy.BanButtonClickModule.RegisterButton(Proxy.CaptionItem.GetHelpBtn());
	}

	protected override void OnBeforeShow()
	{
		if (FirstShowDirty)
		{
			FirstShowDirty = false;
		}
		else
		{
			Proxy.Show(isFromWorldDone: false);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OwnBattleStatusChange, (Delegate)new Action<IReadOnlyList<PhantomBattleRoleStatus>>(Proxy.OnOwnBattleStatusChange));
		EventSystem.Instance.Add(EEventName.OpponentBattleStatusChange, (Delegate)new Action<IReadOnlyList<PhantomBattleRoleStatus>>(Proxy.OnOpponentBattleStatusChange));
		EventSystem.Instance.Add(EEventName.OwnCardLibraryChange, (Action)Proxy.OnOwnCardLibraryChange);
		EventSystem.Instance.Add(EEventName.OpponentHandCardChange, (Action)Proxy.OnOpponentHandCardChange);
		EventSystem.Instance.Add(EEventName.OpponentCardLibraryChange, (Action)Proxy.OnOpponentCardLibraryChange);
		EventSystem.Instance.Add(EEventName.OwnHandCardAdd, (Delegate)new Action<IReadOnlyList<int>>(Proxy.OnOwnHandCardAdd));
		EventSystem.Instance.Add(EEventName.PhantomArenaTriggerSkillEffect, (Action)Proxy.OnTriggerSkillEffect);
		EventSystem.Instance.Add(EEventName.NotifyCardTaskData, (Delegate)new Action<bool>(Proxy.OnNotifyCardTaskData));
		EventSystem.Instance.Add(EEventName.OwnHandCardRemove, (Delegate)new Action<IReadOnlyList<int>>(Proxy.OnOwnHandCardRemove));
		EventSystem.Instance.Add(EEventName.PhantomArenaCardAttrRefresh, (Delegate)new Action<int>(Proxy.OnCardAttrRefresh));
		EventSystem.Instance.Add(EEventName.PhantomArenaCardFactorsRefresh, (Delegate)new Action<int>(Proxy.OnCardFactorsRefresh));
		EventSystem.Instance.Add(EEventName.NotifyBattleCardChange, (Delegate)new Action<bool, int, int>(Proxy.OnNotifyBattleCardChange));
		EventSystem.Instance.Add(EEventName.OwnBattleAttrChange, (Delegate)new Action<IReadOnlyList<PhantomBattleCardAttr>>(Proxy.OnOwnBattleAttrChange));
		EventSystem.Instance.Add(EEventName.OpponentBattleAttrChange, (Delegate)new Action<IReadOnlyList<PhantomBattleCardAttr>>(Proxy.OnOpponentBattleAttrChange));
		EventSystem.Instance.Add(EEventName.RefreshRound, (Action)Proxy.OnRefreshRound);
		EventSystem.Instance.Add(EEventName.RefreshBattleCardNum, (Action)Proxy.OnRefreshBattleCardNum);
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(Proxy.OnInputControllerMainTypeChange));
		EventSystem.Instance.Add(EEventName.RefreshHandCardState, (Action)Proxy.OnRefreshHandCardState);
		EventSystem.Instance.Add(EEventName.PhantomBattleBoardSettleNotify, (Action)Proxy.OnPhantomBattleBoardSettleNotify);
		EventSystem.Instance.Add(EEventName.OpponentSealFieldChange, (Delegate)new Action<int>(Proxy.OnOpponentSealFieldChange));
		EventSystem.Instance.Add(EEventName.OwnSealRecycleChange, (Delegate)new Action<int>(Proxy.OnOwnSealRecycleChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OwnBattleStatusChange, (Delegate)new Action<IReadOnlyList<PhantomBattleRoleStatus>>(Proxy.OnOwnBattleStatusChange));
		EventSystem.Instance.Remove(EEventName.OpponentBattleStatusChange, (Delegate)new Action<IReadOnlyList<PhantomBattleRoleStatus>>(Proxy.OnOpponentBattleStatusChange));
		EventSystem.Instance.Remove(EEventName.OwnCardLibraryChange, (Action)Proxy.OnOwnCardLibraryChange);
		EventSystem.Instance.Remove(EEventName.OpponentHandCardChange, (Action)Proxy.OnOpponentHandCardChange);
		EventSystem.Instance.Remove(EEventName.OpponentCardLibraryChange, (Action)Proxy.OnOpponentCardLibraryChange);
		EventSystem.Instance.Remove(EEventName.OwnHandCardAdd, (Delegate)new Action<IReadOnlyList<int>>(Proxy.OnOwnHandCardAdd));
		EventSystem.Instance.Remove(EEventName.PhantomArenaTriggerSkillEffect, (Action)Proxy.OnTriggerSkillEffect);
		EventSystem.Instance.Remove(EEventName.NotifyCardTaskData, (Delegate)new Action<bool>(Proxy.OnNotifyCardTaskData));
		EventSystem.Instance.Remove(EEventName.OwnHandCardRemove, (Delegate)new Action<IReadOnlyList<int>>(Proxy.OnOwnHandCardRemove));
		EventSystem.Instance.Remove(EEventName.PhantomArenaCardAttrRefresh, (Delegate)new Action<int>(Proxy.OnCardAttrRefresh));
		EventSystem.Instance.Remove(EEventName.PhantomArenaCardFactorsRefresh, (Delegate)new Action<int>(Proxy.OnCardFactorsRefresh));
		EventSystem.Instance.Remove(EEventName.NotifyBattleCardChange, (Delegate)new Action<bool, int, int>(Proxy.OnNotifyBattleCardChange));
		EventSystem.Instance.Remove(EEventName.OwnBattleAttrChange, (Delegate)new Action<IReadOnlyList<PhantomBattleCardAttr>>(Proxy.OnOwnBattleAttrChange));
		EventSystem.Instance.Remove(EEventName.OpponentBattleAttrChange, (Delegate)new Action<IReadOnlyList<PhantomBattleCardAttr>>(Proxy.OnOpponentBattleAttrChange));
		EventSystem.Instance.Remove(EEventName.RefreshRound, (Action)Proxy.OnRefreshRound);
		EventSystem.Instance.Remove(EEventName.RefreshBattleCardNum, (Action)Proxy.OnRefreshBattleCardNum);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(Proxy.OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.RefreshHandCardState, (Action)Proxy.OnRefreshHandCardState);
		EventSystem.Instance.Remove(EEventName.PhantomBattleBoardSettleNotify, (Action)Proxy.OnPhantomBattleBoardSettleNotify);
		EventSystem.Instance.Remove(EEventName.OpponentSealFieldChange, (Delegate)new Action<int>(Proxy.OnOpponentSealFieldChange));
		EventSystem.Instance.Remove(EEventName.OwnSealRecycleChange, (Delegate)new Action<int>(Proxy.OnOwnSealRecycleChange));
	}

	protected override void OnBeforeDestroy()
	{
		Proxy.Destroy();
		DissolveTween.Destroy();
	}

	public UUIItem GetDragRootItem()
	{
		return GetItem(4);
	}

	public UUIItem GetOwnCardLibraryItem()
	{
		return GetItem(17);
	}

	public UUIItem GetOpponentCardLibraryItem()
	{
		return GetItem(18);
	}

	public UUIItem GetSkillTriggerAttachItem()
	{
		return GetItem(6);
	}

	public void SetCaptionItemActive(bool bActive)
	{
		GetItem(15).SetUIActive(bActive);
	}

	public void SetRoundEffectActive(bool bActive)
	{
		GetItem(20).SetUIActive(bActive);
	}

	public void RefreshOwnCardLibraryNum()
	{
		int cardLibraryNum = PhantomArenaBattleModel.Instance.OwnData.CardLibraryNum;
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "PhantomBattle_1022", new _003C_003Ez__ReadOnlySingleElementList<object>(cardLibraryNum));
	}

	public void RefreshOpponentCardLibraryNum()
	{
		int cardLibraryNum = PhantomArenaBattleModel.Instance.OpponentData.CardLibraryNum;
		LguiUtil.Instance.SetLocalTextNew(GetText(13), "PhantomBattle_1022", new _003C_003Ez__ReadOnlySingleElementList<object>(cardLibraryNum));
	}

	public void SetTimeEndBtnInteractive(bool bInteractive)
	{
		UUIButtonComponent button = GetButton(7);
		if (bInteractive)
		{
			Proxy.BanButtonClickModule.ResumeButton(button, "TimeEndBtn.SetTimeEndBtnInteractive");
		}
		else
		{
			Proxy.BanButtonClickModule.BanButton(button, "TimeEndBtn.SetTimeEndBtnInteractive");
		}
	}

	public void RefreshRoundNum()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
		PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
		int round = PhantomArenaBattleModel.Instance.Round;
		int maxRoundNum = phantomBattleChallengeConfig.MaxRoundNum;
		LguiUtil.Instance.SetLocalTextNew(GetText(16), "PhantomBattle_1082", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { round, maxRoundNum }));
	}

	public void RefreshLimitText()
	{
		int monsterCardLength = PhantomArenaBattleModel.Instance.OwnData.MonsterCardLength;
		GetText(19).SetText(monsterCardLength + "/" + 4, true);
	}

	[AsyncStateMachine(typeof(_003CPlayShowFieldEffect_003Ed__36))]
	public UniTask PlayShowFieldEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShowFieldEffect_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShowFieldEffect_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LockNpcField()
	{
		DissolveTween.PlayTween(0.55f, 0f, 0.5f);
	}

	public void UnlockNpcField()
	{
		RefreshNiagaraNpc();
		SetNiagaraNpcActive(value: true);
		UiViewSequence?.PlaySequencePurely("FieldReleaseNpc");
		DissolveTween.PlayTween(0f, 0.55f, 0.5f);
	}

	private void SetNiagaraNpcActive(bool value)
	{
		((UUIItem)GetUiNiagara(30)).SetUIActive(value);
	}

	private void SetNiagaraNpcStartActive(bool value)
	{
		((UUIItem)GetUiNiagara(31)).SetUIActive(value);
	}

	private void SetNiagaraPlayerActive(bool value)
	{
		((UUIItem)GetUiNiagara(29)).SetUIActive(value);
	}

	private void RefreshNiagaraNpc()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaFieldData fieldData = PhantomArenaBattleModel.Instance.OpponentData.FieldData;
		if (fieldData != null)
		{
			UUINiagara uiNiagara = GetUiNiagara(30);
			if (!StringUtils.IsBlank(fieldData.BaseColor))
			{
				FColor val = FColor.FromHex(fieldData.BaseColor);
				FLinearColor val2 = new FLinearColor(ref val);
				uiNiagara.SetNiagaraVarLinearColor("Base_Color", val2);
			}
			if (!StringUtils.IsBlank(fieldData.BackGroundColor))
			{
				FColor val = FColor.FromHex(fieldData.BackGroundColor);
				FLinearColor val3 = new FLinearColor(ref val);
				uiNiagara.SetNiagaraVarLinearColor("Background_Color", val3);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerTexture_003Ed__43))]
	private UniTask RefreshPlayerTexture()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPlayerTexture_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPlayerTexture_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNiagaraPlayer_003Ed__44))]
	private UniTask RefreshNiagaraPlayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNiagaraPlayer_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNiagaraPlayer_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UUIItem OnGetBlurRootItem()
	{
		if (Proxy.IsMainInVisible)
		{
			return RootItem;
		}
		if (Proxy.InPanelInteractType == EPhantomArenaBattlePanelInteractType.ChooseCardPanel)
		{
			return Proxy.ChooseCardPanel.GetRootItem();
		}
		if (Proxy.InPanelInteractType == EPhantomArenaBattlePanelInteractType.DiscardCardPanel)
		{
			return Proxy.DiscardPanel.GetRootItem();
		}
		return RootItem;
	}

	private void SetNiagaraNpcDissolve(float value)
	{
		GetUiNiagara(30).SetNiagaraVarFloat("Dissolve", value);
	}

	private void OnDissolveTweenUpdate(float value)
	{
		SetNiagaraNpcDissolve(value);
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "CardEffect":
		case "CardAttr":
		case "DetailCard":
		case "CardFullInfo":
			return Proxy.TipsItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "BattleCard":
		case "BattleCardById":
		case "BattleCardSkillById":
			if (configParams[1] == "Own")
			{
				return Proxy.OwnArea.FunctionalArea?.GetGuideUiItemAndUiItemForShowEx(configParams);
			}
			return Proxy.OpponentArea.FunctionalArea?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "HandCard":
			return Proxy.OwnArea?.HandArea?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "HandArea":
		{
			UUIItem[] array = Proxy.OwnArea?.HandArea?.GetGuideUiItemAndUiItemForShowEx(configParams);
			if (array != null && array.Length > 1)
			{
				array[1] = GetGuideUiItem("8");
			}
			return array;
		}
		case "Task":
			return Proxy.OwnArea?.RolePanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "BattleCardDiscardById":
			return Proxy.DiscardPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "BattleCardChooseById":
			return Proxy.ChooseCardPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}
}
