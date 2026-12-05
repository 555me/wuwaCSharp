using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoSettleView(UiViewInfo info) : UiViewBase(info)
{
	private class EComps
	{
		public const int SpineRole = 0;

		public const int BtnShare = 1;

		public const int TextName = 2;

		public const int TextLv = 3;

		public const int BtnSwitch = 4;

		public const int PanelGrid = 5;

		public const int PanelAttribute = 6;

		public const int PanelSkill = 7;

		public const int ScrollSkill = 8;

		public const int PanelInfo = 9;

		public const int PanelRight = 10;

		public const int PanelBtn = 11;

		public const int BtnNextPage = 12;

		public const int BtnExit = 13;

		public const int BtnStart = 14;

		public const int ItemFirstShareBubble = 15;

		public const int TextTittle = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COpenShareView_003Eb__36_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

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
			KurotatoSettleView kurotatoSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleView.OpenShareViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenShareView_003Eb__36_0_003Ed>(ref val2, ref this);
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
	private struct _003CCreateBtnExitAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleView kurotatoSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleView.BtnExit.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleView.GetItem(13)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBtnExitAsync_003Ed__20>(ref val2, ref this);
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
				kurotatoSettleView.BtnExit.SetFunction((int _) =>
				{
					KurotatoController.Instance.LeaveInstanceDungeon();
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
	private struct _003CCreateBtnNextPageAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals8.BtnNextPage.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(12)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBtnNextPageAsync_003Ed__19>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals8.BtnNextPage.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals8.PageState = EKurotatoSettlePageState.Info;
					CS_0024_003C_003E8__locals8.RightPanel.SetPageState(EKurotatoSettlePageState.Info);
					CS_0024_003C_003E8__locals8.RefreshTitle();
					CS_0024_003C_003E8__locals8.RefreshButtons();
					CS_0024_003C_003E8__locals8.PlaySequence("Switch");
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
	private struct _003CCreateBtnStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleView CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals6.BtnStart.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals6.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBtnStartAsync_003Ed__21>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals6.BtnStart.SetFunction((int _) =>
				{
					//IL_0077: Unknown result type (might be due to invalid IL or missing references)
					IKurotatoSettlementData? settlementData = KurotatoModel.Instance.GetSettlementData();
					if (settlementData != null && settlementData.IsPass && CS_0024_003C_003E8__locals6.NextLevelId != 0)
					{
						KurotatoLevelData kurotatoLevelData = KurotatoActivityController.Instance.GetActivityData()?.GetKurotatoLevelData(CS_0024_003C_003E8__locals6.NextLevelId);
						if (kurotatoLevelData != null)
						{
							KurotatoLevelSelectViewData param = new KurotatoLevelSelectViewData
							{
								LevelMode = (EKurotatoLevelMode)kurotatoLevelData.LevelGroup,
								LevelId = CS_0024_003C_003E8__locals6.NextLevelId
							};
							UiManager.Instance.OpenView(EUiViewName.KurotatoLevelSelectView, param);
						}
					}
					else
					{
						UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoReChallenge(isFromCurWave: false));
					}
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
	private struct _003CCreateRightPanelAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleView kurotatoSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoSettleView.RightPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoSettleView.GetItem(10)).GetOwner(), kurotatoSettleView.PageState);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRightPanelAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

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
			KurotatoSettleView kurotatoSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoSettleView.SetupParams();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						kurotatoSettleView.CreateRightPanelAsync(),
						kurotatoSettleView.CreateBtnNextPageAsync(),
						kurotatoSettleView.CreateBtnExitAsync(),
						kurotatoSettleView.CreateBtnStartAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003COpenShareViewAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoSettleView kurotatoSettleView = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					kurotatoSettleView.SetShareState(isShow: false);
					EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
				}
				try
				{
					Awaiter val3;
					Awaiter<UTexture2D> val2;
					Awaiter<int?> val;
					UTexture2D result;
					PhotoSaveViewParam param;
					switch (num)
					{
					default:
					{
						UniTask val4 = GameUtils.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareViewAsync_003Ed__37>(ref val3, ref this);
							return;
						}
						goto IL_0097;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0097;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f9;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00f9:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							BabelTowerSettlementViewData = null,
							PrepareFullScreenShot = true,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							DateText = kurotatoSettleView.PassTime,
							ShareId = 9
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareViewAsync_003Ed__37>(ref val, ref this);
							return;
						}
						break;
						IL_0097:
						val3.GetResult();
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareViewAsync_003Ed__37>(ref val2, ref this);
							return;
						}
						goto IL_00f9;
					}
					val.GetResult();
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)350, (ELogAuthor)72, "打开分享界面异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
						kurotatoSettleView.SetShareState(isShow: true);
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

	private readonly KurotatoSettleRightPanel RightPanel = new KurotatoSettleRightPanel();

	private readonly ButtonItem BtnNextPage = new ButtonItem();

	private readonly ButtonItem BtnExit = new ButtonItem();

	private readonly ButtonItem BtnStart = new ButtonItem();

	private GenericLayout<AttributeItem, IKurotatoRoleSkillInfo>? AttrLayout;

	private GenericScrollViewNew<SkillItem, string>? SkillScrollList;

	private bool IsShowingSkill;

	private EKurotatoSettlePageState PageState;

	private int NextLevelId;

	private string PassTime = "";

	private bool IsEndlessLevel;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIGridLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnShare));
		num++;
		span2[num] = (4, new Action(OnClickBtnSwitch));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFirstShare, (Action)OnFirstShare);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFirstShare, (Action)OnFirstShare);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetupParams()
	{
		IKurotatoSettlementData settlementData = KurotatoModel.Instance.GetSettlementData();
		bool flag = (settlementData?.UnlockRoles?.Count).GetValueOrDefault() > 0 || (settlementData?.UnlockWeapons?.Count).GetValueOrDefault() > 0 || (settlementData?.UnlockItems?.Count).GetValueOrDefault() > 0;
		PageState = ((!flag) ? EKurotatoSettlePageState.Info : EKurotatoSettlePageState.Unlock);
		int curLevelId = KurotatoModel.Instance.GetCurLevelId();
		NextLevelId = KurotatoActivityController.Instance.GetActivityData()?.GetNextLevelId(curLevelId) ?? 0;
		PassTime = TimeUtil.Instance.DateFormat2(DateTimeOffset.FromUnixTimeMilliseconds((long)TimeUtil.Instance.GetServerTimeStamp()).DateTime);
		IsEndlessLevel = (KurotatoActivityController.Instance.GetActivityData()?.GetKurotatoLevelData(curLevelId))?.IsEndless ?? false;
	}

	[AsyncStateMachine(typeof(_003CCreateRightPanelAsync_003Ed__18))]
	private UniTask CreateRightPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRightPanelAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRightPanelAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBtnNextPageAsync_003Ed__19))]
	private UniTask CreateBtnNextPageAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBtnNextPageAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBtnNextPageAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBtnExitAsync_003Ed__20))]
	private UniTask CreateBtnExitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBtnExitAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBtnExitAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBtnStartAsync_003Ed__21))]
	private UniTask CreateBtnStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBtnStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBtnStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CreateAttrLayout();
		CreateSkillScrollList();
		RefreshTitle();
		RefreshRoleInfo();
		RefreshAttrList();
		RefreshSkillList();
		RefreshRoleAttrInfo();
		RefreshButtons();
		RefreshShare();
		PlaySettlementAudio();
	}

	private void CreateAttrLayout()
	{
		AttrLayout = new GenericLayout<AttributeItem, IKurotatoRoleSkillInfo>((UUILayoutBase)(object)GetGridLayout(5), InitAttrItem);
	}

	private void CreateSkillScrollList()
	{
		SkillScrollList = new GenericScrollViewNew<SkillItem, string>(GetScrollViewWithScrollbar(8), InitSkillItem);
	}

	private AttributeItem InitAttrItem()
	{
		return new AttributeItem();
	}

	private SkillItem InitSkillItem()
	{
		return new SkillItem();
	}

	private void RefreshAttrList()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = KurotatoModel.Instance.GetSettlementData()?.PropertyMap;
		List<IKurotatoRoleSkillInfo> list = new List<IKurotatoRoleSkillInfo>();
		foreach (KurotatoProperty item in KurotatoConfig.Instance.GetAllProperty())
		{
			KurotatoProperty current = item;
			if (current.RoleType == 1)
			{
				int? num = null;
				if (dictionary != null && dictionary.TryGetValue(current.Id, out var value))
				{
					num = value;
				}
				list.Add(new KurotatoRoleSkillInfo
				{
					AttrId = current.Id,
					Value = (num ?? KurotatoModel.Instance.GetSystemPropertyValue(current.Id)),
					IsRecommend = false
				});
			}
		}
		AttrLayout.RefreshByData(list);
	}

	private void RefreshSkillList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int roleId = KurotatoModel.Instance.GetRoleId();
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(roleId).Value;
		List<string> data = new List<string> { KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter())) };
		SkillScrollList.RefreshByData(data);
	}

	private void RefreshRoleInfo()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		int roleId = KurotatoModel.Instance.GetRoleId();
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(roleId).Value;
		RoleDataBase roleDataByKurotatoRoleId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(roleId);
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId()).Value;
		USpineSkeletonAnimationComponent roleSpine = GetSpine(0);
		UActorComponent componentByClass = ((UActorComponent)roleSpine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIItem) ? componentByClass : null);
		float[] spineParamArray = value2.GetSpineParamArray();
		((UUIItem)obj).SetAnchorOffsetX(spineParamArray[0]);
		((UUIItem)obj).SetAnchorOffsetY(spineParamArray[1]);
		((UUIItem)obj).SetUIItemScale(new FVector(spineParamArray[2], spineParamArray[2], spineParamArray[2]));
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SetSpineAssetByPath(value2.FormationSpineAtlas, value2.FormationSpineSkeletonData, roleSpine), (Action)(() =>
		{
			roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
		})));
		GetText(2).ShowTextNew(value.Name);
		GetText(3).SetText(ConfigMultiTextLang.GetLocalTextNew("Kurotato_Lv", (string)null) + KurotatoModel.Instance.BattleData.GetRoleLevel(), true);
	}

	private void RefreshRoleAttrInfo()
	{
		AttrLayout?.SetActive(!IsShowingSkill);
		GetItem(7).SetUIActive(IsShowingSkill);
	}

	private void RefreshTitle()
	{
		if (PageState == EKurotatoSettlePageState.Unlock)
		{
			GetText(16).ShowTextNew("Kurotato_FinishprefabTilte_GetAll");
		}
		else
		{
			GetText(16).ShowTextNew("Kurotato_FinishprefabTilte_All");
		}
	}

	private void PlaySettlementAudio()
	{
		if (IsEndlessLevel)
		{
			AudioSystem.Instance.PostEvent("play_ui_tudou_settlement_start");
			return;
		}
		bool flag = KurotatoModel.Instance.GetSettlementData()?.IsPass ?? false;
		AudioSystem.Instance.PostEvent(flag ? "play_ui_tudou_settlement_success_start" : "play_ui_tudou_settlement_fail_start");
	}

	private void RefreshButtons()
	{
		BtnNextPage.GetRootItem().SetUIActive(PageState == EKurotatoSettlePageState.Unlock);
		BtnExit.GetRootItem().SetUIActive(PageState == EKurotatoSettlePageState.Info);
		BtnStart.GetRootItem().SetUIActive(PageState == EKurotatoSettlePageState.Info && NextLevelId != 0);
		IKurotatoSettlementData? settlementData = KurotatoModel.Instance.GetSettlementData();
		if (settlementData != null && settlementData.IsPass && NextLevelId != 0)
		{
			BtnStart.SetLocalTextNew("PrefabTextItem_2819293743_Text");
		}
		else
		{
			BtnStart.SetLocalTextNew("Kurotato_finishbutton_back");
		}
	}

	private void RefreshShare()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsEndlessLevel);
			}
		}
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void SetShareState(bool isShow)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isShow);
			}
		}
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(isShow);
			}
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(isShow);
		}
	}

	private void OpenShareView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("OpenShareView", [AsyncStateMachine(typeof(_003C_003COpenShareView_003Eb__36_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenShareView_003Eb__36_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenShareView_003Eb__36_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003COpenShareViewAsync_003Ed__37))]
	private UniTask OpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareViewAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareViewAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBtnShare()
	{
		OpenShareView();
	}

	private void OnFirstShare()
	{
		RefreshShare();
	}

	private void OnClickBtnSwitch()
	{
		IsShowingSkill = !IsShowingSkill;
		RefreshRoleAttrInfo();
	}
}
