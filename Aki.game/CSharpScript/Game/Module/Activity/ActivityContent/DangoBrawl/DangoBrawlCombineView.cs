using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		BtnClose,
		BackpackItem,
		BackpackTips,
		SecondCombineTitleItem,
		FirstCombineTitleItem
	}

	private enum ECombineSortTier
	{
		Ready,
		NeedsShop,
		NotReady
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemTips_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.ItemTips = new DangoBrawlItemTipsBase();
					CS_0024_003C_003E8__locals9.ItemTips.OnCombineInfoClick = (DangoBrawlItemTipsData data) =>
					{
						CS_0024_003C_003E8__locals9.SwitchCombineFocus(data.ItemId);
					};
					UniTask val = CS_0024_003C_003E8__locals9.ItemTips.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTips_003Ed__30>(ref val2, ref this);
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
				if (CS_0024_003C_003E8__locals9.FocusItemId <= 0)
				{
					CS_0024_003C_003E8__locals9.ItemTips.SetUiActive(visibility: false);
				}
				else
				{
					CS_0024_003C_003E8__locals9.RefreshItemTips(CS_0024_003C_003E8__locals9.FocusItemId);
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
	private struct _003CCreateOutBackpackPreview_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineView _003C_003E4__this;

		public int configId;

		private DangoBrawlOutBackpackItemBase _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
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
				UUIItem item = dangoBrawlCombineView.GetItem(1);
				if (item != null)
				{
					DangoBrawlOutBackpackItemData dangoBrawlOutBackpackItemData = new DangoBrawlOutBackpackItemData(configId);
					DangoBrawlOutBackpackItemBase dangoBrawlOutBackpackItemBase = ((dangoBrawlOutBackpackItemData.MyTemplateType != EDangoBrawlTemplateType.Item) ? ((DangoBrawlOutBackpackItemBase)new DangoBrawlOutBackpackBag()) : ((DangoBrawlOutBackpackItemBase)new DangoBrawlOutBackpackBagItem()));
					_003Cpanel_003E5__2 = dangoBrawlOutBackpackItemBase;
					_003Cpanel_003E5__2.BindExData(dangoBrawlOutBackpackItemData, 136f, Vector2D.Create());
					_003Cpanel_003E5__2.SetCanSelect(canSelect: false);
					_003Cpanel_003E5__2.SetAutoSetPosition(canSetPosition: false);
					UniTask val2 = _003Cpanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateOutBackpackPreview_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00e7;
				}
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				_003Cpanel_003E5__2.RefreshView();
				dangoBrawlCombineView.ApplyPreviewScale(_003Cpanel_003E5__2, configId);
				if (_003Cpanel_003E5__2 is DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem)
				{
					dangoBrawlOutBackpackBagItem.ShowStarsDisplay(isShow: true, showIcon: false);
					dangoBrawlOutBackpackBagItem.ShowBlurGridsDisplay(isShow: true);
				}
				dangoBrawlCombineView.PreviewPanel = _003Cpanel_003E5__2;
				end_IL_000e:;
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
	private struct _003CCreateTitleItems_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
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
						goto IL_012a;
					}
					dangoBrawlCombineView.FirstTitleItem = dangoBrawlCombineView.CreateTitleItem();
					dangoBrawlCombineView.SecondTitleItem = dangoBrawlCombineView.CreateTitleItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlCombineView.FirstTitleItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCombineView.GetItem(4)).GetOwner()),
						dangoBrawlCombineView.SecondTitleItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCombineView.GetItem(3)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitleItems_003Ed__42>(ref val, ref this);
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
				val2 = dangoBrawlCombineView.RefreshTitleItemsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTitleItems_003Ed__42>(ref val, ref this);
					return;
				}
				goto IL_012a;
				IL_012a:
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (dangoBrawlCombineView.OpenParam is DangoBrawlCombineViewOpenData dangoBrawlCombineViewOpenData)
					{
						dangoBrawlCombineView.ActData = ActivityDangoBrawlController.Instance.MyActivityData;
						dangoBrawlCombineView.FocusItemId = dangoBrawlCombineViewOpenData.FocusConfigId;
						dangoBrawlCombineView.AllowCombine = dangoBrawlCombineViewOpenData.AllowCombine;
						dangoBrawlCombineView.FocusUid = dangoBrawlCombineViewOpenData.FocusUid;
						dangoBrawlCombineView.UseActData = dangoBrawlCombineViewOpenData.UseActData;
						dangoBrawlCombineView.ShowIntoSelf = dangoBrawlCombineViewOpenData.ShowIntoSelf;
						dangoBrawlCombineView.ShowSelfIntoOther = dangoBrawlCombineViewOpenData.ShowSelfIntoOther;
						dangoBrawlCombineView.UseIntoSelfTitleQuick = dangoBrawlCombineViewOpenData.UseIntoSelfTitleQuick;
						dangoBrawlCombineView.InitialFocusItemId = dangoBrawlCombineView.FocusItemId;
						dangoBrawlCombineView.SelectedItemId = dangoBrawlCombineView.FocusItemId;
					}
					dangoBrawlCombineView.InitAllTitleDataList();
					List<UniTask> list = new List<UniTask>
					{
						dangoBrawlCombineView.CreateTitleItems(),
						dangoBrawlCombineView.CreateItemTips()
					};
					if (dangoBrawlCombineView.FocusItemId > 0)
					{
						list.Add(dangoBrawlCombineView.CreateOutBackpackPreview(dangoBrawlCombineView.FocusItemId));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003COnListItemClickCombineAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineRowData data;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					(bool toBench, DangoBrawlBagSlotInfo? slot) tuple = DangoBrawlCombineUtil.ComputeComposeTarget(data, dangoBrawlCombineView.ActData?.BagpackData);
					bool item = tuple.toBench;
					DangoBrawlBagSlotInfo item2 = tuple.slot;
					int[] itemUids = Array.ConvertAll(data.SourceItems, (CombineItem x) => x.Uid);
					EDragSourceKind[] sourceKinds = Array.ConvertAll(data.SourceItems, (CombineItem x) => x.Source);
					int mainUid = DangoBrawlCombineUtil.ResolveMainUid(data, dangoBrawlCombineView.ActData?.BagpackData);
					val = ActivityDangoBrawlController.Instance.RequestShopCompose(mainUid, itemUids, sourceKinds, data.ComposeId, data.ResultItemId, item, item2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnListItemClickCombineAsync_003Ed__51>(ref val, ref this);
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
					dangoBrawlCombineView.CloseMe();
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
	private struct _003CRefreshOneTitleItemAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineViewTitleItem titleItem;

		public DangoBrawlCombineViewTitleData titleData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				int num2;
				if (titleItem != null)
				{
					if (titleData != null)
					{
						List<DangoBrawlCombineViewListItemData> rowDataList = titleData.RowDataList;
						if (rowDataList != null)
						{
							num2 = ((rowDataList.Count > 0) ? 1 : 0);
							goto IL_003d;
						}
					}
					num2 = 0;
					goto IL_003d;
				}
				goto end_IL_0007;
				IL_003d:
				bool flag = (byte)num2 != 0;
				titleItem.SetUiActive(flag);
				if (flag)
				{
					UniTask val2 = titleItem.RefreshAsync(titleData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshOneTitleItemAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				}
				goto end_IL_0007;
				IL_00ad:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CRefreshOutBackpackPreviewAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int configId;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f7;
				}
				if (configId > 0)
				{
					DangoBrawlOutBackpackItemData dangoBrawlOutBackpackItemData = new DangoBrawlOutBackpackItemData(configId);
					if (dangoBrawlCombineView.PreviewPanel == null || dangoBrawlCombineView.PreviewPanel.MyItemData?.MyTemplateType != dangoBrawlOutBackpackItemData.MyTemplateType)
					{
						dangoBrawlCombineView.PreviewPanel?.Destroy();
						dangoBrawlCombineView.PreviewPanel = null;
						UniTask val2 = dangoBrawlCombineView.CreateOutBackpackPreview(configId);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshOutBackpackPreviewAsync_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_00f7;
					}
					dangoBrawlCombineView.PreviewPanel.BindExData(dangoBrawlOutBackpackItemData, 136f, Vector2D.Create());
					dangoBrawlCombineView.PreviewPanel.RefreshView();
					dangoBrawlCombineView.ApplyPreviewScale(dangoBrawlCombineView.PreviewPanel, configId);
					if (dangoBrawlCombineView.PreviewPanel is DangoBrawlOutBackpackBagItem dangoBrawlOutBackpackBagItem)
					{
						dangoBrawlOutBackpackBagItem.ShowStarsDisplay(isShow: true, showIcon: false);
						dangoBrawlOutBackpackBagItem.ShowBlurGridsDisplay(isShow: true);
					}
				}
				goto end_IL_000e;
				IL_00f7:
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
	private struct _003CRefreshTitleItemsAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineView dangoBrawlCombineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlCombineView.RefreshOneTitleItemAsync(dangoBrawlCombineView.FirstTitleItem, dangoBrawlCombineView.FirstTitleData),
						dangoBrawlCombineView.RefreshOneTitleItemAsync(dangoBrawlCombineView.SecondTitleItem, dangoBrawlCombineView.SecondTitleData)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTitleItemsAsync_003Ed__44>(ref val2, ref this);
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
				dangoBrawlCombineView.TryFocusGamepadCombinePath();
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

	private ActivityDangoBrawlData? ActData;

	private int FocusItemId;

	private int FocusUid;

	private bool AllowCombine;

	private bool UseActData;

	private bool ShowIntoSelf = true;

	private bool ShowSelfIntoOther = true;

	private bool UseIntoSelfTitleQuick;

	private int InitialFocusItemId;

	private int SelectedItemId;

	private DangoBrawlItemTipsBase? ItemTips;

	private DangoBrawlOutBackpackItemBase? PreviewPanel;

	private DangoBrawlCombineViewTitleItem? FirstTitleItem;

	private DangoBrawlCombineViewTitleItem? SecondTitleItem;

	private DangoBrawlCombineViewTitleData? FirstTitleData;

	private DangoBrawlCombineViewTitleData? SecondTitleData;

	private readonly int FirstTitleLimitLoopNum = 1;

	private readonly int SecondTitleLimitLoopNum = 3;

	private readonly int FirstTitleLimitLoopMaxHeight = 304;

	private readonly int SecondTitleLimitLoopMaxHeight = 720;

	private readonly int TitleItemInterval = 10;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClickClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnClickClose()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CCreateOutBackpackPreview_003Ed__27))]
	private UniTask CreateOutBackpackPreview(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateOutBackpackPreview_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateOutBackpackPreview_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshOutBackpackPreviewAsync_003Ed__28))]
	private UniTask RefreshOutBackpackPreviewAsync(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshOutBackpackPreviewAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshOutBackpackPreviewAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyPreviewScale(DangoBrawlOutBackpackItemBase panel, int configId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(configId);
		float num;
		if (!dangoBrawlItemById.HasValue)
		{
			num = 1f;
		}
		else
		{
			DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
			num = valueOrDefault.IconCombineScale;
		}
		float num2 = num;
		UUIItem? rootItem = panel.GetRootItem();
		if (rootItem != null)
		{
			((USceneComponent)rootItem).SetRelativeScale3D(new FVector(num2, num2, num2));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateItemTips_003Ed__30))]
	private UniTask CreateItemTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTips_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTips_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshItemTips(int itemId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (ItemTips != null)
		{
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(new DangoBrawlItemTipsData
			{
				ItemId = itemId,
				From = EDangoBrawlItemTipsFrom.Fixed,
				ShowCombine = (itemId != FocusItemId && DangoBrawlCombineUtil.HasCombineInfo(itemId)),
				OperationMode = EDangoBrawlTipsOperationMode.None
			}));
		}
	}

	private void SwitchCombineFocus(int itemId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (itemId > 0 && itemId != FocusItemId)
		{
			UiViewSequence?.PlayOrReplaySequenceByName("Switch02");
			FocusItemId = itemId;
			FocusUid = 0;
			SelectedItemId = itemId;
			ShowIntoSelf = true;
			ShowSelfIntoOther = true;
			InitAllTitleDataList();
			UniTaskExtensions.Forget(RefreshTitleItemsAsync());
			RefreshItemTips(itemId);
			UniTaskExtensions.Forget(RefreshOutBackpackPreviewAsync(itemId));
		}
	}

	private void InitAllTitleDataList()
	{
		List<DangoBrawlCombineRowData> list = new List<DangoBrawlCombineRowData>();
		List<DangoBrawlCombineRowData> list2 = new List<DangoBrawlCombineRowData>();
		foreach (DangoBrawlCombineRowData item in BuildAllCombineRows())
		{
			if (item.ResultItemId == FocusItemId)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		list.Sort(CompareCombineRows);
		list2.Sort(CompareCombineRows);
		DangoBrawlCombineViewTitleData firstTitleData = null;
		DangoBrawlCombineViewTitleData secondTitleData = null;
		if (ShowIntoSelf && list.Count > 0)
		{
			bool flag = UseIntoSelfTitleQuick && FocusItemId == InitialFocusItemId;
			firstTitleData = new DangoBrawlCombineViewTitleData
			{
				Title = (flag ? "DangoBrawlGeneral_1015" : "DangoBrawlGeneral_1027"),
				RowDataList = ToListItemDataList(list),
				LoopLimitNum = FirstTitleLimitLoopNum,
				LoopMaxHeight = FirstTitleLimitLoopMaxHeight,
				LoopItemInterval = TitleItemInterval
			};
		}
		if (ShowSelfIntoOther && list2.Count > 0)
		{
			secondTitleData = new DangoBrawlCombineViewTitleData
			{
				Title = "DangoBrawlGeneral_1016",
				RowDataList = ToListItemDataList(list2),
				LoopLimitNum = SecondTitleLimitLoopNum,
				LoopMaxHeight = SecondTitleLimitLoopMaxHeight,
				LoopItemInterval = TitleItemInterval
			};
		}
		FirstTitleData = firstTitleData;
		SecondTitleData = secondTitleData;
	}

	private static int CompareCombineRows(DangoBrawlCombineRowData a, DangoBrawlCombineRowData b)
	{
		int num = a.SortTier.CompareTo(b.SortTier);
		if (num != 0)
		{
			return num;
		}
		num = b.ResultQuality.CompareTo(a.ResultQuality);
		if (num != 0)
		{
			return num;
		}
		return a.ResultItemId.CompareTo(b.ResultItemId);
	}

	private List<DangoBrawlCombineViewListItemData> ToListItemDataList(List<DangoBrawlCombineRowData> rows)
	{
		List<DangoBrawlCombineViewListItemData> list = new List<DangoBrawlCombineViewListItemData>(rows.Count);
		for (int i = 0; i < rows.Count; i++)
		{
			list.Add(new DangoBrawlCombineViewListItemData
			{
				RowData = rows[i],
				AllowCombine = AllowCombine
			});
		}
		return list;
	}

	private List<DangoBrawlCombineRowData> BuildAllCombineRows()
	{
		if (FocusItemId <= 0)
		{
			return new List<DangoBrawlCombineRowData>();
		}
		if (UseActData && ActData != null)
		{
			return BuildCombineRowsWithInventory(FocusItemId, FocusUid, ActData, AllowCombine);
		}
		return BuildCombineRowsConfigOnly(FocusItemId);
	}

	private List<DangoBrawlCombineRowData> BuildCombineRowsWithInventory(int focusConfigId, int focusUid, ActivityDangoBrawlData actData, bool allowCombine)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlCombineRowData> list = new List<DangoBrawlCombineRowData>();
		IReadOnlyList<DangoBrawlItemCompose> dangoBrawlAllCompose = DangoBrawlConfig.Instance.GetDangoBrawlAllCompose();
		if (dangoBrawlAllCompose == null)
		{
			return list;
		}
		List<(int, int, EDragSourceKind)> candidates = CollectCombineCandidates(actData);
		foreach (DangoBrawlItemCompose item in dangoBrawlAllCompose)
		{
			DangoBrawlItemCompose current = item;
			int[] needItemsArray = current.GetNeedItemsArray();
			if (needItemsArray.Length != 0 && (Array.IndexOf(needItemsArray, focusConfigId) >= 0 || current.ResultItemId == focusConfigId))
			{
				DangoBrawlCombineRowData dangoBrawlCombineRowData = BuildCombineRowData(current, needItemsArray, focusUid, candidates, allowCombine);
				dangoBrawlCombineRowData.IsLock = DangoBrawlCombineUtil.IsBlockedByUniqueWeapon(actData, dangoBrawlCombineRowData);
				list.Add(dangoBrawlCombineRowData);
			}
		}
		return list;
	}

	private List<DangoBrawlCombineRowData> BuildCombineRowsConfigOnly(int focusConfigId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlCombineRowData> list = new List<DangoBrawlCombineRowData>();
		IReadOnlyList<DangoBrawlItemCompose> dangoBrawlAllCompose = DangoBrawlConfig.Instance.GetDangoBrawlAllCompose();
		if (dangoBrawlAllCompose == null)
		{
			return list;
		}
		foreach (DangoBrawlItemCompose item2 in dangoBrawlAllCompose)
		{
			DangoBrawlItemCompose current = item2;
			int[] needItemsArray = current.GetNeedItemsArray();
			if (needItemsArray.Length != 0 && (Array.IndexOf(needItemsArray, focusConfigId) >= 0 || current.ResultItemId == focusConfigId))
			{
				CombineItem[] array = new CombineItem[needItemsArray.Length];
				for (int i = 0; i < needItemsArray.Length; i++)
				{
					array[i] = new CombineItem
					{
						Uid = 0,
						Source = EDragSourceKind.Bag
					};
				}
				DangoBrawlCombineRowData item = new DangoBrawlCombineRowData
				{
					ComposeId = current.Id,
					ResultItemId = current.ResultItemId,
					SourceItems = array,
					CanCombine = false,
					SortTier = 2
				};
				Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(current.ResultItemId);
				int resultQuality;
				if (!itemConfigById.HasValue)
				{
					resultQuality = 0;
				}
				else
				{
					DangoBrawlItem valueOrDefault = itemConfigById.GetValueOrDefault();
					resultQuality = valueOrDefault.Quality;
				}
				item.ResultQuality = resultQuality;
				list.Add(item);
			}
		}
		return list;
	}

	private List<(int Uid, int ConfigId, EDragSourceKind Source)> CollectCombineCandidates(ActivityDangoBrawlData actData)
	{
		List<(int, int, EDragSourceKind)> list = new List<(int, int, EDragSourceKind)>();
		if (actData.BagpackData != null)
		{
			foreach (DangoBrawlBackpackItemData item in actData.BagpackData.GetItemList())
			{
				list.Add((item.MyUid, item.MyConfigId, EDragSourceKind.Bag));
			}
		}
		if (actData.BenchData != null)
		{
			foreach (DangoBrawlBenchItemData item2 in actData.BenchData.GetItemList())
			{
				list.Add((item2.MyUid, item2.MyConfigId, EDragSourceKind.Bench));
			}
		}
		DangoBrawlShopServerData shopServerData = actData.ShopServerData;
		object obj;
		if (shopServerData == null)
		{
			obj = null;
		}
		else
		{
			DangoBrawlShopInfo? myShopInfo = shopServerData.MyShopInfo;
			obj = ((myShopInfo != null) ? myShopInfo.Slots : null);
		}
		RepeatedField<DangoBrawlShopSlotInfo> val = (RepeatedField<DangoBrawlShopSlotInfo>)obj;
		if (val != null)
		{
			foreach (DangoBrawlShopSlotInfo item3 in val)
			{
				DangoBrawlBaseItemInfo val2 = ((item3 != null) ? item3.Item : null);
				if (val2 != null && val2.ConfigId > 0)
				{
					list.Add((val2.Uid, val2.ConfigId, EDragSourceKind.Shop));
				}
			}
		}
		return list;
	}

	private DangoBrawlCombineRowData BuildCombineRowData(DangoBrawlItemCompose config, int[] needItems, int focusUid, List<(int Uid, int ConfigId, EDragSourceKind Source)> candidates, bool allowCombine)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		List<CombineItem> list = new List<CombineItem>(needItems.Length);
		bool flag = true;
		bool flag2 = false;
		foreach (int needConfigId in needItems)
		{
			(int, int, EDragSourceKind)? tuple = FindCombineCandidate(needConfigId, focusUid, hashSet, candidates);
			if (!tuple.HasValue)
			{
				flag = false;
				list.Add(new CombineItem
				{
					Uid = 0,
					Source = EDragSourceKind.Bag
				});
				continue;
			}
			hashSet.Add(tuple.Value.Item1);
			list.Add(new CombineItem
			{
				Uid = tuple.Value.Item1,
				Source = tuple.Value.Item3
			});
			if (tuple.Value.Item3 == EDragSourceKind.Shop)
			{
				flag2 = true;
			}
		}
		ECombineSortTier eCombineSortTier = ((!flag) ? ECombineSortTier.NotReady : (flag2 ? ECombineSortTier.NeedsShop : ECombineSortTier.Ready));
		DangoBrawlCombineRowData result = new DangoBrawlCombineRowData
		{
			ComposeId = config.Id,
			ResultItemId = config.ResultItemId,
			SourceItems = list.ToArray(),
			CanCombine = ((eCombineSortTier == ECombineSortTier.Ready) & allowCombine),
			SortTier = (int)eCombineSortTier
		};
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(config.ResultItemId);
		int resultQuality;
		if (!itemConfigById.HasValue)
		{
			resultQuality = 0;
		}
		else
		{
			DangoBrawlItem valueOrDefault = itemConfigById.GetValueOrDefault();
			resultQuality = valueOrDefault.Quality;
		}
		result.ResultQuality = resultQuality;
		return result;
	}

	private (int Uid, int ConfigId, EDragSourceKind Source)? FindCombineCandidate(int needConfigId, int focusUid, HashSet<int> usedUids, List<(int Uid, int ConfigId, EDragSourceKind Source)> candidates)
	{
		if (focusUid > 0)
		{
			foreach (var candidate in candidates)
			{
				if (candidate.ConfigId == needConfigId && candidate.Uid == focusUid && !usedUids.Contains(candidate.Uid))
				{
					return candidate;
				}
			}
		}
		foreach (var candidate2 in candidates)
		{
			if (candidate2.ConfigId == needConfigId && !usedUids.Contains(candidate2.Uid))
			{
				return candidate2;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CCreateTitleItems_003Ed__42))]
	private UniTask CreateTitleItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTitleItems_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTitleItems_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoBrawlCombineViewTitleItem CreateTitleItem()
	{
		return new DangoBrawlCombineViewTitleItem
		{
			OnCombineClick = OnListItemClickCombine,
			OnGridClick = OnGridClickSelectItem,
			IsGridSelected = IsGridSelected
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshTitleItemsAsync_003Ed__44))]
	private UniTask RefreshTitleItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTitleItemsAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTitleItemsAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshOneTitleItemAsync_003Ed__45))]
	private UniTask RefreshOneTitleItemAsync(DangoBrawlCombineViewTitleItem? titleItem, DangoBrawlCombineViewTitleData? titleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshOneTitleItemAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.titleItem = titleItem;
		obj.titleData = titleData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshOneTitleItemAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryFocusGamepadCombinePath()
	{
		if (!IsDestroyOrDestroying && Info.Instance.IsInGamepad())
		{
			UUIItem preferredCombineNavigationItem = GetPreferredCombineNavigationItem();
			if (preferredCombineNavigationItem != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(preferredCombineNavigationItem, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private UUIItem? GetPreferredCombineNavigationItem()
	{
		DangoBrawlCombineViewTitleData firstTitleData = FirstTitleData;
		if (firstTitleData != null)
		{
			List<DangoBrawlCombineViewListItemData> rowDataList = firstTitleData.RowDataList;
			if (rowDataList != null && rowDataList.Count > 0)
			{
				UUIItem val = FirstTitleItem?.GetFirstNavigationItem();
				if (val != null)
				{
					return val;
				}
			}
		}
		firstTitleData = SecondTitleData;
		if (firstTitleData != null)
		{
			List<DangoBrawlCombineViewListItemData> rowDataList = firstTitleData.RowDataList;
			if (rowDataList != null && rowDataList.Count > 0)
			{
				return SecondTitleItem?.GetFirstNavigationItem();
			}
		}
		return null;
	}

	private void RefreshAllGridSelection()
	{
		FirstTitleItem?.RefreshGridSelection();
		SecondTitleItem?.RefreshGridSelection();
	}

	private bool IsGridSelected(int itemId)
	{
		if (itemId > 0)
		{
			return itemId == SelectedItemId;
		}
		return false;
	}

	private void OnListItemClickCombine(DangoBrawlCombineRowData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (AllowCombine && data.CanCombine)
		{
			UniTaskExtensions.Forget(OnListItemClickCombineAsync(data));
		}
	}

	[AsyncStateMachine(typeof(_003COnListItemClickCombineAsync_003Ed__51))]
	private UniTask OnListItemClickCombineAsync(DangoBrawlCombineRowData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnListItemClickCombineAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnListItemClickCombineAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnGridClickSelectItem(int itemId, UUIItem? navigationItem)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (itemId > 0)
		{
			UiViewSequence?.PlayOrReplaySequenceByName("Switch01");
			SelectedItemId = itemId;
			RefreshAllGridSelection();
			RefreshItemTips(itemId);
			UniTaskExtensions.Forget(RefreshOutBackpackPreviewAsync(itemId));
			KeepGamepadFocusInSameGroup(navigationItem);
		}
	}

	private void KeepGamepadFocusInSameGroup(UUIItem? navigationItem)
	{
		if (navigationItem != null && ((UnrealObject)navigationItem).IsValid() && Info.Instance.IsInGamepad())
		{
			UiNavigationNewController.Instance.SetNavigationFocusForViewSameGroup(navigationItem);
		}
	}
}
