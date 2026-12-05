using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankViewV2 : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int LoopScrollView = 1;

		public const int RankItem = 2;

		public const int EmptyItem = 3;

		public const int OwnerItem = 4;

		public const int TabLayout = 5;

		public const int TabItem = 6;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshContent_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshRankLayout(obj.tabType, obj.isFirst);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshContent_003Eb__0_003Ed>(ref val2, ref this);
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

		public TowerDefenseRankViewV2 _003C_003E4__this;

		public TowerDefenceDefine.ETabType tabType;

		public bool isFirst;

		[AsyncStateMachine(typeof(_003C_003CRefreshContent_003Eb__0_003Ed))]
		internal UniTask _003CRefreshContent_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshContent_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshContent_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAnonymousToggle_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseRankViewV.AnonymousToggle = new PopupCaptionToggleItem();
					UniTask val = towerDefenseRankViewV.AnonymousToggle.CreateByResourceIdAsync("TogTabCName", towerDefenseRankViewV.Caption.GetToggleRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAnonymousToggle_003Ed__12>(ref val2, ref this);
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
				towerDefenseRankViewV.AnonymousToggle.SetClickToggleCallback(towerDefenseRankViewV.Vm.ToggleAnonymousClick);
				towerDefenseRankViewV.AnonymousToggle.SetNameText("PrefabTextItem_1272901509_Text");
				towerDefenseRankViewV.AnonymousToggle.SetUiActive(visibility: false);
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
	private struct _003CInitCaption_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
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
						goto IL_010c;
					}
					towerDefenseRankViewV.Caption = new PopupCaptionItem();
					val2 = towerDefenseRankViewV.Caption.CreateThenShowByActorAsync(((UActorComponent)towerDefenseRankViewV.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__11>(ref val, ref this);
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
				towerDefenseRankViewV.Caption.SetCloseCallBack(towerDefenseRankViewV.OnClickBackBtn);
				towerDefenseRankViewV.Caption.SetHelpBtnActive(state: false);
				val2 = towerDefenseRankViewV.InitAnonymousToggle();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_010c;
				IL_010c:
				val.GetResult();
				towerDefenseRankViewV.Caption.SetTitle(TowerDefenseController.Instance.GetActivitySubViewTitle());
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
	private struct _003CInitOwnRankItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseRankViewV.OwnRankItem = new TowerDefenseRankOwnerItemV2();
					towerDefenseRankViewV.OwnRankItem.OpenParam = towerDefenseRankViewV.Vm;
					UniTask val = towerDefenseRankViewV.OwnRankItem.CreateThenShowByActorAsync(((UActorComponent)towerDefenseRankViewV.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitOwnRankItem_003Ed__18>(ref val2, ref this);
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
	private struct _003CInitTabLayout_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = towerDefenseRankViewV.GetLayoutBase(5);
					Func<TowerDefenseRankTabItemV2> gridProxyCreateFunction = towerDefenseRankViewV.InitTabItem;
					AActor owner = ((UActorComponent)towerDefenseRankViewV.GetItem(6)).GetOwner();
					towerDefenseRankViewV.TabLayout = new GenericLayout<TowerDefenseRankTabItemV2, TowerDefenceDefine.ETabType>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					TowerDefenceDefine.ETabType[] data = (TowerDefenceDefine.ETabType[])Enum.GetValues(typeof(TowerDefenceDefine.ETabType));
					UniTask val = towerDefenseRankViewV.TabLayout.RefreshByDataAsync(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabLayout_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						towerDefenseRankViewV.Vm.RequestRankData(),
						towerDefenseRankViewV.InitOwnRankItem(),
						towerDefenseRankViewV.InitTabLayout(),
						towerDefenseRankViewV.InitCaption()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				towerDefenseRankViewV.InitAnonymousToggleState();
				towerDefenseRankViewV.InitRankScroll();
				towerDefenseRankViewV.SequencePlayer = new LevelSequencePlayer(towerDefenseRankViewV.RootItem);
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
	private struct _003CRefreshRankLayout_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenceDefine.ETabType tabType;

		public TowerDefenseRankViewV2 _003C_003E4__this;

		public bool playGridAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankViewV2 towerDefenseRankViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<TowerDefenseRankItemData> rankDataListByTabType = TowerDefenseModel.Instance.RankData.GetRankDataListByTabType(tabType);
					bool flag = rankDataListByTabType.Count > 0;
					UUIItem? item = towerDefenseRankViewV.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(!flag);
					}
					towerDefenseRankViewV.RankScroll.SetTargetRootComponentActive(flag);
					if (!flag)
					{
						goto IL_00c5;
					}
					UniTask val = towerDefenseRankViewV.RankScroll.RefreshByDataAsync(rankDataListByTabType, keepContentPosition: false, playGridAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRankLayout_003Ed__21>(ref val2, ref this);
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
				goto IL_00c5;
				IL_00c5:
				TowerDefenseRankItemData selfRankDataByTabType = TowerDefenseModel.Instance.RankData.GetSelfRankDataByTabType(tabType);
				towerDefenseRankViewV.OwnRankItem.Refresh(selfRankDataByTabType, isSelected: false, 0);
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

	private PopupCaptionItem? Caption;

	private PopupCaptionToggleItem? AnonymousToggle;

	private GenericLayout<TowerDefenseRankTabItemV2, TowerDefenceDefine.ETabType> TabLayout;

	private LoopScrollView<TowerDefenseRankItemV2, TowerDefenseRankItemData> RankScroll;

	private TowerDefenseRankItemV2 OwnRankItem;

	private TowerDefenseRankViewModelV2 Vm;

	private LevelSequencePlayer? SequencePlayer;

	private bool HasPlayedListAnim;

	public TowerDefenseRankViewV2(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		Vm = OpenParam as TowerDefenseRankViewModelV2;
		Vm.RegisterView(this);
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__11))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitAnonymousToggle_003Ed__12))]
	private UniTask InitAnonymousToggle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAnonymousToggle_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAnonymousToggle_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAnonymousToggleState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = (EToggleState)(TowerDefenseModel.Instance.RankData.IsOpenAnonymousName ? 1 : 0);
		AnonymousToggle?.InitToggleState(toggleState);
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		bool flag = TowerDefenseModel.Instance.RankData.IsOwnSingleBestRecord(Vm.InstanceId);
		TabLayout.GetLayoutItemByIndex((!flag) ? 1 : 0)?.SetToggleState(isActive: true, bFire: true);
	}

	[AsyncStateMachine(typeof(_003CInitTabLayout_003Ed__16))]
	private UniTask InitTabLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabLayout_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabLayout_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRankScroll()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		RankScroll = new LoopScrollView<TowerDefenseRankItemV2, TowerDefenseRankItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitRankItem);
	}

	[AsyncStateMachine(typeof(_003CInitOwnRankItem_003Ed__18))]
	private UniTask InitOwnRankItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitOwnRankItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitOwnRankItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TowerDefenseRankTabItemV2 InitTabItem()
	{
		return new TowerDefenseRankTabItemV2
		{
			OpenParam = Vm
		};
	}

	private TowerDefenseRankItemV2 InitRankItem()
	{
		return new TowerDefenseRankItemV2
		{
			OpenParam = Vm
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshRankLayout_003Ed__21))]
	private UniTask RefreshRankLayout(TowerDefenceDefine.ETabType tabType, bool playGridAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRankLayout_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tabType = tabType;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRankLayout_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetLastTabItemSelected(TowerDefenceDefine.ETabType tabType)
	{
		TabLayout.GetLayoutItemByIndex((int)tabType)?.SetToggleState(isActive: false);
	}

	public void RefreshContent(TowerDefenceDefine.ETabType tabType)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.tabType = tabType;
		CS_0024_003C_003E8__locals6.isFirst = !HasPlayedListAnim;
		HasPlayedListAnim = true;
		if (!CS_0024_003C_003E8__locals6.isFirst)
		{
			SequencePlayer?.StopSequenceByKey("Switch");
			SequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		UiAsyncTask task = new UiAsyncTask("TowerDefenseRankViewV2.RefreshContent", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003CRefreshContent_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass23_0._003C_003CRefreshContent_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003CRefreshContent_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
		RefreshAnonymousToggle(CS_0024_003C_003E8__locals6.tabType);
	}

	private void RefreshAnonymousToggle(TowerDefenceDefine.ETabType tabType)
	{
		TowerDefenseRankItemData selfRankDataByTabType = TowerDefenseModel.Instance.RankData.GetSelfRankDataByTabType(tabType);
		AnonymousToggle?.SetUiActive(selfRankDataByTabType.IsInRank);
	}

	public void RefreshContentShowName()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		OwnRankItem.RefreshPlayerName();
		int startGridIndex = RankScroll.StartGridIndex;
		int endGridIndex = RankScroll.EndGridIndex;
		for (int i = startGridIndex; i <= endGridIndex; i++)
		{
			TowerDefenseRankItemData towerDefenseRankItemData = RankScroll.TryGetCachedData(i);
			if (towerDefenseRankItemData != null && towerDefenseRankItemData.IsSelfInData)
			{
				RankScroll.RefreshGridProxy(i);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
	}
}
