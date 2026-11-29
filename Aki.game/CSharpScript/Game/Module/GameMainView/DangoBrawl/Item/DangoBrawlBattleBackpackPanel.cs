using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBackpackPanel : UiPanelBase
{
	private enum EComp
	{
		PnlOffsetL,
		BackpackItem,
		BackpackBagItem,
		PnlBagLayer,
		PnlItemLayer
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAcquireBag_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DangoBrawlBattleBackpack> _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		private DangoBrawlBattleBackpack _003Cbag_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			DangoBrawlBattleBackpack result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				if (!dangoBrawlBattleBackpackPanel.BagPool.Empty)
				{
					result = dangoBrawlBattleBackpackPanel.BagPool.Pop();
				}
				else
				{
					UUIItem item = dangoBrawlBattleBackpackPanel.GetItem(2);
					UUIItem item2 = dangoBrawlBattleBackpackPanel.GetItem(3);
					if (item != null && item2 != null)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						_003Cbag_003E5__2 = new DangoBrawlBattleBackpack();
						UniTask val3 = _003Cbag_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAcquireBag_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_00d1;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00d1:
				val.GetResult();
				result = _003Cbag_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbag_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbag_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CAcquireBagItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DangoBrawlBattleBackpackItem> _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		private DangoBrawlBattleBackpackItem _003CbagItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			DangoBrawlBattleBackpackItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				if (!dangoBrawlBattleBackpackPanel.BagItemPool.Empty)
				{
					result = dangoBrawlBattleBackpackPanel.BagItemPool.Pop();
				}
				else
				{
					UUIItem item = dangoBrawlBattleBackpackPanel.GetItem(1);
					UUIItem item2 = dangoBrawlBattleBackpackPanel.GetItem(4);
					if (item != null && item2 != null)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						val2.SetUIActive(true);
						_003CbagItem_003E5__2 = new DangoBrawlBattleBackpackItem();
						UniTask val3 = _003CbagItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAcquireBagItem_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00d9;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00d9:
				val.GetResult();
				result = _003CbagItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbagItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbagItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateBag_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public DangoBrawlNormalBagItemInfo info;

		private Awaiter<DangoBrawlBattleBackpack?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DangoBrawlBattleBackpack> val;
				if (num != 0)
				{
					val = dangoBrawlBattleBackpackPanel.AcquireBag().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DangoBrawlBattleBackpack>, _003CCreateBag_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlBattleBackpack result = val.GetResult();
				if (result != null)
				{
					dangoBrawlBattleBackpackPanel.BagMap[info.Inst.Uid] = result;
					result.OnClickItem = dangoBrawlBattleBackpackPanel.OnClickBag;
					result.RefreshOnShow(info);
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
	private struct _003CCreateBag_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public DangoBrawlBackpackItemData itemData;

		private Awaiter<DangoBrawlBattleBackpack?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DangoBrawlBattleBackpack> val;
				if (num != 0)
				{
					val = dangoBrawlBattleBackpackPanel.AcquireBag().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DangoBrawlBattleBackpack>, _003CCreateBag_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlBattleBackpack result = val.GetResult();
				if (result != null)
				{
					dangoBrawlBattleBackpackPanel.BagMap[itemData.MyUid] = result;
					result.OnClickItem = dangoBrawlBattleBackpackPanel.OnClickBag;
					result.RefreshOnShow(itemData);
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
	private struct _003CCreateBagItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public DangoBrawlNormalBagItemInfo info;

		private Awaiter<DangoBrawlBattleBackpackItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DangoBrawlBattleBackpackItem> val;
				if (num != 0)
				{
					val = dangoBrawlBattleBackpackPanel.AcquireBagItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DangoBrawlBattleBackpackItem>, _003CCreateBagItem_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlBattleBackpackItem result = val.GetResult();
				if (result != null)
				{
					dangoBrawlBattleBackpackPanel.RegisterBagItem(info.Inst.Uid, info.Inst.ConfigId, result);
					DangoBrawlBackPackItemServerData serverData = new DangoBrawlBackPackItemServerData(info);
					result.RefreshOnShow(new DangoBrawlBackpackItemData(serverData));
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
	private struct _003CCreateBagItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public DangoBrawlBackpackItemData itemData;

		private Awaiter<DangoBrawlBattleBackpackItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DangoBrawlBattleBackpackItem> val;
				if (num != 0)
				{
					val = dangoBrawlBattleBackpackPanel.AcquireBagItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DangoBrawlBattleBackpackItem>, _003CCreateBagItem_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlBattleBackpackItem result = val.GetResult();
				if (result != null)
				{
					dangoBrawlBattleBackpackPanel.RegisterBagItem(itemData.MyUid, itemData.MyConfigId, result);
					result.RefreshOnShow(itemData);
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
	private struct _003CRefreshOnShow_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public List<DangoBrawlBackpackItemData> itemDataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				dangoBrawlBattleBackpackPanel.Init();
				if (itemDataList != null)
				{
					List<UniTask> list = new List<UniTask>();
					List<DangoBrawlBackpackItemData>.Enumerator enumerator = itemDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBackpackItemData current = enumerator.Current;
							if (current.MyTemplateType == EDangoBrawlTemplateType.Bag)
							{
								list.Add(dangoBrawlBattleBackpackPanel.CreateBag(current));
							}
							else
							{
								list.Add(dangoBrawlBattleBackpackPanel.CreateBagItem(current));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshOnShow_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				goto end_IL_000e;
				IL_00e0:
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
	private struct _003CRefreshOnShow_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackPanel _003C_003E4__this;

		public DangoBrawlBackPackServerData serverData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackPanel dangoBrawlBattleBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				dangoBrawlBattleBackpackPanel.Init();
				if (serverData != null)
				{
					List<UniTask> list = new List<UniTask>();
					DangoBrawlNormalBagItemInfo[] myInfoList = serverData.MyInfoList;
					foreach (DangoBrawlNormalBagItemInfo info in myInfoList)
					{
						list.Add(dangoBrawlBattleBackpackPanel.RefreshBackpack(info));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshOnShow_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				goto end_IL_000e;
				IL_00b7:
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

	private readonly Dictionary<int, DangoBrawlBattleBackpack> BagMap = new Dictionary<int, DangoBrawlBattleBackpack>();

	private readonly Dictionary<int, DangoBrawlBattleBackpackItem> BagItemMap = new Dictionary<int, DangoBrawlBattleBackpackItem>();

	private readonly Stack<DangoBrawlBattleBackpack> BagPool = new Stack<DangoBrawlBattleBackpack>();

	private readonly Stack<DangoBrawlBattleBackpackItem> BagItemPool = new Stack<DangoBrawlBattleBackpackItem>();

	private readonly Dictionary<int, List<DangoBrawlBattleBackpackItem>> ItemConfigMap = new Dictionary<int, List<DangoBrawlBattleBackpackItem>>();

	public Action<UUIItem, DangoBrawlBackpackItemData>? OnItemClick;

	private DangoBrawlBattleBackpack? CurSelectBag;

	private DangoBrawlBattleBackpackItem? CurSelectBagItem;

	private readonly Dictionary<int, DangoBrawlBattleBackpackItem.DangoBrawlCdSnapshot> CdSnapshotCache = new Dictionary<int, DangoBrawlBattleBackpackItem.DangoBrawlCdSnapshot>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshOnShow_003Ed__11))]
	public UniTask RefreshOnShow(List<DangoBrawlBackpackItemData>? itemDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshOnShow_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemDataList = itemDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshOnShow_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshOnShow_003Ed__12))]
	public UniTask RefreshOnShow(DangoBrawlBackPackServerData? serverData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshOnShow_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.serverData = serverData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshOnShow_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Init()
	{
		ClearItemSelected();
		foreach (KeyValuePair<int, DangoBrawlBattleBackpack> item in BagMap)
		{
			item.Value.ResetOnInit();
			BagPool.Push(item.Value);
		}
		BagMap.Clear();
		foreach (KeyValuePair<int, DangoBrawlBattleBackpackItem> item2 in BagItemMap)
		{
			item2.Value.ResetOnInit();
			BagItemPool.Push(item2.Value);
		}
		BagItemMap.Clear();
		ItemConfigMap.Clear();
	}

	private UniTask RefreshBackpack(DangoBrawlNormalBagItemInfo info)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlUtil.GetTemplateType(DangoBrawlUtil.GetTemplateId(info.Inst.ConfigId)) == EDangoBrawlTemplateType.Bag)
		{
			return CreateBag(info);
		}
		return CreateBagItem(info);
	}

	[AsyncStateMachine(typeof(_003CCreateBag_003Ed__15))]
	private UniTask CreateBag(DangoBrawlNormalBagItemInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBag_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBag_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBag_003Ed__16))]
	private UniTask CreateBag(DangoBrawlBackpackItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBag_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBag_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAcquireBag_003Ed__17))]
	private UniTask<DangoBrawlBattleBackpack?> AcquireBag()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquireBag_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DangoBrawlBattleBackpack>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquireBag_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagItem_003Ed__18))]
	private UniTask CreateBagItem(DangoBrawlNormalBagItemInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagItem_003Ed__19))]
	private UniTask CreateBagItem(DangoBrawlBackpackItemData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAcquireBagItem_003Ed__20))]
	private UniTask<DangoBrawlBattleBackpackItem?> AcquireBagItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquireBagItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DangoBrawlBattleBackpackItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquireBagItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterBagItem(int uid, int configId, DangoBrawlBattleBackpackItem bagItem)
	{
		BagItemMap[uid] = bagItem;
		if (!ItemConfigMap.TryGetValue(configId, out List<DangoBrawlBattleBackpackItem> value))
		{
			value = new List<DangoBrawlBattleBackpackItem>();
			ItemConfigMap[configId] = value;
		}
		value.Add(bagItem);
		bagItem.OnClickItem = OnClickBagItem;
	}

	public void ShowItemDamageText(int itemUid, int uiDamageConfigId, bool isSelf, int value, bool isCrit, bool isCure)
	{
		UUIItem val = null;
		DangoBrawlBattleBackpack value3;
		if (BagItemMap.TryGetValue(itemUid, out DangoBrawlBattleBackpackItem value2))
		{
			val = value2.GetCenterItem();
		}
		else if (BagMap.TryGetValue(itemUid, out value3))
		{
			val = value3.GetCenterItem();
		}
		if (val != null)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.ShowUiDamageText(uiDamageConfigId, val, isSelf, value, isCrit, isCure);
		}
	}

	public void RegisterTimerHandle()
	{
		foreach (KeyValuePair<int, DangoBrawlBattleBackpackItem> item in BagItemMap)
		{
			item.Value.RegisterFightingTickCallback();
		}
	}

	public void UnRegisterTimerHandle()
	{
		foreach (KeyValuePair<int, DangoBrawlBattleBackpackItem> item in BagItemMap)
		{
			item.Value.UnregisterFightingTickCallback();
		}
		foreach (DangoBrawlBattleBackpackItem item2 in BagItemPool)
		{
			item2.UnregisterFightingTickCallback();
		}
	}

	public void CaptureCdSnapshots()
	{
		CdSnapshotCache.Clear();
		foreach (KeyValuePair<int, DangoBrawlBattleBackpackItem> item in BagItemMap)
		{
			if (item.Value.TryGetCdSnapshot(out var snapshot))
			{
				CdSnapshotCache[item.Key] = snapshot;
			}
		}
	}

	public void RestoreCdSnapshots()
	{
		if (CdSnapshotCache.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, DangoBrawlBattleBackpackItem.DangoBrawlCdSnapshot> item in CdSnapshotCache)
		{
			if (BagItemMap.TryGetValue(item.Key, out DangoBrawlBattleBackpackItem value))
			{
				value.ApplyCdSnapshot(item.Value);
			}
		}
	}

	public void ClearCdSnapshots()
	{
		CdSnapshotCache.Clear();
	}

	public bool OnItemCdUpdate(int itemUid, int nextReadyMs)
	{
		if (!BagItemMap.TryGetValue(itemUid, out DangoBrawlBattleBackpackItem value))
		{
			return false;
		}
		value.RefreshOnCDChange(nextReadyMs);
		return true;
	}

	public bool OnWeaponStop(int itemUid, int stopMs)
	{
		if (!BagItemMap.TryGetValue(itemUid, out DangoBrawlBattleBackpackItem value))
		{
			return false;
		}
		value.OnWeaponStop(stopMs);
		return true;
	}

	public bool OnItemEffectShow(DangoBrawlItemUIEffectData data)
	{
		if (BagItemMap.TryGetValue(data.ItemUId, out DangoBrawlBattleBackpackItem value))
		{
			value.OnItemEffectShow(data);
			return true;
		}
		if (BagMap.TryGetValue(data.ItemUId, out DangoBrawlBattleBackpack value2))
		{
			value2.OnItemEffectShow(data);
			return true;
		}
		return false;
	}

	public void ClearItemSelected()
	{
		CurSelectBag?.SetSelected(selected: false);
		CurSelectBagItem?.SetSelected(selected: false);
		CurSelectBag = null;
		CurSelectBagItem = null;
	}

	private void SelectBag(DangoBrawlBattleBackpack bag)
	{
		if (CurSelectBag != bag)
		{
			ClearItemSelected();
			CurSelectBag = bag;
			bag.SetSelected(selected: true);
		}
	}

	private void SelectBagItem(DangoBrawlBattleBackpackItem bagItem)
	{
		if (CurSelectBagItem != bagItem)
		{
			ClearItemSelected();
			CurSelectBagItem = bagItem;
			bagItem.SetSelected(selected: true);
		}
	}

	private void OnClickBag(DangoBrawlBattleBackpack bag)
	{
		SelectBag(bag);
		DangoBrawlBackpackItemData myItemData = bag.MyItemData;
		if (myItemData != null)
		{
			OnItemClick?.Invoke(bag.GetRootItem(), myItemData);
		}
	}

	private void OnClickBagItem(DangoBrawlBattleBackpackItem bagItem)
	{
		SelectBagItem(bagItem);
		DangoBrawlBackpackItemData myItemData = bagItem.MyItemData;
		if (myItemData != null)
		{
			OnItemClick?.Invoke(bagItem.GetRootItem(), myItemData);
		}
	}
}
