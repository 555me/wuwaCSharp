using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrMaterialsDeliveryInfoPanel : UiPanelBase
{
	private class EChildType
	{
		public const int TextName = 0;

		public const int TextDistance = 1;

		public const int PanelEllipsis = 2;

		public const int TextEllipsis = 3;

		public const int BtnEllipsisExpand = 4;

		public const int PanelEllipsis1 = 5;

		public const int TextEllipsis1 = 6;

		public const int PanelEllipsis2 = 7;

		public const int TextEllipsis2 = 8;

		public const int PanelBuildDifficulty = 9;

		public const int TextBuildDifficultyTitle = 10;

		public const int PanelBuildDifficultyStar = 11;

		public const int SpriteBuildDifficultyStar1 = 12;

		public const int SpriteBuildDifficultyStar2 = 13;

		public const int SpriteBuildDifficultyStar3 = 14;

		public const int TextBuildTime = 15;

		public const int PanelConsume = 16;

		public const int HorizontalConsume = 17;

		public const int PanelEffect = 18;

		public const int TextEffectTitle = 19;

		public const int VerticalEffect = 20;

		public const int PanelObtain = 21;

		public const int TextObtainInfo = 22;

		public const int PanelDone = 23;

		public const int BtnMark = 24;

		public const int TextBtnMark = 25;

		public const int BtnLocate = 26;

		public const int TextBtnLocate = 27;

		public const int PanelMapTexture = 28;

		public const int TextureMap = 29;

		public const int PanelActivatedWarn = 30;

		public const int PanelActivatedDisabled = 31;

		public const int PanelActivatedDone = 32;

		public const int BtnGotoMission = 33;

		public const int BtnBuildStart = 34;

		public const int BtnEllipsisFold = 35;

		public const int BtnClose = 36;

		public const int TextBuildDoneTips1 = 37;

		public const int TextBuildDoneTips2 = 38;

		public const int CaptionItem = 39;

		public const int SpriteRoad = 40;

		public const int TextObserveStage = 41;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButtonBuildStartAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ButtonItem buttonBuildStart = infrMaterialsDeliveryInfoPanel.ButtonBuildStart;
					UUIButtonComponent? button = infrMaterialsDeliveryInfoPanel.GetButton(34);
					UniTask val = buttonBuildStart.CreateByActorAsync((button != null) ? ((UActorComponent)button).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonBuildStartAsync_003Ed__36>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.ButtonBuildStart.SetFunction(infrMaterialsDeliveryInfoPanel.OnClickButtonBuildStart);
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
	private struct _003CCreateButtonGotoMissionAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ButtonItem buttonGotoMission = infrMaterialsDeliveryInfoPanel.ButtonGotoMission;
					UUIButtonComponent? button = infrMaterialsDeliveryInfoPanel.GetButton(33);
					UniTask val = buttonGotoMission.CreateByActorAsync((button != null) ? ((UActorComponent)button).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonGotoMissionAsync_003Ed__35>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.ButtonGotoMission.SetFunction(infrMaterialsDeliveryInfoPanel.OnClickButtonGotoMission);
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
	private struct _003CCreateButtonLocateAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ButtonItem buttonLocate = infrMaterialsDeliveryInfoPanel.ButtonLocate;
					UUIButtonComponent? button = infrMaterialsDeliveryInfoPanel.GetButton(26);
					UniTask val = buttonLocate.CreateByActorAsync((button != null) ? ((UActorComponent)button).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonLocateAsync_003Ed__34>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.ButtonLocate.SetFunction(infrMaterialsDeliveryInfoPanel.OnClickButtonLocate);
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
	private struct _003CCreateButtonMarkAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ButtonItem buttonMark = infrMaterialsDeliveryInfoPanel.ButtonMark;
					UUIButtonComponent? button = infrMaterialsDeliveryInfoPanel.GetButton(24);
					UniTask val = buttonMark.CreateByActorAsync((button != null) ? ((UActorComponent)button).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtonMarkAsync_003Ed__33>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.ButtonMark.SetFunction(infrMaterialsDeliveryInfoPanel.OnClickButtonMark);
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
	private struct _003CCreateCaption_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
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
						goto IL_00fb;
					}
					PopupCaptionItem caption = infrMaterialsDeliveryInfoPanel.Caption;
					UUIItem? item = infrMaterialsDeliveryInfoPanel.GetItem(39);
					val2 = caption.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__30>(ref val, ref this);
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
				val2 = infrMaterialsDeliveryInfoPanel.Caption.SetCurrencyItemList(new int[3] { 80700001, 80700002, 80700003 });
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_00fb;
				IL_00fb:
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
	private struct _003CCreateDonePanelAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrMaterialsDeliveryDoneItem donePanel = infrMaterialsDeliveryInfoPanel.DonePanel;
					UUIItem? item = infrMaterialsDeliveryInfoPanel.GetItem(32);
					UniTask val = donePanel.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDonePanelAsync_003Ed__38>(ref val2, ref this);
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
	private struct _003CCreateLockPanelAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrMaterialsDeliveryLockItem lockPanel = infrMaterialsDeliveryInfoPanel.LockPanel;
					UUIItem? item = infrMaterialsDeliveryInfoPanel.GetItem(31);
					UniTask val = lockPanel.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLockPanelAsync_003Ed__37>(ref val2, ref this);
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
	private struct _003CCreateWarnPanelAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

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
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrMaterialsDeliveryLockItem warnPanel = infrMaterialsDeliveryInfoPanel.WarnPanel;
					UUIItem? item = infrMaterialsDeliveryInfoPanel.GetItem(30);
					UniTask val = warnPanel.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWarnPanelAsync_003Ed__39>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.WarnPanel.SetOnClickFunction(infrMaterialsDeliveryInfoPanel.OnClickWarnPanel);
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
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[8]
					{
						infrMaterialsDeliveryInfoPanel.CreateCaption(),
						infrMaterialsDeliveryInfoPanel.CreateButtonMarkAsync(),
						infrMaterialsDeliveryInfoPanel.CreateButtonLocateAsync(),
						infrMaterialsDeliveryInfoPanel.CreateButtonGotoMissionAsync(),
						infrMaterialsDeliveryInfoPanel.CreateButtonBuildStartAsync(),
						infrMaterialsDeliveryInfoPanel.CreateLockPanelAsync(),
						infrMaterialsDeliveryInfoPanel.CreateWarnPanelAsync(),
						infrMaterialsDeliveryInfoPanel.CreateDonePanelAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val2, ref this);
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
				infrMaterialsDeliveryInfoPanel.CreateConsumeList();
				infrMaterialsDeliveryInfoPanel.CreateEffectList();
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
	private struct _003COnClickButtonLocateAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Invalid comparison between Unknown and I4
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Invalid comparison between Unknown and I4
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Invalid comparison between Unknown and I4
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				InfrRoadBuild roadConfig;
				Awaiter<bool> val;
				if (num != 0)
				{
					if ((int)infrMaterialsDeliveryInfoPanel.DeliveryType == 1 && (int)infrMaterialsDeliveryInfoPanel.GetCurRoadData().Status == 1 && InfrastructureModel.Instance.TracedRoadId != infrMaterialsDeliveryInfoPanel.RoadId)
					{
						roadConfig = infrMaterialsDeliveryInfoPanel.GetRoadConfig();
						if (!roadConfig.DisableMark)
						{
							val = InfrastructureController.Instance.RequestInfrastructureManualSwitchTraceRoad(infrMaterialsDeliveryInfoPanel.RoadId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickButtonLocateAsync_003Ed__61>(ref val, ref this);
								return;
							}
							goto IL_00b5;
						}
					}
					goto IL_00bd;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b5;
				IL_00bd:
				if ((int)infrMaterialsDeliveryInfoPanel.DeliveryType == 1)
				{
					InfrRoadBuild roadConfig2 = infrMaterialsDeliveryInfoPanel.GetRoadConfig();
					if ((int)QuestNewModel.Instance.GetQuestState(roadConfig2.BuildConditionQuestId) == 3)
					{
						WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
						{
							MarkType = EMarkType.InfrRoad
						};
						roadConfig = infrMaterialsDeliveryInfoPanel.GetRoadConfig();
						worldMapViewOpenParams.MarkId = roadConfig.MarkId;
						WorldMapViewOpenParams data = worldMapViewOpenParams;
						WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
					}
					else
					{
						SkipTaskManager.RunByConfigId(roadConfig2.JumpId);
					}
				}
				else
				{
					InfrLevel observatoryConfig = infrMaterialsDeliveryInfoPanel.GetObservatoryConfig();
					if (observatoryConfig.JumpId != 0)
					{
						observatoryConfig = infrMaterialsDeliveryInfoPanel.GetObservatoryConfig();
						SkipTaskManager.RunByConfigId(observatoryConfig.JumpId);
					}
				}
				goto end_IL_000e;
				IL_00b5:
				val.GetResult();
				goto IL_00bd;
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
	private struct _003COnClickButtonMarkAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrMaterialsDeliveryInfoPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrMaterialsDeliveryInfoPanel infrMaterialsDeliveryInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (num != 1)
				{
					if (InfrastructureModel.Instance.TracedRoadId == infrMaterialsDeliveryInfoPanel.RoadId)
					{
						val = InfrastructureController.Instance.RequestInfrManualCancelTraceRoadRequest().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickButtonMarkAsync_003Ed__59>(ref val, ref this);
							return;
						}
						goto IL_0085;
					}
					val = InfrastructureController.Instance.RequestInfrastructureManualSwitchTraceRoad(infrMaterialsDeliveryInfoPanel.RoadId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickButtonMarkAsync_003Ed__59>(ref val, ref this);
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
				if (InfrastructureModel.Instance.TracedRoadId == infrMaterialsDeliveryInfoPanel.RoadId)
				{
					if (infrMaterialsDeliveryInfoPanel.OpenSource == InfrastructureDefine.EMaterialDeliveryOpenSource.RoadNetworkMap)
					{
						UiManager.Instance.CloseView(EUiViewName.InfrRoadNetworkInfoView);
						UiManager.Instance.CloseView(EUiViewName.InfrRoadNetworkMainView);
						InfrastructureModel.Instance.SetNeedHighlightTrackedRoad(value: true);
					}
					else
					{
						InfrastructureController.Instance.OpenInfrastructureMainView(new InfrastructureDefine.InfrMainViewOpenParam
						{
							NeedFocusBuildQuest = true,
							NeedPlayBuildSuccessSeq = false
						});
					}
				}
				goto end_IL_000e;
				IL_0085:
				val.GetResult();
				infrMaterialsDeliveryInfoPanel.RefreshActivated();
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

	private InfrastructureDefine.EMaterialDeliveryOpenSource OpenSource;

	private int RoadId;

	private ActionInfrastructureItemDeliveryType DeliveryType = (ActionInfrastructureItemDeliveryType)1;

	private GenericLayout<InfrMaterialsDeliveryConsumeItem, TItem> ConsumeList;

	private GenericLayout<InfrMaterialsDeliveryEffectItem, string> EffectList;

	private readonly ButtonItem ButtonMark = new ButtonItem();

	private readonly ButtonItem ButtonLocate = new ButtonItem();

	private readonly ButtonItem ButtonGotoMission = new ButtonItem();

	private readonly ButtonItem ButtonBuildStart = new ButtonItem();

	private readonly InfrMaterialsDeliveryLockItem LockPanel = new InfrMaterialsDeliveryLockItem();

	private readonly InfrMaterialsDeliveryLockItem WarnPanel = new InfrMaterialsDeliveryLockItem();

	private readonly InfrMaterialsDeliveryDoneItem DonePanel = new InfrMaterialsDeliveryDoneItem();

	private readonly PopupCaptionItem Caption = new PopupCaptionItem();

	private bool ShowEllipsis;

	private Action OnClickBtnBuildCb;

	private Action OnClickCaptionCloseBtnCb;

	private bool IsMaterialEnough
	{
		get
		{
			List<(int, int)> requirementList = GetRequirementList();
			InventoryModel instance = InventoryModel.Instance;
			foreach (var (itemConfigId, num) in requirementList)
			{
				if (instance.GetItemCountByConfigId(itemConfigId) < num)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 42;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (27, typeof(UUIText));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUITexture));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (34, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (35, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (36, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (37, typeof(UUIText));
		num2++;
		span[num2] = (38, typeof(UUIText));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUISprite));
		num2++;
		span[num2] = (41, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickEllipsisExpand));
		num++;
		span2[num] = (35, new Action(OnClickEllipsisFold));
		num++;
		span2[num] = (36, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	private InfrRoadBuild GetRoadConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return InfrastructureConfig.Instance.GetRoadConfigById(RoadId).Value;
	}

	private InfrLevel GetObservatoryConfig()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return InfrastructureConfig.Instance.GetLevelConfigById(InfrastructureModel.Instance.FireLevel).Value;
	}

	private List<(int, int)> GetRequirementList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			List<(int, int)> list = new List<(int, int)>();
			InfrRoadBuild roadConfig = GetRoadConfig();
			foreach (DicIntInt item in roadConfig.RequirementIter())
			{
				DicIntInt current = item;
				list.Add((current.Key, current.Value));
			}
			list.Sort(((int, int) a, (int, int) b) => a.Item1 - b.Item1);
			return list;
		}
		List<(int, int)> list2 = new List<(int, int)>();
		InfrLevel observatoryConfig = GetObservatoryConfig();
		foreach (DicIntInt item2 in observatoryConfig.RequirementIter())
		{
			DicIntInt current2 = item2;
			list2.Add((current2.Key, current2.Value));
		}
		list2.Sort(((int, int) a, (int, int) b) => a.Item1 - b.Item1);
		return list2;
	}

	private List<string> GetEffectDesList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if ((int)DeliveryType == 0)
		{
			return new List<string>();
		}
		InfrRoadBuild roadConfig = GetRoadConfig();
		if ((int)GetCurRoadData().Status == 1)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(roadConfig.EffectDes(0), (string)null);
			List<string> list = new List<string>();
			list.Add(StringUtils.Format(localTextNew, new string[1] { roadConfig.FireExpReward.ToString() }));
			return list;
		}
		return new List<string>();
	}

	private string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			InfrRoadBuild roadConfig = GetRoadConfig();
			return roadConfig.Name;
		}
		InfrLevel observatoryConfig = GetObservatoryConfig();
		return observatoryConfig.Name;
	}

	private string GetDescription()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			InfrRoadBuild roadConfig;
			if ((int)GetCurRoadData().Status == 2)
			{
				roadConfig = GetRoadConfig();
				return roadConfig.BuildDoneDes;
			}
			roadConfig = GetRoadConfig();
			return roadConfig.Description;
		}
		InfrLevel observatoryConfig = GetObservatoryConfig();
		return observatoryConfig.StageDescription;
	}

	private int GetLength()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			InfrRoadBuild roadConfig = GetRoadConfig();
			return roadConfig.Length;
		}
		return 0;
	}

	private string GetInfoPicturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			InfrRoadBuild roadConfig = GetRoadConfig();
			return roadConfig.InfoPicturePath;
		}
		InfrLevel observatoryConfig = GetObservatoryConfig();
		return observatoryConfig.InfoPicturePath;
	}

	private InfrastructureDefine.IInfrRoadData GetCurRoadData()
	{
		return InfrastructureModel.Instance.GetRoadDataByRoadId(RoadId);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__30))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateConsumeList()
	{
		ConsumeList = new GenericLayout<InfrMaterialsDeliveryConsumeItem, TItem>((UUILayoutBase)(object)GetHorizontalLayout(17), () => new InfrMaterialsDeliveryConsumeItem());
	}

	private void CreateEffectList()
	{
		EffectList = new GenericLayout<InfrMaterialsDeliveryEffectItem, string>((UUILayoutBase)(object)GetVerticalLayout(20), () => new InfrMaterialsDeliveryEffectItem());
	}

	[AsyncStateMachine(typeof(_003CCreateButtonMarkAsync_003Ed__33))]
	private UniTask CreateButtonMarkAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonMarkAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonMarkAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButtonLocateAsync_003Ed__34))]
	private UniTask CreateButtonLocateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonLocateAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonLocateAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButtonGotoMissionAsync_003Ed__35))]
	private UniTask CreateButtonGotoMissionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonGotoMissionAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonGotoMissionAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButtonBuildStartAsync_003Ed__36))]
	private UniTask CreateButtonBuildStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtonBuildStartAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtonBuildStartAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLockPanelAsync_003Ed__37))]
	private UniTask CreateLockPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLockPanelAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLockPanelAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDonePanelAsync_003Ed__38))]
	private UniTask CreateDonePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDonePanelAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDonePanelAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateWarnPanelAsync_003Ed__39))]
	private UniTask CreateWarnPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWarnPanelAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWarnPanelAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Refresh(OpenParam as InfrastructureDefine.IInfrMaterialsDeliveryOpenParam);
	}

	public void Refresh(InfrastructureDefine.IInfrMaterialsDeliveryOpenParam param)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		InitData(param);
		if ((int)DeliveryType != 1 || RoadId != 0)
		{
			RefreshCaption();
			RefreshTitle();
			RefreshEllipsis();
			RefreshBuildDifficulty();
			RefreshEffect();
			RefreshObtain();
			RefreshConsume();
			RefreshActivated();
			RefreshBuildDone();
		}
	}

	private void InitData(InfrastructureDefine.IInfrMaterialsDeliveryOpenParam param)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RoadId = param?.RoadId ?? 0;
		DeliveryType = (ActionInfrastructureItemDeliveryType)((param == null) ? 1 : ((int)param.DeliveryType));
		OpenSource = param?.OpenSource ?? InfrastructureDefine.EMaterialDeliveryOpenSource.BigWorld;
		ShowEllipsis = true;
	}

	private void RefreshCaption()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (OpenSource == InfrastructureDefine.EMaterialDeliveryOpenSource.RoadNetworkMap)
		{
			Caption.SetHelpCallBack(() =>
			{
				int helpIdActivity = InfrastructureConfig.Instance.GetHelpIdActivity();
				HelpController.Instance.OpenHelpById(helpIdActivity);
			});
			Caption.SetCloseCallBack(OnClickCaptionCloseBtn);
		}
		else
		{
			Caption.SetUiActive(visibility: false);
		}
		UUIButtonComponent? button = GetButton(36);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void RefreshTitle()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(GetName());
		}
		UUISprite? sprite = GetSprite(40);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIText? text2 = GetText(41);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		InfrastructureModel instance = InfrastructureModel.Instance;
		if ((int)DeliveryType == 1)
		{
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText($"{GetLength()}m", true);
			}
			if (RoadId == instance.TracedRoadId)
			{
				UUISprite? sprite2 = GetSprite(40);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(true);
				}
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_InfrastructureMapMark1");
				SetSpriteByPath(resourcePath, GetSprite(40), setSize: false);
			}
			else if (RoadId == instance.RecommendRoadId)
			{
				UUISprite? sprite3 = GetSprite(40);
				if (sprite3 != null)
				{
					((UUIItem)sprite3).SetUIActive(true);
				}
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_InfrastructureMapMark2");
				SetSpriteByPath(resourcePath2, GetSprite(40), setSize: false);
			}
		}
		else
		{
			UUIText? text4 = GetText(41);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
			UUIText? text5 = GetText(41);
			if (text5 != null)
			{
				InfrLevel observatoryConfig = GetObservatoryConfig();
				text5.ShowTextNew(observatoryConfig.Description);
			}
			UUIText? text6 = GetText(1);
			if (text6 != null)
			{
				((UUIItem)text6).SetUIActive(false);
			}
		}
		if (OpenSource == InfrastructureDefine.EMaterialDeliveryOpenSource.BigWorld && !string.IsNullOrEmpty(GetInfoPicturePath()))
		{
			SetTextureByPath(GetInfoPicturePath(), GetTexture(29));
			return;
		}
		UUITexture? texture = GetTexture(29);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void RefreshEllipsis()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.ShowTextNew(GetDescription());
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.ShowTextNew(GetDescription());
		}
		UUIText? text3 = GetText(8);
		if (text3 != null)
		{
			text3.ShowTextNew(GetDescription());
		}
		UUIText? text4 = GetText(8);
		if (text4 != null)
		{
			text4.GetRealSize();
		}
		UUIText? text5 = GetText(8);
		if (text5 != null && text5.GetRenderLineNum() > 3)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(ShowEllipsis);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(!ShowEllipsis);
			}
		}
		else
		{
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(5);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
		}
	}

	private void RefreshBuildDifficulty()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)DeliveryType == 1)
		{
			RefreshRoadDifficulty();
		}
		else
		{
			RefreshObservatoryDifficulty();
		}
	}

	private void RefreshRoadDifficulty()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		InfrRoadBuild roadConfig = GetRoadConfig();
		InfrastructureDefine.IInfrRoadData curRoadData = GetCurRoadData();
		InfrStatusPb val = (InfrStatusPb)((curRoadData != null) ? ((int)curRoadData.Status) : 0);
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive((int)val != 2);
		}
		UUIText? text = GetText(15);
		if (text != null)
		{
			((UUIItem)text).SetUIActive((int)val == 2);
		}
		Nullable resourceConfig = UiResourceConfig.Instance.GetResourceConfig(InfrastructureDefine.difficultySpriteResourceId[roadConfig.Difficulty]);
		object obj;
		if (!resourceConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			UiResource valueOrDefault = resourceConfig.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string path = (string)obj;
		SetSpriteByPath(path, GetSprite(12), setSize: true);
		UUISprite? sprite = GetSprite(12);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(roadConfig.Difficulty >= 1);
		}
		UUISprite? sprite2 = GetSprite(13);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(14);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)(curRoadData?.CompleteTime ?? 0) * (long)TimeUtil.Instance.InverseMillisecond).LocalDateTime;
		UUIText? text2 = GetText(15);
		if (text2 != null)
		{
			text2.SetText(TimeUtil.Instance.DateFormat3(localDateTime), true);
		}
		if ((int)val == 2)
		{
			UUIText? text3 = GetText(10);
			if (text3 != null)
			{
				text3.ShowTextNew("Build_CompleteTime");
			}
		}
		else
		{
			UUIText? text4 = GetText(10);
			if (text4 != null)
			{
				text4.ShowTextNew("Build_BuildingDiff");
			}
		}
	}

	private void RefreshObservatoryDifficulty()
	{
		if (InfrastructureModel.Instance.FireLevel < InfrastructureConfig.Instance.GetMaxLevel())
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIText? text = GetText(10);
		if (text != null)
		{
			text.ShowTextNew("Build_CompleteTime");
		}
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(InfrastructureModel.Instance.FireLevelReachTime * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIText? text2 = GetText(15);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		UUIText? text3 = GetText(15);
		if (text3 != null)
		{
			text3.SetText(TimeUtil.Instance.DateFormat3(localDateTime), true);
		}
	}

	private void RefreshConsume()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		List<TItem> list = new List<TItem>();
		List<(int, int)> requirementList = GetRequirementList();
		for (int i = 0; i < requirementList.Count; i++)
		{
			(int, int) tuple = requirementList[i];
			list.Add(new TItem(new InventoryDefine.GetItemData(tuple.Item1, 0), tuple.Item2));
		}
		ConsumeList?.RefreshByData(list);
		if (list.Count == 0)
		{
			UUIItem? item = GetItem(16);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if ((int)DeliveryType == 1)
		{
			InfrastructureDefine.IInfrRoadData curRoadData = GetCurRoadData();
			InfrStatusPb val = (InfrStatusPb)((curRoadData != null) ? ((int)curRoadData.Status) : 0);
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive((int)val == 1);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(16);
			if (item3 != null)
			{
				item3.SetUIActive(InfrastructureModel.Instance.FireLevel < InfrastructureConfig.Instance.GetMaxLevel());
			}
		}
	}

	private void RefreshEffect()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if ((int)DeliveryType == 0)
		{
			UUIItem? item = GetItem(18);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		if ((int)GetCurRoadData().Status != 1)
		{
			UUIItem? item2 = GetItem(18);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		List<string> effectDesList = GetEffectDesList();
		UUIItem? item3 = GetItem(18);
		if (item3 != null)
		{
			item3.SetUIActive(effectDesList.Count > 0);
		}
		EffectList?.RefreshByData(GetEffectDesList());
	}

	private void RefreshObtain()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)DeliveryType == 1)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		if (InfrastructureModel.Instance.FireLevel >= InfrastructureConfig.Instance.GetMaxLevel())
		{
			UUIItem? item2 = GetItem(21);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		UUIItem? item3 = GetItem(21);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIText? text = GetText(22);
		if (text != null)
		{
			text.ShowTextNew("Observatory_FunctionOpenDesc");
		}
	}

	private void RefreshActivated()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		RefreshTitle();
		UUIButtonComponent? button = GetButton(33);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(34);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button3 = GetButton(26);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button4 = GetButton(24);
		if (button4 != null)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(31);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(30);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(32);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		if ((int)DeliveryType == 1)
		{
			InfrastructureDefine.IInfrRoadData curRoadData = GetCurRoadData();
			InfrStatusPb status = (InfrStatusPb)((curRoadData != null) ? ((int)curRoadData.Status) : 0);
			RefreshRoadActivated(status);
		}
		else
		{
			RefreshObservatoryActivated(InfrastructureModel.Instance.FireStatus);
		}
	}

	private void RefreshRoadActivated(InfrStatusPb status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		InfrRoadBuild roadConfig;
		if ((int)status == 0)
		{
			UUIItem? item = GetItem(31);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			roadConfig = GetRoadConfig();
			Nullable config = ConfigConditionGroupById.GetConfig(roadConfig.ConditionId, true);
			InfrMaterialsDeliveryLockItem lockPanel = LockPanel;
			InfrastructureDefine.InfrMaterialsDeliveryLockData infrMaterialsDeliveryLockData = new InfrastructureDefine.InfrMaterialsDeliveryLockData();
			ConditionGroup value = config.Value;
			infrMaterialsDeliveryLockData.LockDescriptionTextId = value.HintText;
			lockPanel.Refresh(infrMaterialsDeliveryLockData);
			UUIButtonComponent? button = GetButton(33);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
		}
		else if ((int)status == 1)
		{
			if (OpenSource == InfrastructureDefine.EMaterialDeliveryOpenSource.RoadNetworkMap)
			{
				UUIButtonComponent? button2 = GetButton(24);
				if (button2 != null)
				{
					UUIItem val = ((ULGUIBehaviour)button2).RootUIComp.Get();
					roadConfig = GetRoadConfig();
					val.SetUIActive(!roadConfig.DisableMark);
				}
				UUIButtonComponent? button3 = GetButton(26);
				if (button3 != null)
				{
					((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
				}
			}
			else
			{
				UUIButtonComponent? button4 = GetButton(34);
				if (button4 != null)
				{
					((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
				}
			}
			ButtonMark.SetLocalTextNew((InfrastructureModel.Instance.TracedRoadId == RoadId) ? "BuildRoadNet_RoadButton_2" : "BuildRoadNet_RoadButton_1");
			if (!IsMaterialEnough)
			{
				UUIItem? item2 = GetItem(31);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
				LockPanel.Refresh(new InfrastructureDefine.InfrMaterialsDeliveryLockData
				{
					LockDescriptionTextId = "BuildRoad_MaterialShortageTips"
				});
				ButtonBuildStart.SetEnableClick(state: false);
			}
			else
			{
				ButtonBuildStart.SetEnableClick(state: true);
			}
		}
		else
		{
			UUIButtonComponent? button5 = GetButton(26);
			if (button5 != null)
			{
				((ULGUIBehaviour)button5).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void RefreshObservatoryActivated(InfrStatusPb status)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureConfig instance = InfrastructureConfig.Instance;
		int maxLevel = instance.GetMaxLevel();
		InfrLevel val;
		if (InfrastructureModel.Instance.FireLevel >= maxLevel)
		{
			UUIButtonComponent? button = GetButton(26);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
		}
		else if ((int)status == 0)
		{
			UUIItem? item = GetItem(31);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			val = GetObservatoryConfig();
			Nullable config = ConfigConditionGroupById.GetConfig(val.ConditionId, true);
			InfrMaterialsDeliveryLockItem lockPanel = LockPanel;
			InfrastructureDefine.InfrMaterialsDeliveryLockData infrMaterialsDeliveryLockData = new InfrastructureDefine.InfrMaterialsDeliveryLockData();
			ConditionGroup value = config.Value;
			infrMaterialsDeliveryLockData.LockDescriptionTextId = value.HintText;
			lockPanel.Refresh(infrMaterialsDeliveryLockData);
			UUIButtonComponent? button2 = GetButton(33);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
		}
		else if ((int)status == 1)
		{
			UUIButtonComponent? button3 = GetButton(26);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
			InfrastructureModel instance2 = InfrastructureModel.Instance;
			long fireExp = instance2.FireExp;
			val = instance.GetLevelConfigById(instance2.FireLevel + 1).Value;
			bool flag = fireExp >= val.Exp;
			if (OpenSource == InfrastructureDefine.EMaterialDeliveryOpenSource.BigWorld)
			{
				UUIButtonComponent? button4 = GetButton(34);
				if (button4 != null)
				{
					((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
				}
			}
			if (!IsMaterialEnough || !flag)
			{
				UUIItem? item2 = GetItem(31);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
				ButtonBuildStart.SetEnableClick(state: false);
				LockPanel.Refresh(new InfrastructureDefine.InfrMaterialsDeliveryLockData
				{
					LockDescriptionTextId = "BuildRoad_ObserMaterialShortageTips"
				});
			}
			else
			{
				ButtonBuildStart.SetEnableClick(state: true);
			}
		}
		else
		{
			UUIButtonComponent? button5 = GetButton(26);
			if (button5 != null)
			{
				((ULGUIBehaviour)button5).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void RefreshBuildDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)DeliveryType == 1)
		{
			UUIItem? item = GetItem(23);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(23);
		if (item2 != null)
		{
			item2.SetUIActive(InfrastructureModel.Instance.FireLevel >= InfrastructureConfig.Instance.GetMaxLevel());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(37), "BuildRoad_CompleteDes_1", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(GetName(), (string)null) ?? ""));
	}

	public void SetClickBtnBuildCb(Action cb)
	{
		OnClickBtnBuildCb = cb;
	}

	public void SetClickCaptionCloseBtnCb(Action cb)
	{
		OnClickCaptionCloseBtnCb = cb;
	}

	private void OnClickButtonMark(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnClickButtonMarkAsync();
	}

	[AsyncStateMachine(typeof(_003COnClickButtonMarkAsync_003Ed__59))]
	private UniTask OnClickButtonMarkAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickButtonMarkAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickButtonMarkAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickButtonLocate(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnClickButtonLocateAsync();
	}

	[AsyncStateMachine(typeof(_003COnClickButtonLocateAsync_003Ed__61))]
	private UniTask OnClickButtonLocateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickButtonLocateAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickButtonLocateAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickButtonGotoMission(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((int)DeliveryType == 1)
		{
			if ((int)GetCurRoadData().Status == 0)
			{
				int? intConfig = ConfigCommonParamById.GetIntConfig("InfrTeachStageEndQuestId");
				UiManager.Instance.OpenView(EUiViewName.QuestView, intConfig);
				return;
			}
			UiManager instance = UiManager.Instance;
			EUiViewName questView = EUiViewName.QuestView;
			InfrRoadBuild roadConfig = GetRoadConfig();
			instance.OpenView(questView, roadConfig.BuildQuest);
		}
	}

	private void OnClickButtonBuildStart(int _)
	{
		OnClickBtnBuildCb?.Invoke();
	}

	private void OnClickClose()
	{
		OnClickCaptionCloseBtnCb?.Invoke();
	}

	private void OnClickEllipsisExpand()
	{
		ShowEllipsis = false;
		RefreshEllipsis();
	}

	private void OnClickEllipsisFold()
	{
		ShowEllipsis = true;
		RefreshEllipsis();
	}

	private void OnClickCaptionCloseBtn()
	{
		OnClickCaptionCloseBtnCb?.Invoke();
	}

	private void OnClickWarnPanel()
	{
	}

	public InfrMaterialsDeliveryInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
