using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildCom
	{
		ScrollInstanceSeries,
		IntanceDetectItem,
		UiItemEntrance,
		TextureInstanceBG,
		TopItem,
		ContentItem,
		CaptionItem,
		TimeAndCountItem,
		LeftRewardItem,
		GrayMask
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitView_003Eb__40_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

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
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonEntranceView.InitViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInitView_003Eb__40_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CRefreshMowingInstance_003Eb__42_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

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
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonEntranceView.RefreshMowingInstanceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshMowingInstance_003Eb__42_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CRefreshTowerDefenseInstance_003Eb__44_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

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
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonEntranceView.RefreshTowerDefenceInstanceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshTowerDefenseInstance_003Eb__44_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshInstanceById_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshInstanceByIdAsync(obj.id, obj.toggle, obj.data);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshInstanceById_003Eb__0_003Ed>(ref val2, ref this);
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

		public InstanceDungeonEntranceView _003C_003E4__this;

		public int id;

		public UUIExtendToggle toggle;

		public InstanceDetectionDynamicData data;

		[AsyncStateMachine(typeof(_003C_003CRefreshInstanceById_003Eb__0_003Ed))]
		internal UniTask _003CRefreshInstanceById_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshInstanceById_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshInstanceById_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass70_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnViewClose_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass70_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass70_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.OnViewCloseAsync(obj.name);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnViewClose_003Eb__0_003Ed>(ref val2, ref this);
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

		public InstanceDungeonEntranceView _003C_003E4__this;

		public EUiViewName name;

		[AsyncStateMachine(typeof(_003C_003COnViewClose_003Eb__0_003Ed))]
		internal UniTask _003COnViewClose_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnViewClose_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnViewClose_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitViewAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Nullable config = InstanceDungeonEntranceConfig.Instance.GetConfig(instanceDungeonEntranceView.Vm.EntranceId);
					PopupCaptionItem? instanceDungeonCaptionItem = instanceDungeonEntranceView.InstanceDungeonCaptionItem;
					InstanceDungeonEntrance value = config.Value;
					instanceDungeonCaptionItem.SetTitleByTextIdAndArgNew(value.Name);
					value = config.Value;
					if (!string.IsNullOrEmpty(value.TitleSprite))
					{
						instanceDungeonEntranceView.InstanceDungeonCaptionItem.SetTitleIconVisible(bVisible: true);
						PopupCaptionItem? instanceDungeonCaptionItem2 = instanceDungeonEntranceView.InstanceDungeonCaptionItem;
						value = config.Value;
						instanceDungeonCaptionItem2.SetTitleIcon(value.TitleSprite);
					}
					else
					{
						instanceDungeonEntranceView.InstanceDungeonCaptionItem.SetTitleIconVisible(bVisible: false);
					}
					instanceDungeonEntranceView.InstanceDungeonCaptionItem.SetCloseCallBack(instanceDungeonEntranceView.OnClickBtnClose);
					PopupCaptionItem? instanceDungeonCaptionItem3 = instanceDungeonEntranceView.InstanceDungeonCaptionItem;
					value = config.Value;
					instanceDungeonCaptionItem3.SetHelpBtnActive(value.HelpButtonId != 0);
					instanceDungeonEntranceView.InstanceDungeonCaptionItem.SetHelpCallBack(instanceDungeonEntranceView.OnClickedHelpButton);
					if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Default)
					{
						instanceDungeonEntranceView.MatchingCountDownItem?.PlayAnimation("Close");
						instanceDungeonEntranceView.MatchingCountDownItem?.SetUiActive(visibility: false);
					}
					instanceDungeonEntranceView.UpdateInstancesView();
					UniTask val = instanceDungeonEntranceView.UpdateScorePanelAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitViewAsync_003Ed__41>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private List<UniTask> _003Cpromises_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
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
						goto IL_02db;
					}
					instanceDungeonEntranceView.Vm.EntranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
					_003Cpromises_003E5__2 = new List<UniTask>();
					instanceDungeonEntranceView.InstanceDungeonCaptionItem = new PopupCaptionItem(instanceDungeonEntranceView.GetItem(6));
					val2 = instanceDungeonEntranceView.InstanceDungeonCaptionItem.CreateCaptionStateItem(instanceDungeonEntranceView.OnClickCaptionStateBtn);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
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
				instanceDungeonEntranceView.RefreshCaptionStateItemByData(InstanceDungeonEntranceModel.Instance.SelectInstanceId);
				instanceDungeonEntranceView.InstanceDungeonInfoItem = new InstanceDungeonInfoItem();
				instanceDungeonEntranceView.InstanceDungeonInfoItem.OpenParam = instanceDungeonEntranceView.Vm;
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.InstanceDungeonInfoItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_RightInfo", instanceDungeonEntranceView.GetItem(5)));
				instanceDungeonEntranceView.MatchingCountDownItem = new InstanceDungeonMatchingCountDown();
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.MatchingCountDownItem.CreateByResourceIdAsync("UiItem_OnlineApplyUILayer_Prefab", instanceDungeonEntranceView.GetItem(4)));
				instanceDungeonEntranceView.DynamicScrollViewComponent = instanceDungeonEntranceView.GetUIDynScrollViewComponent(0);
				instanceDungeonEntranceView.InstanceDetectDynamicItem = new InstanceDetectDynamicItem();
				instanceDungeonEntranceView.InstanceLoopScroll = new DynamicScrollView<InstanceDetectItem, InstanceDetectDynamicItem, InstanceDetectionDynamicData>(instanceDungeonEntranceView.DynamicScrollViewComponent, instanceDungeonEntranceView.GetItem(1), instanceDungeonEntranceView.InstanceDetectDynamicItem, instanceDungeonEntranceView.CreateInstanceGrid);
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.InstanceLoopScroll.Init());
				instanceDungeonEntranceView.InstanceDungeonTimeAndCountItem = new InstanceDungeonTimeAndCountItem();
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.InstanceDungeonTimeAndCountItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_TimeItem", instanceDungeonEntranceView.GetItem(7)));
				UUIItem? item = instanceDungeonEntranceView.GetItem(7);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				instanceDungeonEntranceView.OverPowerCurrencyItem = new PowerCurrencyItem();
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.OverPowerCurrencyItem.CreateByResourceIdAsync("UIItem_CommonCurrencyItem", instanceDungeonEntranceView.InstanceDungeonCaptionItem.GetCostContent()));
				instanceDungeonEntranceView.PowerCurrencyItem = new PowerCurrencyItem();
				instanceDungeonEntranceView.PowerCurrencyItem.SkipAutoAddEvent = true;
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.PowerCurrencyItem.CreateByResourceIdAsync("UIItem_CommonCurrencyItem", instanceDungeonEntranceView.InstanceDungeonCaptionItem.GetCostContent()));
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.UpdateInstanceBg());
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.Vm.RequestServerData());
				_003Cpromises_003E5__2.Add(instanceDungeonEntranceView.Vm.OnBeforeStartAsync());
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_02db;
				IL_02db:
				val.GetResult();
				UUIItem? originalItem = instanceDungeonEntranceView.MatchingCountDownItem.GetOriginalItem();
				if (originalItem != null)
				{
					originalItem.SetAnchorOffsetY(-98f);
				}
				instanceDungeonEntranceView.MatchingCountDownItem.SetUiActive(visibility: false);
				instanceDungeonEntranceView.InstanceDungeonInfoItem.InitButton(instanceDungeonEntranceView.OnClickBtnSolo, instanceDungeonEntranceView.OnClickBtnMultiple, instanceDungeonEntranceView.OnClickBtnTeam);
				instanceDungeonEntranceView.OverPowerCurrencyItem.SetActive(FunctionModel.Instance.IsOpen(EFunctionType.PowerStore));
				instanceDungeonEntranceView.OverPowerCurrencyItem.RefreshAddButtonActive();
				instanceDungeonEntranceView.OverPowerCurrencyItem.ShowWithoutText(6);
				instanceDungeonEntranceView.PowerCurrencyItem.ShowWithoutText(5);
				instanceDungeonEntranceView.PowerCurrencyItem.SetButtonFunction(instanceDungeonEntranceView.OpenPowerView);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromises_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromises_003E5__2 = null;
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
	private struct _003COnViewCloseAsync_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EUiViewName name;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (name == EUiViewName.PowerView)
				{
					instanceDungeonEntranceView.PlayPopupLevelSequenceReverse();
				}
				else if (name == EUiViewName.ActivityRewardPopUpView)
				{
					UniTask val2 = instanceDungeonEntranceView.UpdateScorePanelAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnViewCloseAsync_003Ed__71>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CRefreshInstanceByIdAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		public int id;

		public InstanceDetectionDynamicData data;

		public UUIExtendToggle toggle;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					instanceDungeonEntranceView.InstanceId = id;
					if (data != null && data.IsOnlyOneGrid && data.InstanceSeriesTitle != 0)
					{
						instanceDungeonEntranceView.SeriesId = data.InstanceSeriesTitle;
					}
					if (data != null)
					{
						if (instanceDungeonEntranceView.CurrentInstanceDynaimcData != null)
						{
							instanceDungeonEntranceView.CurrentInstanceDynaimcData.IsSelect = false;
						}
						instanceDungeonEntranceView.CurrentInstanceDynaimcData = data;
						instanceDungeonEntranceView.CurrentInstanceDynaimcData.IsSelect = true;
						instanceDungeonEntranceView.SeriesId = data.InstanceSeriesTitle;
					}
					InstanceDungeonEntranceModel.Instance.SelectInstanceId = instanceDungeonEntranceView.InstanceId;
					instanceDungeonEntranceView.RefreshCaptionStateItemByData(InstanceDungeonEntranceModel.Instance.SelectInstanceId);
					instanceDungeonEntranceView.CheckAndShowDungeonArchiveExpireTips();
					if (instanceDungeonEntranceView.CurrentInstanceToggle != null && instanceDungeonEntranceView.CurrentInstanceToggle != toggle)
					{
						instanceDungeonEntranceView.CurrentInstanceToggle.SetToggleState((EToggleState)0, true, false, false);
					}
					instanceDungeonEntranceView.CurrentInstanceToggle = toggle;
					instanceDungeonEntranceView.UiViewSequence.PlaySequence("Xz");
					EventSystem.Instance.Emit(EEventName.OnSelectInstanceIdChallenge, instanceDungeonEntranceView.InstanceId);
					UniTask val = instanceDungeonEntranceView.UpdateInstanceAllItemAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInstanceByIdAsync_003Ed__57>(ref val2, ref this);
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
	private struct _003CRefreshMowingInstanceAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
				if (mowingActivityData != null)
				{
					string activityLevelCountdownText = mowingActivityData.GetActivityLevelCountdownText(instanceDungeonEntranceView.InstanceId);
					instanceDungeonEntranceView.InstanceDungeonInfoItem.SetLockText(activityLevelCountdownText);
					if (string.IsNullOrEmpty(activityLevelCountdownText))
					{
						instanceDungeonEntranceView.NeedOnTimer = false;
						ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("ActivityMowing_Newlevel", (string)null));
						UniTask val2 = instanceDungeonEntranceView.UpdateInstanceAllItemAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMowingInstanceAsync_003Ed__43>(ref val, ref this);
							return;
						}
						goto IL_00bc;
					}
				}
				goto end_IL_000e;
				IL_00bc:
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
	private struct _003CRefreshTowerDefenceInstanceAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!TowerDefenseController.Instance.CheckIsInstanceUnlock(instanceDungeonEntranceView.InstanceId))
					{
						goto IL_00c6;
					}
					instanceDungeonEntranceView.NeedOnTimer = false;
					ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("ActivityMowing_Newlevel", (string)null));
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						instanceDungeonEntranceView.UpdateInstanceAllItemAsync(),
						instanceDungeonEntranceView.UpdateScorePanelAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTowerDefenceInstanceAsync_003Ed__45>(ref val2, ref this);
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
				instanceDungeonEntranceView.UpdateInstancesView();
				goto IL_00c6;
				IL_00c6:
				string lockText = TowerDefenseController.Instance.BuildInstanceCountDownText(instanceDungeonEntranceView.InstanceId) ?? "";
				instanceDungeonEntranceView.InstanceDungeonInfoItem.SetLockText(lockText);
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
	private struct _003CUpdateInstanceAllItemAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						instanceDungeonEntranceView.UpdateInstanceInfoItemAsync(),
						instanceDungeonEntranceView.UpdateInstanceBg()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInstanceAllItemAsync_003Ed__61>(ref val2, ref this);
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
				instanceDungeonEntranceView.UpdateTimeAndCountItem();
				instanceDungeonEntranceView.UpdatePowerItem();
				instanceDungeonEntranceView.NeedOnTimer = instanceDungeonEntranceView.Vm.CheckNeedOnTimer(instanceDungeonEntranceView.InstanceId);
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
	private struct _003CUpdateInstanceBg_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				Nullable instanceConfig = instanceDungeonEntranceView.InstanceConfig;
				if (instanceConfig.HasValue)
				{
					InstanceDungeon value = instanceConfig.Value;
					UniTask val2 = instanceDungeonEntranceView.SetTextureAsync(value.BannerPath, instanceDungeonEntranceView.GetTexture(3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInstanceBg_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
				UUITexture? texture = instanceDungeonEntranceView.GetTexture(3);
				if (texture != null)
				{
					((UUIItem)texture).SetUIActive(true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateInstanceDungeonSolarSpeedItemAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				Nullable instanceConfig = instanceDungeonEntranceView.InstanceConfig;
				int? num2;
				if (!instanceConfig.HasValue)
				{
					num2 = null;
				}
				else
				{
					InstanceDungeon valueOrDefault = instanceConfig.GetValueOrDefault();
					num2 = valueOrDefault.InstSubType;
				}
				if (num2 == 28)
				{
					if (instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem == null)
					{
						instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem = new InstanceDungeonSolarSpeedPanelItem();
						UniTask val2 = instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_TowerDefensePanel", instanceDungeonEntranceView.GetItem(8));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInstanceDungeonSolarSpeedItemAsync_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_00e7;
					}
					goto IL_00ee;
				}
				instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00ee:
				instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem?.SetUiActive(visibility: true);
				instanceDungeonEntranceView.InstanceDungeonSolarSpeedItem?.RefreshItem();
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				goto IL_00ee;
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
	private struct _003CUpdateInstanceDungeonTowerDefenseItemAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				bool flag = InstanceDungeonEntranceModel.Instance.IsSpecificInstanceDungeonBySubType(EDungeonSubType.TowerDefense);
				Nullable instanceConfig = instanceDungeonEntranceView.InstanceConfig;
				if (instanceConfig.HasValue)
				{
					InstanceDungeon valueOrDefault = instanceConfig.GetValueOrDefault();
					if (valueOrDefault.InstSubType == 21 && flag)
					{
						if (instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem == null)
						{
							instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem = new InstanceDungeonTowerDefensePanelItem();
							UniTask val2 = instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_TowerDefensePanel", instanceDungeonEntranceView.GetItem(8));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInstanceDungeonTowerDefenseItemAsync_003Ed__50>(ref val, ref this);
								return;
							}
							goto IL_00e4;
						}
						goto IL_00eb;
					}
				}
				instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem?.SetActive(visibility: false);
				goto end_IL_000e;
				IL_00e4:
				val.GetResult();
				goto IL_00eb;
				IL_00eb:
				instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem.SetActive(visibility: true);
				instanceDungeonEntranceView.InstanceDungeonTowerDefenseItem.RefreshItem();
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
	private struct _003CUpdateInstanceInfoItemAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonEntranceView.InstanceDungeonInfoItem.RefreshItem(instanceDungeonEntranceView.InstanceId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateInstanceInfoItemAsync_003Ed__63>(ref val2, ref this);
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
	private struct _003CUpdateMowingScorePanelItemAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private InstanceDungeonMowingPanelItemData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				}
				Nullable instanceConfig = instanceDungeonEntranceView.InstanceConfig;
				int? num2;
				if (!instanceConfig.HasValue)
				{
					num2 = null;
				}
				else
				{
					InstanceDungeon valueOrDefault = instanceConfig.GetValueOrDefault();
					num2 = valueOrDefault.InstSubType;
				}
				if (num2 == 22)
				{
					RiskHarvestInst riskHarvestInstConfigByInstanceId = MowingRiskModel.Instance.GetRiskHarvestInstConfigByInstanceId(instanceDungeonEntranceView.InstanceId);
					bool flag = !riskHarvestInstConfigByInstanceId.Accumulate;
					string scoreText = (flag ? MowingRiskModel.Instance.BuildInstanceTotalScore() : null);
					_003Cdata_003E5__2 = new InstanceDungeonMowingPanelItemData
					{
						ScoreItemActive = flag,
						ScoreText = scoreText,
						LeftBtnClickCallBack = () =>
						{
							UiManager.Instance.OpenView(EUiViewName.MowingBuffView, EMowingBuffViewUsage.BeforeBattle);
						},
						RightBtnClickCallBack = () =>
						{
							UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, MowingRiskModel.Instance.BuildActivityRewardViewData(), (bool success, int viewId) =>
							{
								if (success && UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonEntranceView))
								{
									UiManager.Instance.GetViewByName(EUiViewName.InstanceDungeonEntranceView)?.AddChildViewById(viewId);
								}
							});
						}
					};
					if (instanceDungeonEntranceView.InstanceDungeonMowingPanelItem == null)
					{
						instanceDungeonEntranceView.InstanceDungeonMowingPanelItem = new InstanceDungeonMowingPanelItem();
						UniTask val2 = instanceDungeonEntranceView.InstanceDungeonMowingPanelItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_MowingPanel", instanceDungeonEntranceView.GetItem(8));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateMowingScorePanelItemAsync_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_017d;
					}
					goto IL_0184;
				}
				instanceDungeonEntranceView.InstanceDungeonMowingPanelItem?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_017d:
				val.GetResult();
				goto IL_0184;
				IL_0184:
				instanceDungeonEntranceView.InstanceDungeonMowingPanelItem.SetActive(visibility: true);
				instanceDungeonEntranceView.InstanceDungeonMowingPanelItem.RefreshItemByData(_003Cdata_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CUpdateScorePanelAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonEntranceView instanceDungeonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						instanceDungeonEntranceView.UpdateMowingScorePanelItemAsync(),
						instanceDungeonEntranceView.UpdateInstanceDungeonTowerDefenseItemAsync(),
						instanceDungeonEntranceView.UpdateInstanceDungeonSolarSpeedItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateScorePanelAsync_003Ed__49>(ref val2, ref this);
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

	private int InstanceId;

	private int SeriesId;

	private Dictionary<int, int>? TitleInstanceGridNumberMap;

	private UUIExtendToggle? CurrentSeriesToggle;

	private UUIExtendToggle? CurrentInstanceToggle;

	private InstanceDetectionDynamicData? CurrentInstanceDynaimcData;

	private UUIDynScrollViewComponent? DynamicScrollViewComponent;

	private InstanceDetectDynamicItem? InstanceDetectDynamicItem;

	private DynamicScrollView<InstanceDetectItem, InstanceDetectDynamicItem, InstanceDetectionDynamicData>? InstanceLoopScroll;

	private int ScrollIndex;

	private bool NeedOnTimer;

	private float CountDownMs = 1000f;

	private InstanceDungeonInfoItem? InstanceDungeonInfoItem;

	private InstanceDungeonMatchingCountDown? MatchingCountDownItem;

	private PowerCurrencyItem? PowerCurrencyItem;

	private PowerCurrencyItem? OverPowerCurrencyItem;

	private PopupCaptionItem? InstanceDungeonCaptionItem;

	private InstanceDungeonTimeAndCountItem? InstanceDungeonTimeAndCountItem;

	private InstanceDungeonTowerDefensePanelItem? InstanceDungeonTowerDefenseItem;

	private InstanceDungeonMowingPanelItem? InstanceDungeonMowingPanelItem;

	private InstanceDungeonSolarSpeedPanelItem? InstanceDungeonSolarSpeedItem;

	private InstanceDungeonViewModelBase Vm;

	private const int MATCHING_ITEM_OFFSET = -98;

	private Nullable InstanceConfig
	{
		get
		{
			if (InstanceId == 0)
			{
				return null;
			}
			return InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		}
	}

	protected override void OnRegisterComponent()
	{
		Vm = (OpenParam as InstanceDungeonViewModelBase) ?? new BaseInstanceDungeonViewModel();
		Vm.RegisterView(this);
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		TitleInstanceGridNumberMap = new Dictionary<int, int>();
		SetDefaultSelect();
	}

	private void OpenPowerView(int index)
	{
		PowerController.Instance.OpenPowerView();
	}

	protected override void OnTick(float delta)
	{
		if (NeedOnTimer)
		{
			Vm.TimerRefreshFunction(delta);
		}
	}

	protected override void OnBeforeShow()
	{
		InitView();
	}

	protected override void OnAfterShow()
	{
		MatchingCountDownItem.BindOnClickBtnCancelMatching(() =>
		{
			InstanceDungeonEntranceController.Instance.CancelMatchRequest();
		});
		MatchingCountDownItem.BindOnAfterCloseAnimation((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetMatchingItemActive(isShow: false);
			}
		});
		if (Vm.InstanceIdList.Length == 0)
		{
			GetItem(2).SetUIActive(false);
		}
		else if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			SetMatchingItemActive(isShow: true);
			MatchingCountDownItem?.PlayAnimation("Start");
			MatchingCountDownItem.StartTimer();
		}
	}

	protected override void OnBeforeHide()
	{
		Vm.OnBeforeHide();
	}

	protected override void OnBeforeDestroy()
	{
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			ScrollingTipsController.Instance.ShowTipsById("MatchingBackground");
		}
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
		Vm.OnBeforeDestroy();
		MatchingCountDownItem = null;
		PowerCurrencyItem?.Destroy();
		OverPowerCurrencyItem?.Destroy();
		if (InstanceLoopScroll != null)
		{
			InstanceLoopScroll.ClearChildren();
			InstanceLoopScroll = null;
		}
		DynamicScrollViewComponent = null;
		EventSystem.Instance.Emit(EEventName.OnBeforeDestroyInstanceDungeonEntranceView);
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = 0;
		EventSystem.Instance.Emit(EEventName.CloseInstanceEntrancePositively, Vm.EntranceId);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnViewClose);
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnViewClose);
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
	}

	private void SetDefaultSelect()
	{
		int selectInstanceId = InstanceDungeonEntranceModel.Instance.SelectInstanceId;
		if (selectInstanceId > 0)
		{
			foreach (var (seriesId, list2) in Vm.InstanceByTitleMap)
			{
				if (list2.Contains(selectInstanceId))
				{
					SeriesId = seriesId;
					InstanceId = selectInstanceId;
					return;
				}
			}
		}
		InstanceDungeonEntranceViewSelectData defaultSelectData = Vm.GetDefaultSelectData();
		if (defaultSelectData != null)
		{
			SeriesId = defaultSelectData.SeriesId;
			InstanceId = defaultSelectData.InstanceId;
		}
	}

	private void OnClickCaptionStateBtn()
	{
		HelpController.Instance.OpenHelpById(242);
	}

	private void InitView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("InstanceDungeonEntranceView.RefreshInstance", [AsyncStateMachine(typeof(_003C_003CInitView_003Eb__40_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CInitView_003Eb__40_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CInitView_003Eb__40_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CInitViewAsync_003Ed__41))]
	private UniTask InitViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitViewAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitViewAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshMowingInstance()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("InstanceDungeonEntranceView.RefreshInstance", [AsyncStateMachine(typeof(_003C_003CRefreshMowingInstance_003Eb__42_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshMowingInstance_003Eb__42_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshMowingInstance_003Eb__42_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshMowingInstanceAsync_003Ed__43))]
	private UniTask RefreshMowingInstanceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMowingInstanceAsync_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMowingInstanceAsync_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshTowerDefenseInstance()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("InstanceDungeonEntranceView.RefreshInstance", [AsyncStateMachine(typeof(_003C_003CRefreshTowerDefenseInstance_003Eb__44_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshTowerDefenseInstance_003Eb__44_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshTowerDefenseInstance_003Eb__44_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshTowerDefenceInstanceAsync_003Ed__45))]
	private UniTask RefreshTowerDefenceInstanceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTowerDefenceInstanceAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTowerDefenceInstanceAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSolarSpeedInstance(float delta, bool force = false)
	{
		if (!force)
		{
			CountDownMs -= delta;
			if (CountDownMs > 0f)
			{
				return;
			}
		}
		if (InstanceLoopScroll != null)
		{
			for (int i = 0; i < InstanceLoopScroll.GetScrollItemCount(); i++)
			{
				InstanceLoopScroll.GetScrollItemFromIndex(i)?.UpdateSelf();
			}
		}
		UpdateUnlockStateItem();
		CountDownMs = 1000f;
	}

	private void RefreshCaptionStateItemByData(int dungeonId)
	{
		bool flag = InstanceDungeonEntranceModel.Instance.IsDungeonArchiveActivate(dungeonId);
		InstanceDungeonCaptionItem.SetCaptionStateActive(flag);
		InstanceDungeonCaptionItem.SetCaptionChangeColor(useChangeColor: false);
		if (flag)
		{
			if (InstanceDungeonEntranceModel.Instance.HasDungeonArchive(dungeonId))
			{
				InstanceDungeonCaptionItem.SetCaptionStateTip("instance_HaveRecord");
				InstanceDungeonCaptionItem.SetCaptionChangeColor(useChangeColor: true);
			}
			else if (InstanceDungeonEntranceModel.Instance.IsDungeonSupportAndWithoutArchive(dungeonId))
			{
				InstanceDungeonCaptionItem.SetCaptionStateTip("instance_Record_leave");
			}
		}
	}

	private void UpdateInstancesView()
	{
		InstanceDetectionDynamicData[] instanceListBySelectSeriesId = GetInstanceListBySelectSeriesId();
		InstanceLoopScroll.RefreshByData(instanceListBySelectSeriesId);
		GetItem(2).SetUIActive(true);
		InstanceLoopScroll.BindLateUpdate((float _) =>
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int scrollItemCount = InstanceLoopScroll.GetScrollItemCount();
			if (ScrollIndex + 1 < scrollItemCount)
			{
				InstanceLoopScroll.UnBindLateUpdate();
			}
			else
			{
				int num = Vm.InstanceByTitleMap?.Count ?? 0;
				if (ScrollIndex >= num)
				{
					ScrollIndex = num - 1;
				}
				UniTaskExtensions.Forget(InstanceLoopScroll.ScrollToItemIndex(ScrollIndex));
				InstanceLoopScroll.UnBindLateUpdate();
			}
		});
	}

	[AsyncStateMachine(typeof(_003CUpdateScorePanelAsync_003Ed__49))]
	private UniTask UpdateScorePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateScorePanelAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateScorePanelAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateInstanceDungeonTowerDefenseItemAsync_003Ed__50))]
	private UniTask UpdateInstanceDungeonTowerDefenseItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInstanceDungeonTowerDefenseItemAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInstanceDungeonTowerDefenseItemAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateInstanceDungeonSolarSpeedItemAsync_003Ed__51))]
	private UniTask UpdateInstanceDungeonSolarSpeedItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInstanceDungeonSolarSpeedItemAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInstanceDungeonSolarSpeedItemAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateMowingScorePanelItemAsync_003Ed__52))]
	private UniTask UpdateMowingScorePanelItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateMowingScorePanelItemAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateMowingScorePanelItemAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private InstanceDetectItem CreateInstanceGrid(InstanceDetectionDynamicData data, UUIItem uiItem, int index)
	{
		InstanceDetectItem instanceDetectItem = new InstanceDetectItem();
		instanceDetectItem.OpenParam = Vm;
		instanceDetectItem.BindClickInstanceCallback(RefreshInstanceById);
		instanceDetectItem.BindClickSeriesCallback(RefreshSeriesById);
		instanceDetectItem.BindCanExecuteChange(CanExecuteChange);
		instanceDetectItem.BindCanShowRedDot(CanShowRedDot);
		instanceDetectItem.BindIconRightPathGetter(InstanceDungeonEntranceController.Instance.GetIconRightPathGetter);
		return instanceDetectItem;
	}

	private void RefreshSeriesById(int id, UUIExtendToggle toggle, bool isShow)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSeriesToggle != null && CurrentSeriesToggle != toggle)
		{
			CurrentSeriesToggle.SetToggleState((EToggleState)0, true, false, false);
		}
		CurrentSeriesToggle = toggle;
		SeriesId = (isShow ? id : (-1));
		InstanceId = (isShow ? Vm.InstanceByTitleMap[id][0] : InstanceId);
		InstanceDetectionDynamicData[] instanceListBySelectSeriesId = GetInstanceListBySelectSeriesId();
		InstanceLoopScroll.RefreshByData(instanceListBySelectSeriesId);
		InstanceLoopScroll.BindLateUpdate(ScrollToItem);
	}

	private void ScrollToItem(float delta)
	{
		int valueOrDefault = TitleInstanceGridNumberMap.GetValueOrDefault(SeriesId, 0);
		float scrollProgress = (float)(ScrollIndex - 1) / (float)(Vm.InstanceByTitleMap.Count + valueOrDefault);
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(0)).SetScrollProgress(scrollProgress);
		InstanceLoopScroll?.UnBindLateUpdate();
	}

	private void RefreshInstanceById(int id, UUIExtendToggle toggle, InstanceDetectionDynamicData? data = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass56_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass56_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.id = id;
		CS_0024_003C_003E8__locals5.toggle = toggle;
		CS_0024_003C_003E8__locals5.data = data;
		UiAsyncTask task = new UiAsyncTask("InstanceDungeonEntranceView.RefreshInstance", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass56_0._003C_003CRefreshInstanceById_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass56_0._003C_003CRefreshInstanceById_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass56_0._003C_003CRefreshInstanceById_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshInstanceByIdAsync_003Ed__57))]
	private UniTask RefreshInstanceByIdAsync(int id, UUIExtendToggle toggle, InstanceDetectionDynamicData? data = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshInstanceByIdAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.toggle = toggle;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshInstanceByIdAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckAndShowDungeonArchiveExpireTips()
	{
		int selectInstanceId = InstanceDungeonEntranceModel.Instance.SelectInstanceId;
		InstanceDungeonController.Instance.CheckAndShowDungeonArchiveExpireTips(selectInstanceId);
	}

	private bool CanExecuteChange(int id)
	{
		return InstanceId != id;
	}

	private bool CanShowRedDot(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceConfig = InstanceConfig;
		InstanceDungeon valueOrDefault;
		if (instanceConfig.HasValue)
		{
			valueOrDefault = instanceConfig.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 21)
			{
				if (Vm.InstanceByTitleMap.TryGetValue(id, out List<int> value))
				{
					foreach (int item in value)
					{
						if (Vm.CheckInstanceItemHasRedDot(item))
						{
							return true;
						}
					}
				}
				goto IL_00b0;
			}
		}
		instanceConfig = InstanceConfig;
		if (instanceConfig.HasValue)
		{
			valueOrDefault = instanceConfig.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 28)
			{
				return SolarSpeedModel.Instance.HasRedDotByInstanceId(id);
			}
		}
		goto IL_00b0;
		IL_00b0:
		return false;
	}

	[AsyncStateMachine(typeof(_003CUpdateInstanceAllItemAsync_003Ed__61))]
	private UniTask UpdateInstanceAllItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInstanceAllItemAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInstanceAllItemAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateInstanceBg_003Ed__62))]
	private UniTask UpdateInstanceBg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInstanceBg_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInstanceBg_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateInstanceInfoItemAsync_003Ed__63))]
	private UniTask UpdateInstanceInfoItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateInstanceInfoItemAsync_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateInstanceInfoItemAsync_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateTimeAndCountItem()
	{
		InstanceDungeonTimeAndCountItem.RefreshItem(InstanceId);
	}

	private void UpdateUnlockStateItem()
	{
		InstanceDungeonInfoItem.UpdateInstanceDungeonLockItemAndCostItem();
	}

	private void UpdatePowerItem()
	{
		int? instancePowerCost = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(InstanceId);
		if ((!instancePowerCost.HasValue || instancePowerCost.GetValueOrDefault() <= 0) ? true : false)
		{
			PowerCurrencyItem.SetActive(visibility: false);
			OverPowerCurrencyItem.SetActive(visibility: false);
		}
		else
		{
			PowerCurrencyItem.SetActive(visibility: true);
			OverPowerCurrencyItem.SetActive(visibility: true);
		}
	}

	private void SetMatchingItemActive(bool isShow)
	{
		InstanceDungeonInfoItem?.SetMatchingItemActive(isShow);
	}

	private void OnClickBtnClose()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PowerView))
		{
			UiManager.Instance.CloseView(EUiViewName.PowerView);
		}
		UiViewSequence.CloseSequenceName = "Close01";
		CloseMe();
	}

	private void PlayPopupLevelSequenceReverse()
	{
		UiViewSequence.StopSequenceByKey("Popup");
		UiViewSequence.PlaySequencePurely("Popup", blockClick: false, isReverse: true);
	}

	private void OnViewClose(EUiViewName name, int viewId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass70_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass70_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.name = name;
		UiAsyncTask task = new UiAsyncTask("InstanceDungeonEntranceView.RefreshInstance", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass70_0._003C_003COnViewClose_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass70_0._003C_003COnViewClose_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass70_0._003C_003COnViewClose_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003COnViewCloseAsync_003Ed__71))]
	private UniTask OnViewCloseAsync(EUiViewName name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnViewCloseAsync_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnViewCloseAsync_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BeginMatching()
	{
		MatchingCountDownItem.SetMatchingTime(0);
		MatchingCountDownItem.StartTimer();
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.MatchConfirm:
			MatchingCountDownItem?.PlayAnimation("Finish");
			UiManager.Instance.OpenView(EUiViewName.OnlineInstanceMatchTips);
			break;
		case EInstanceMatchState.Default:
			MatchingCountDownItem?.PlayAnimation("Close");
			break;
		case EInstanceMatchState.Matching:
			ScrollingTipsController.Instance.ShowTipsById("MatchingOtherCancel");
			MatchingCountDownItem?.PlayAnimation("Start");
			SetMatchingItemActive(isShow: true);
			BeginMatching();
			break;
		case EInstanceMatchState.ConfirmToReady:
			SetMatchingItemActive(isShow: false);
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			if (UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonMonsterPreView))
			{
				UiManager.Instance.CloseView(EUiViewName.InstanceDungeonMonsterPreView);
			}
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.GetMatchingId(), isMulti: true);
			EventSystem.Instance.Emit(EEventName.OnEnterTeam);
			break;
		case EInstanceMatchState.Waiting:
			break;
		}
	}

	private void OnMatchingBegin()
	{
		SetMatchingItemActive(isShow: true);
		MatchingCountDownItem?.PlayAnimation("Start");
		MatchingCountDownItem?.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		BeginMatching();
		UpdateUnlockStateItem();
	}

	private InstanceDetectionDynamicData[] GetInstanceListBySelectSeriesId()
	{
		ScrollIndex = 0;
		List<InstanceDetectionDynamicData> list = new List<InstanceDetectionDynamicData>();
		int num = -1;
		RefreshInstanceIdByTitleMap();
		(InstanceDetectionDynamicData[], int) diyInstanceDetectionDynamicData = Vm.GetDiyInstanceDetectionDynamicData(SeriesId, InstanceId);
		var (array, _) = diyInstanceDetectionDynamicData;
		if (array.Length != 0)
		{
			ScrollIndex = diyInstanceDetectionDynamicData.Item2;
			return array;
		}
		bool flag = TitleInstanceGridNumberMap.Count == 1;
		bool flag2 = false;
		foreach (var (num3, list3) in Vm.InstanceByTitleMap)
		{
			bool flag3 = num3 == SeriesId;
			bool flag4 = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)TitleInstanceGridNumberMap, num3) == 1;
			Vm.SortInstanceArray(list3);
			foreach (int item in list3)
			{
				if ((num != num3 && !flag) || ((num != num3) & flag & flag4))
				{
					InstanceDetectionDynamicData instanceDetectionDynamicData = new InstanceDetectionDynamicData();
					instanceDetectionDynamicData.InstanceSeriesTitle = num3;
					instanceDetectionDynamicData.InstanceGirdId = item;
					instanceDetectionDynamicData.IsSelect = flag3;
					instanceDetectionDynamicData.IsOnlyOneGrid = flag4;
					num = num3;
					list.Add(instanceDetectionDynamicData);
					if (SeriesId == InstanceId && InstanceId == item)
					{
						flag2 = true;
					}
					if (!flag2)
					{
						ScrollIndex++;
					}
					if (flag & flag4)
					{
						break;
					}
				}
				if (flag3 && !flag4)
				{
					InstanceDetectionDynamicData instanceDetectionDynamicData2 = new InstanceDetectionDynamicData();
					instanceDetectionDynamicData2.InstanceGirdId = item;
					instanceDetectionDynamicData2.IsSelect = item == InstanceId;
					instanceDetectionDynamicData2.IsShow = flag3;
					list.Add(instanceDetectionDynamicData2);
					if (instanceDetectionDynamicData2.IsSelect)
					{
						flag2 = true;
					}
					if (!flag2)
					{
						ScrollIndex++;
					}
				}
			}
		}
		return list.ToArray();
	}

	private void RefreshInstanceIdByTitleMap()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		TitleInstanceGridNumberMap.Clear();
		bool flag = InstanceId != 0;
		foreach (var (num5, list2) in Vm.InstanceByTitleMap)
		{
			if (num2 == 0)
			{
				num2 = num5;
			}
			TitleInstanceGridNumberMap[num5] = list2.Count;
			if (flag)
			{
				continue;
			}
			foreach (int item in list2)
			{
				if (SeriesId != 0 && num5 != SeriesId)
				{
					continue;
				}
				if (num == 0)
				{
					num = item;
				}
				bool flag2 = InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(item);
				if (flag2 && item > InstanceId)
				{
					bool flag3 = ExchangeRewardModel.Instance.IsFinishInstance(item);
					int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(item, WorldLevelModel.Instance.CurWorldLevel);
					if (flag2 && !flag3 && recommendLevel > num3)
					{
						InstanceId = item;
						SeriesId = num5;
						num3 = recommendLevel;
					}
				}
			}
		}
		if (InstanceId == 0)
		{
			InstanceId = num;
		}
		if (SeriesId == 0)
		{
			SeriesId = num2;
		}
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = InstanceId;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int index = int.Parse(configParams[0]) - 1;
		InstanceDetectItem scrollItemFromIndex = InstanceLoopScroll.GetScrollItemFromIndex(index);
		if (scrollItemFromIndex == null)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)16, "副本入口聚焦引导extraParam字段配置错误, 找不到对应的副本选项", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		UUIItem val = ((ULGUIBehaviour)scrollItemFromIndex.GetExtendToggleForGuide()).RootUIComp.Get();
		return new UUIItem[2] { val, val };
	}

	private void OnClickedHelpButton()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntrance value = InstanceDungeonEntranceConfig.Instance.GetConfig(Vm.EntranceId).Value;
		int helpButtonId = value.HelpButtonId;
		HelpController.Instance.OpenHelpById(helpButtonId);
	}

	private void OnClickBtnSolo()
	{
		int instanceId = InstanceId;
		if (instanceId == 0)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)16, "副本入口界面点击挑战错误，当前未选择副本", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(instanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
			return;
		}
		if (RoleController.Instance.IsInRoleTrial() && !InstanceDungeonController.Instance.CanTrialRoleEnterDungeon(Vm.EntranceId, instanceId))
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return;
		}
		if (InstanceDungeonController.Instance.IsForbidDungeon(instanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
		}
		InstanceDungeonModel.Instance.InstanceContinue = false;
		if (InstanceDungeonEntranceModel.Instance.IsDungeonArchiveActivate(instanceId) && InstanceDungeonEntranceModel.Instance.HasDungeonArchive(instanceId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DungeonContinuePlayConfirm);
			Action value = () =>
			{
				InstanceDungeonModel.Instance.InstanceContinue = true;
				HandleSoloEnterDungeon();
			};
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = value;
			confirmBoxDataNew.FunctionMap[1] = ContinueCallback;
			confirmBoxDataNew.FunctionMap[-1] = CloseCallBack;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			HandleSoloEnterDungeon();
		}
		static void CloseCallBack()
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		}
		void ContinueCallback()
		{
			HandleSoloEnterDungeon();
		}
	}

	private void HandleSoloEnterDungeon()
	{
		int instanceId = InstanceId;
		BattleTeamModel.Instance.Context.SetMultiEntry(value: false);
		bool powerEnough = PowerModel.Instance.IsPowerWithConvertedEnough(InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(InstanceId));
		if (InstanceDungeonEntranceModel.Instance.CheckInstanceLevelTooLow(InstanceId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceLevelTooLowToGetPhantom);
			confirmBoxDataNew.FunctionMap[2] = ConfirmCallback;
			confirmBoxDataNew.FunctionMap[1] = CancelCallback;
			int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(instanceId);
			confirmBoxDataNew.SetTextArgs(unlockCondition[1].ToString());
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		if (!powerEnough)
		{
			InstanceDungeonModel instance = InstanceDungeonModel.Instance;
			if (instance == null || !instance.HidePowerLackConfirmBox)
			{
				OpenPowerConfirm();
				return;
			}
		}
		InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
		InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		void CancelCallback()
		{
			PlayPopupLevelSequenceReverse();
		}
		void ConfirmCallback()
		{
			if (!powerEnough && !InstanceDungeonModel.Instance.HidePowerLackConfirmBox)
			{
				OpenPowerConfirm();
			}
			else
			{
				InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
				InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
			}
		}
	}

	private void OpenPowerConfirm()
	{
		int instanceId = InstanceId;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PowerNotEnoughForDungeon);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			PlayPopupLevelSequenceReverse();
			InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		};
		confirmBoxDataNew.FunctionMap[1] = PlayPopupLevelSequenceReverse;
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
		confirmBoxDataNew.SetToggleFunction(OnClickedNotShowConfirm);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBtnTeam()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)5, "非联机下无法进行组队挑战，请联系程序查BUG", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
		InstanceDungeonModel.Instance.InstanceContinue = false;
		InstanceDungeonEntranceModel.Instance.SetMatchingId(InstanceId);
		if (OnlineModel.Instance.GetCurrentTeamSize() <= 1)
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(InstanceId, isInviteTeammate: false);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMultiStart);
		Action value = () =>
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(InstanceId, isInviteTeammate: true);
		};
		Action value2 = () =>
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(InstanceId, isInviteTeammate: false);
		};
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = value;
		confirmBoxDataNew.FunctionMap[1] = value2;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBtnMultiple()
	{
		if (!OnlineController.Instance.ShowTipsWhenOnlineDisabled())
		{
			return;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanChallenge(InstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonLackChallengeTimes");
			return;
		}
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return;
		}
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Online))
		{
			ScrollingTipsController.Instance.ShowTipsById("IsNotOpenOnline");
			return;
		}
		if (InstanceDungeonController.Instance.IsForbidDungeon(InstanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			return;
		}
		BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
		InstanceDungeonModel.Instance.InstanceContinue = false;
		MatchingCountDownItem.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		if (GameModeModel.Instance.IsMulti)
		{
			int currentTeamSize = OnlineModel.Instance.GetCurrentTeamSize();
			if (currentTeamSize <= 1)
			{
				InstanceDungeonEntranceController.Instance.StartMatchRequest(InstanceId);
			}
			else if (currentTeamSize < OnlineModel.Instance.TeamMaxSize)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMatchStart);
				Action value = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(InstanceId, inviteTeamWorld: true);
				};
				Action value2 = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(InstanceId);
				};
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				confirmBoxDataNew.FunctionMap[2] = value;
				confirmBoxDataNew.FunctionMap[1] = value2;
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("CanNotMatching");
			}
		}
		else
		{
			InstanceDungeonEntranceController.Instance.StartMatchRequest(InstanceId);
		}
	}

	private void OnClickedNotShowConfirm(bool isSelectedOn)
	{
		InstanceDungeonModel.Instance.HidePowerLackConfirmBox = isSelectedOn;
	}

	public UUIItem? GetRewardPanelItem()
	{
		return GetItem(8);
	}
}
