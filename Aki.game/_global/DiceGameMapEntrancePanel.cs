using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Mark.Misc;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameMapEntrancePanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent component) : WorldMapExtraUiPanel(panelName, component)
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int RankPanel = 1;

		public const int Title = 2;

		public const int CategoryLayout = 3;

		public const int CategoryTemplate = 4;

		public const int NpcScrollView = 5;

		public const int NpcTemplate = 6;

		public const int RankLayout = 7;

		public const int RankStars = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapEntrancePanel CS_0024_003C_003E8__locals47 = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				UUIVerticalLayout? verticalLayout;
				Func<DiceGameMapCategoryItem> gridProxyCreateFunction;
				AActor owner;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner2;
				UUIHorizontalLayout? horizontalLayout;
				Func<DiceGameMapRankStarItem> gridProxyCreateFunction2;
				AActor owner3;
				UUIItem? originalItem;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals47.SequencePlayer = new UiSequencePlayer(CS_0024_003C_003E8__locals47.RootItem);
					CS_0024_003C_003E8__locals47.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals47.RankPanel = new DiceGameEntryRankPanel();
					CS_0024_003C_003E8__locals47.Tips = new DiceGameMapTipsPanel();
					val3 = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals47.Caption.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals47.RankPanel.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals47.PreloadViewDataAsync()
					});
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val2, ref this);
						return;
					}
					goto IL_00fd;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fd;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01bc:
					val2.GetResult();
					CS_0024_003C_003E8__locals47.AddChild(CS_0024_003C_003E8__locals47.Caption);
					CS_0024_003C_003E8__locals47.AddChild(CS_0024_003C_003E8__locals47.RankPanel);
					CS_0024_003C_003E8__locals47.AddChild(CS_0024_003C_003E8__locals47.MapItems);
					CS_0024_003C_003E8__locals47.AddChild(CS_0024_003C_003E8__locals47.Tips);
					CS_0024_003C_003E8__locals47.MapItems.SetBtnSwitchFunction(CS_0024_003C_003E8__locals47.OpenMapSetting);
					CS_0024_003C_003E8__locals47.Caption.SetCloseCallBack(CS_0024_003C_003E8__locals47.OnClickClose);
					CS_0024_003C_003E8__locals47.Caption.CreateHomeBtn(EUiViewName.WorldMapView);
					CS_0024_003C_003E8__locals47.Tips.CloseRequested = CS_0024_003C_003E8__locals47.DeselectNpc;
					CS_0024_003C_003E8__locals47.Tips.GoRequested = CS_0024_003C_003E8__locals47.GoToNpc;
					verticalLayout = CS_0024_003C_003E8__locals47.GetVerticalLayout(3);
					gridProxyCreateFunction = () => new DiceGameMapCategoryItem();
					owner = ((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(4)).GetOwner();
					CS_0024_003C_003E8__locals47.Categories = new GenericLayout<DiceGameMapCategoryItem, DiceGameMapCategoryData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					loopScrollViewComponent = CS_0024_003C_003E8__locals47.GetLoopScrollViewComponent(5);
					owner2 = ((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(6)).GetOwner();
					CS_0024_003C_003E8__locals47.Npcs = new LoopScrollView<DiceGameMapNpcListItem, DiceGameMapNpcData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), () => new DiceGameMapNpcListItem(CS_0024_003C_003E8__locals47.SelectNpcFromList, (int npcId) => npcId == CS_0024_003C_003E8__locals47.SelectedNpcId));
					horizontalLayout = CS_0024_003C_003E8__locals47.GetHorizontalLayout(7);
					gridProxyCreateFunction2 = () => new DiceGameMapRankStarItem();
					owner3 = ((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(8)).GetOwner();
					CS_0024_003C_003E8__locals47.RankStars = new GenericLayout<DiceGameMapRankStarItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null));
					originalItem = CS_0024_003C_003E8__locals47.MapItems.GetOriginalItem();
					if (originalItem != null)
					{
						originalItem.SetHierarchyIndex(1);
					}
					val = CS_0024_003C_003E8__locals47.Tips.StartAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
						return;
					}
					break;
					IL_00fd:
					val2.GetResult();
					CS_0024_003C_003E8__locals47.MapItems = new CommonMapItemsView();
					val3 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals47.Tips.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceMapTips"), CS_0024_003C_003E8__locals47.RootItem),
						CS_0024_003C_003E8__locals47.MapItems.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DynMapBtn"), CS_0024_003C_003E8__locals47.RootItem)
					});
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val2, ref this);
						return;
					}
					goto IL_01bc;
				}
				if (!val.GetResult())
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameMapEntrancePanel] NPC 提示初始化失败", new ReadOnlySpan<(string, object)>(("ActivityId", (object)CS_0024_003C_003E8__locals47.ActivityId)));
				}
				else
				{
					UUIItem? originalItem2 = CS_0024_003C_003E8__locals47.Tips.GetOriginalItem();
					if (originalItem2 != null)
					{
						originalItem2.SetHierarchyIndex(2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOwnerViewHideSequenceAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapEntrancePanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapEntrancePanel diceGameMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (diceGameMapEntrancePanel.Tips != null)
				{
					val = diceGameMapEntrancePanel.Tips.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOwnerViewHideSequenceAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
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
	private struct _003CPreloadViewDataAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapEntrancePanel _003C_003E4__this;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapEntrancePanel diceGameMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d5;
					}
					val = DiceGameEntryController.RefreshActivityAsync(diceGameMapEntrancePanel.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CPreloadViewDataAsync_003Ed__65>(ref val, ref this);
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
				val = DiceGameEntryController.RefreshNpcListAsync(diceGameMapEntrancePanel.ActivityId).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CPreloadViewDataAsync_003Ed__65>(ref val, ref this);
					return;
				}
				goto IL_00d5;
				IL_00d5:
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
	private struct _003CReloadAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapEntrancePanel _003C_003E4__this;

		public int generation;

		public int requestedNpcId;

		public bool selectDefault;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapEntrancePanel diceGameMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fb;
					}
					val = DiceGameEntryController.RefreshActivityAsync(diceGameMapEntrancePanel.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__66>(ref val, ref this);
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
				if (generation == diceGameMapEntrancePanel.RequestGeneration && !diceGameMapEntrancePanel.IsDestroyOrDestroying)
				{
					val = DiceGameEntryController.RefreshNpcListAsync(diceGameMapEntrancePanel.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_00fb;
				}
				goto end_IL_000e;
				IL_00fb:
				DiceGameViewData result = val.GetResult();
				if (generation == diceGameMapEntrancePanel.RequestGeneration && !diceGameMapEntrancePanel.IsDestroyOrDestroying)
				{
					bool flag = diceGameMapEntrancePanel.SelectedNpcId != 0;
					diceGameMapEntrancePanel.Refresh(result ?? DiceGameModel.Instance.GetViewData(diceGameMapEntrancePanel.ActivityId), flag ? diceGameMapEntrancePanel.SelectedNpcId : requestedNpcId, !flag & selectDefault);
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
	private struct _003CSelectMapMarkAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapEntrancePanel _003C_003E4__this;

		public DiceGameMapNpcData npc;

		public bool focusMap;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapEntrancePanel diceGameMapEntrancePanel = _003C_003E4__this;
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
						goto IL_01f4;
					}
					val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectMapMarkAsync_003Ed__74>(ref val, ref this);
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
				goto IL_01fb;
				IL_01fb:
				if (!diceGameMapEntrancePanel.IsDestroyOrDestroying && generation == diceGameMapEntrancePanel.SelectionGeneration && diceGameMapEntrancePanel.SelectedNpcId == npc.NpcId)
				{
					MarkItem markItem = diceGameMapEntrancePanel.ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetMarkItem(EMarkType.DiceGameNpc, npc.MarkId);
					if (!diceGameMapEntrancePanel.IsShowOrShowing || diceGameMapEntrancePanel.ExtraUiPanelComponent.CurrentPanel != diceGameMapEntrancePanel || markItem == null || markItem.View?.ViewInitialized != true)
					{
						goto IL_0192;
					}
					UUIItem? iconItem = markItem.View.GetIconItem();
					if (iconItem == null || !((UnrealObject)iconItem).IsValid())
					{
						goto IL_0192;
					}
					diceGameMapEntrancePanel.ExtraUiPanelComponent.ClearClickItem();
					diceGameMapEntrancePanel.ExtraUiPanelComponent.SetClickItem(markItem);
					if (focusMap)
					{
						EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
						{
							MarkId = npc.MarkId,
							MarkType = EMarkType.DiceGameNpc,
							Focal = true,
							FocusTween = true
						});
					}
				}
				goto end_IL_000e;
				IL_01f4:
				val.GetResult();
				goto IL_01fb;
				IL_0192:
				val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectMapMarkAsync_003Ed__74>(ref val, ref this);
					return;
				}
				goto IL_01f4;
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

	private const int MarkReadyPollIntervalMs = 16;

	private PopupCaptionItem? Caption;

	private DiceGameEntryRankPanel? RankPanel;

	private GenericLayout<DiceGameMapCategoryItem, DiceGameMapCategoryData>? Categories;

	private LoopScrollView<DiceGameMapNpcListItem, DiceGameMapNpcData>? Npcs;

	private DiceGameMapTipsPanel? Tips;

	private CommonMapItemsView? MapItems;

	private HashSet<int>? AllFogIds;

	private GenericLayout<DiceGameMapRankStarItem, int>? RankStars;

	private UiSequencePlayer? SequencePlayer;

	private List<DiceGameMapNpcData> Rows = new List<DiceGameMapNpcData>();

	private int ActivityId;

	private int SelectedListId;

	private int DisplayedListId = -1;

	private int SelectedNpcId;

	private int RequestGeneration;

	private bool HasAppliedOpenParam;

	private int SelectionGeneration;

	private Nullable PendingChallengeType;

	private int PendingChallengeNpcId;

	private bool PendingResetChallenge;

	private new DiceGameMapEntrancePanelParam? OpenParam => base.OpenParam as DiceGameMapEntrancePanelParam;

	internal int CurrentActivityId => ActivityId;

	internal int CurrentListId => SelectedListId;

	internal int CurrentNpcId => SelectedNpcId;

	internal bool IsTipsVisible => Tips?.IsVisible ?? false;

	internal DiceGameMapTipsPanel? TipsPanel => Tips;

	internal IReadOnlyList<DiceGameMapNpcData> CurrentRows => Rows;

	[AsyncStateMachine(typeof(_003COnOwnerViewHideSequenceAsync_003Ed__37))]
	public override UniTask OnOwnerViewHideSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOwnerViewHideSequenceAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOwnerViewHideSequenceAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnOwnerViewAfterShow()
	{
		DiceGameMapTipsPanel? tips = Tips;
		if (tips != null && tips.IsHideOrHiding)
		{
			Tips.Show();
		}
	}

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
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__40))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		MapItems?.SetScaleSliderActive(active: true);
		MapItems?.SetSwitchButtonActive(active: true);
		if (!HasAppliedOpenParam)
		{
			ApplyOpenParam(OpenParam, reload: false);
		}
	}

	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer?.PlaySequence("Start");
		return UniTask.CompletedTask;
	}

	protected override void OnStart()
	{
		DiceGameModel.Instance.ViewDataChanged += OnViewDataChanged;
		EventSystem.Instance.Add<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapFogFullUpdate);
		EventSystem.Instance.Add<EWorldMapExtraUiPanelName>(EEventName.OnWorldMapExtraUiClose, OnWorldMapExtraUiClosed);
		EventSystem.Instance.Add(EEventName.OnMarkItemUpdateMarkHideInfo, (Action)OnMarkHideInfoUpdated);
		ApplyFullFog();
	}

	protected override void OnBeforeDestroy()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnViewDataChanged;
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapFogFullUpdate);
		EventSystem.Instance.Remove<EWorldMapExtraUiPanelName>(EEventName.OnWorldMapExtraUiClose, OnWorldMapExtraUiClosed);
		EventSystem.Instance.Remove(EEventName.OnMarkItemUpdateMarkHideInfo, (Action)OnMarkHideInfoUpdated);
		Tips = null;
		MapItems = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RequestGeneration++;
		SelectionGeneration++;
		Categories?.ClearChildren();
		RankStars?.ClearChildren();
		Npcs?.ClearGridProxies();
	}

	public override void OnHandleShowParam(object? param = null)
	{
		base.OpenParam = param as DiceGameMapEntrancePanelParam;
		ApplyOpenParam(OpenParam, reload: true);
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem clickedItem)
	{
		ClickMarkItemRetData.IsExtraUiLogic = true;
		ClickMarkItemRetData.IsNeedSelected = true;
		CloseMarkMenu();
		DiceGameMapNpcData diceGameMapNpcData = FindByNpcId(SelectedNpcId);
		if (diceGameMapNpcData != null && diceGameMapNpcData.MarkId == clickedItem.MarkId)
		{
			return ClickMarkItemRetData;
		}
		DiceGameMapNpcData diceGameMapNpcData2 = FindByMarkId(clickedItem.MarkId);
		if (diceGameMapNpcData2 != null)
		{
			SelectNpc(diceGameMapNpcData2.NpcId, focusMap: false, fromMark: true);
		}
		return ClickMarkItemRetData;
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		DeselectNpc();
		return true;
	}

	public override bool OnPointerDrag(Vector2D delta)
	{
		if (IsMapSettingOpen())
		{
			return false;
		}
		if (SelectedNpcId != 0)
		{
			DeselectNpc();
		}
		return false;
	}

	public override bool GetIsClickOnlyCloseSecondaryUi()
	{
		return IsMapSettingOpen();
	}

	private void CloseMarkMenu()
	{
		WorldMapSecondaryUiComponent worldMapSecondaryUiComponent = ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent;
		if (worldMapSecondaryUiComponent != null && worldMapSecondaryUiComponent.CheckSecondaryUiIsOpen(ESecondaryPanel.MarkMenuPanel))
		{
			worldMapSecondaryUiComponent.CloseUi(() =>
			{
			}, playSequence: false);
		}
	}

	private bool IsMapSettingOpen()
	{
		return ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent.CheckSecondaryUiIsOpen(ESecondaryPanel.MapMarkTogglePanel) ?? false;
	}

	public override bool OnClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		List<MarkItem> list = new List<MarkItem>();
		foreach (MarkItem clickedItem in clickedItems)
		{
			if (clickedItem.MarkType == EMarkType.DiceGameNpc)
			{
				list.Add(clickedItem);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		if (list.Count == 1)
		{
			return ExtraUiPanelComponent.ClickSingleMark(list[0]);
		}
		WorldMapUiEntity worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
		if (worldMapUiComponent == null)
		{
			return false;
		}
		worldMapUiComponent.SecondaryUiComponent.ShowMarkMenu(ParentUiItem, list);
		return true;
	}

	public override EMarkType[] GetExtraMarkTypes()
	{
		return new EMarkType[1] { EMarkType.DiceGameNpc };
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return MapItems?.GetScaleSlider();
	}

	public override float GetDefaultMapScale()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapParam = GetMapParam();
		int num;
		if (!mapParam.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameNpcParam valueOrDefault = mapParam.GetValueOrDefault();
			num = valueOrDefault.BigMapDefaultScale;
		}
		return num;
	}

	public override float GetMaxMapScale()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapParam = GetMapParam();
		int num;
		if (!mapParam.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameNpcParam valueOrDefault = mapParam.GetValueOrDefault();
			num = valueOrDefault.BigMapMaxScale;
		}
		return num;
	}

	public override float GetMinMapScale()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapParam = GetMapParam();
		int num;
		if (!mapParam.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameNpcParam valueOrDefault = mapParam.GetValueOrDefault();
			num = valueOrDefault.BigMapMinScale;
		}
		return num;
	}

	public override IEnumerable<string>? GetTileRange()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapParam = GetMapParam();
		if (mapParam.HasValue)
		{
			DiceGameNpcParam value = mapParam.Value;
			if (value.TileRangeLength != 0)
			{
				List<string> list = new List<string>();
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = mapParam.Value;
					if (num2 >= value.TileRangeLength)
					{
						break;
					}
					value = mapParam.Value;
					list.Add(value.TileRange(num));
					num++;
				}
				return list;
			}
		}
		return null;
	}

	public override void SetOpenParam(object? openParam)
	{
		base.OpenParam = openParam as DiceGameMapEntrancePanelParam;
		ActivityId = OpenParam?.ActivityId ?? 0;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (!IsDestroyOrDestroying)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null && rootItem.IsUIActiveInHierarchy() && configParams != null && configParams.Length == 2 && !(configParams[0] != "DiceGameNpcList") && int.TryParse(configParams[1], out var result) && result >= 1)
			{
				LoopScrollView<DiceGameMapNpcListItem, DiceGameMapNpcData>? npcs = Npcs;
				if (npcs != null && npcs.DataInited)
				{
					int gridIndex = result - 1;
					DiceGameMapNpcData diceGameMapNpcData = Npcs.TryGetCachedData(gridIndex);
					if (diceGameMapNpcData == null || diceGameMapNpcData.ListId != SelectedListId)
					{
						return null;
					}
					Npcs.ScrollToGridIndex(gridIndex, playGridAnim: false);
					UUIItem val = Npcs.UnsafeGetGridProxy(gridIndex)?.GetRootItem();
					if (val == null || !val.IsUIActiveInHierarchy())
					{
						return null;
					}
					return new UUIItem[2] { val, val };
				}
			}
		}
		return null;
	}

	internal void SelectNpcForAutomation(int npcId)
	{
		SelectNpc(npcId, focusMap: true, fromMark: true);
	}

	internal void SelectCategoryForAutomation(int listId)
	{
		SelectCategory(listId, selectFirst: true);
	}

	internal void DeselectForAutomation()
	{
		DeselectNpc();
	}

	private void ApplyOpenParam(DiceGameMapEntrancePanelParam? param, bool reload)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		HasAppliedOpenParam = true;
		DisplayedListId = -1;
		ActivityId = param?.ActivityId ?? ActivityId;
		DiceGameEntryController.CheckActivityId(ActivityId, "DiceGameMapEntrancePanel");
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		if (activityData != null)
		{
			Caption?.SetTitleLocalText(activityData.GetTitleTextId());
		}
		int num = param?.NpcId ?? 0;
		bool flag = num != 0 || (param?.Source ?? EDiceGameMapOpenSource.WorldMap) != EDiceGameMapOpenSource.Main;
		PendingChallengeType = param?.ChallengeType;
		PendingChallengeNpcId = num;
		PendingResetChallenge = true;
		if (!flag && SelectedNpcId != 0)
		{
			DeselectNpc();
		}
		Refresh(DiceGameModel.Instance.GetViewData(ActivityId), num, flag);
		if (reload)
		{
			UniTaskExtensions.Forget(ReloadAsync(++RequestGeneration, num, flag));
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadViewDataAsync_003Ed__65))]
	private UniTask PreloadViewDataAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadViewDataAsync_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadViewDataAsync_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReloadAsync_003Ed__66))]
	private UniTask ReloadAsync(int generation, int requestedNpcId, bool selectDefault)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadAsync_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.requestedNpcId = requestedNpcId;
		obj.selectDefault = selectDefault;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadAsync_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnViewDataChanged(int activityId)
	{
		if (activityId == ActivityId && !IsDestroyOrDestroying)
		{
			Refresh(DiceGameModel.Instance.GetViewData(activityId), SelectedNpcId, focusSelection: false);
		}
	}

	private void Refresh(DiceGameViewData? data, int requestedNpcId, bool focusSelection)
	{
		Rows = new List<DiceGameMapNpcData>(DiceGameModel.Instance.GetMapNpcList(ActivityId));
		RefreshRank((data?.RankInfo?.RankLevel).GetValueOrDefault());
		if (requestedNpcId == 0 && !focusSelection)
		{
			if (!HasVisibleRow(SelectedListId))
			{
				SelectedListId = GetFirstListId();
			}
			RefreshCategories();
			RefreshNpcList();
			Tips?.HidePanel();
			return;
		}
		DiceGameMapNpcData defaultMapNpc = DiceGameModel.Instance.GetDefaultMapNpc(ActivityId, requestedNpcId);
		SelectedListId = defaultMapNpc?.ListId ?? GetFirstListId();
		RefreshCategories();
		if (defaultMapNpc == null)
		{
			RefreshNpcList();
			Tips?.HidePanel();
		}
		else
		{
			SelectNpc(defaultMapNpc.NpcId, focusSelection, fromMark: false);
		}
	}

	private void RefreshRank(int rankLevel)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		RankPanel?.Refresh(ActivityId, rankLevel, useSmallIcon: false, showStars: false, showRankEffect: true);
		Nullable rankConfig = DiceGameEntryController.GetRankConfig(ActivityId, rankLevel);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		object obj;
		if (!rankConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameRank valueOrDefault = rankConfig.GetValueOrDefault();
			obj = valueOrDefault.RankName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		List<int> list = new List<int>(rankLevel);
		for (int i = 0; i < rankLevel; i++)
		{
			list.Add(i);
		}
		RankStars?.RefreshByData(list);
	}

	private void SelectCategory(int listId, bool selectFirst)
	{
		if (listId == SelectedListId && SelectedNpcId != 0)
		{
			RefreshCategories();
			return;
		}
		SelectedListId = listId;
		RefreshCategories();
		RefreshNpcList();
		if (!selectFirst)
		{
			return;
		}
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.ListId == listId && row.IsListVisible)
			{
				SelectNpc(row.NpcId, focusMap: true, fromMark: false);
				return;
			}
		}
		SelectionGeneration++;
		SelectedNpcId = 0;
		Tips?.HidePanel();
		RefreshNpcList();
	}

	private void SelectNpc(int npcId, bool focusMap, bool fromMark)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMapNpcData diceGameMapNpcData = FindByNpcId(npcId);
		if (diceGameMapNpcData != null)
		{
			bool flag = SelectedNpcId != npcId;
			SelectedNpcId = npcId;
			SelectedListId = diceGameMapNpcData.ListId;
			DiceGameModel.Instance.MarkNpcRead(ActivityId, npcId);
			RefreshCategories();
			RefreshNpcList();
			bool pendingResetChallenge = PendingResetChallenge;
			if (diceGameMapNpcData.Snapshot != null)
			{
				PendingResetChallenge = false;
			}
			Tips?.ShowNpc(diceGameMapNpcData, ConsumePendingChallengeType(diceGameMapNpcData), pendingResetChallenge);
			if (fromMark)
			{
				SelectionGeneration++;
			}
			else if ((flag | focusMap) && diceGameMapNpcData.MarkId > 0)
			{
				UniTaskExtensions.Forget(SelectMapMarkAsync(diceGameMapNpcData, focusMap, ++SelectionGeneration));
			}
		}
	}

	private void SelectNpcFromList(int npcId)
	{
		if (npcId == SelectedNpcId)
		{
			RefreshNpcList();
		}
		else
		{
			SelectNpc(npcId, focusMap: true, fromMark: false);
		}
	}

	private Nullable ConsumePendingChallengeType(DiceGameMapNpcData npc)
	{
		if (!PendingChallengeType.HasValue)
		{
			return null;
		}
		if (npc.NpcId != PendingChallengeNpcId)
		{
			PendingChallengeType = null;
			return null;
		}
		Nullable pendingChallengeType = PendingChallengeType;
		if (npc.Snapshot != null)
		{
			PendingChallengeType = null;
		}
		return pendingChallengeType;
	}

	[AsyncStateMachine(typeof(_003CSelectMapMarkAsync_003Ed__74))]
	private UniTask SelectMapMarkAsync(DiceGameMapNpcData npc, bool focusMap, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectMapMarkAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.npc = npc;
		obj.focusMap = focusMap;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectMapMarkAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GoToNpc(DiceGameMapNpcData npc)
	{
		if (npc.MarkId <= 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameMapEntrancePanel] 前往失败，NPC没有地图标记", new ReadOnlySpan<(string, object)>(("NpcId", (object)npc.NpcId)));
			return;
		}
		MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
		{
			MarkId = npc.MarkId,
			MarkType = EMarkType.DiceGameNpc,
			Track = true
		});
		BaseMap baseMap = ExtraUiPanelComponent.WorldMapUiComponent?.Map;
		MarkItem markItem = baseMap?.GetMarkItem(EMarkType.DiceGameNpc, npc.MarkId);
		int? num = ((baseMap != null && markItem != null) ? MarkUiUtils.FindNearbyValidGotoMarkByPosition(baseMap, markItem.WorldPosition) : ((int?)null));
		if (num.HasValue)
		{
			WorldMapController.Instance.TryTeleport(num.Value, () =>
			{
				UiManager.Instance.ResetToBattleView();
			});
			return;
		}
		UiManager.Instance.ResetToBattleView((bool success) =>
		{
			if (success)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("FunctionMap_Content_12");
			}
		});
	}

	private void OnMarkHideInfoUpdated()
	{
		Tips?.RefreshOccupation();
	}

	private void DeselectNpc()
	{
		RequestGeneration++;
		SelectionGeneration++;
		SelectedNpcId = 0;
		PendingChallengeType = null;
		PendingResetChallenge = false;
		Tips?.HidePanel();
		ExtraUiPanelComponent.ClearClickItem();
		RefreshNpcList();
	}

	private void OnClickClose()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		EDiceGameMapOpenSource eDiceGameMapOpenSource = OpenParam?.Source ?? EDiceGameMapOpenSource.WorldMap;
		if (eDiceGameMapOpenSource == EDiceGameMapOpenSource.WorldMap)
		{
			CloseMe();
			return;
		}
		UiManager.Instance.CloseView(EUiViewName.WorldMapView);
		if (eDiceGameMapOpenSource == EDiceGameMapOpenSource.InstanceSettlement)
		{
			UniTaskExtensions.Forget<bool>(DiceGameMatchController.Instance.LeaveSettlementAsync(DiceGameSettlementDestination.World));
		}
	}

	private void OnMapFogFullUpdate(IReadOnlyDictionary<int, bool> openAreaIds)
	{
		ApplyFullFog();
	}

	private void OnWorldMapExtraUiClosed(EWorldMapExtraUiPanelName panelName)
	{
		if (panelName != PanelName && !IsDestroyOrDestroying)
		{
			ApplyFullFog();
		}
	}

	private void ApplyFullFog()
	{
		MapTileMgr mapTileMgr = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.MapTileMgr;
		if (mapTileMgr != null)
		{
			if (AllFogIds == null || AllFogIds.Count == 0)
			{
				AllFogIds = DiceGameMapUtil.LoadAllFogIds();
			}
			if (AllFogIds.Count == 0)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameMapEntrancePanel] 迷雾全开失败：迷雾Id集合为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)ActivityId)));
				return;
			}
			mapTileMgr.OpenFogSet = new HashSet<int>(AllFogIds);
			mapTileMgr.UpdateOpenArea();
		}
	}

	private void OpenMapSetting()
	{
		ExtraUiPanelComponent.WorldMapUiComponent?.SecondaryUiComponent.ShowMapMarkTogglePanel(ParentUiItem, new List<IMapMarkToggleItemData>());
	}

	private void RefreshCategories()
	{
		List<DiceGameMapCategoryData> list = new List<DiceGameMapCategoryData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.IsListVisible && hashSet.Add(row.ListId))
			{
				list.Add(new DiceGameMapCategoryData(row.ListId, row.ListId == SelectedListId, GetCategoryState(row.ListId), () =>
				{
					SelectCategory(row.ListId, selectFirst: true);
				}, HasUnreadNpc(row.ListId)));
			}
		}
		Categories?.RefreshByData(list);
	}

	private void RefreshNpcList()
	{
		if (Npcs == null)
		{
			return;
		}
		List<DiceGameMapNpcData> list = new List<DiceGameMapNpcData>();
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.ListId == SelectedListId && row.IsListVisible)
			{
				list.Add(row);
			}
		}
		bool playGridAnim = DisplayedListId != SelectedListId;
		DisplayedListId = SelectedListId;
		Npcs.RefreshByData(list, keepContentPosition: false, null, playGridAnim);
		int num = list.FindIndex((DiceGameMapNpcData row) => row.NpcId == SelectedNpcId);
		if (num < 0)
		{
			Npcs.DeselectCurrentGridProxy();
			return;
		}
		Npcs.SelectGridProxy(num);
		if (!Npcs.IsGridDisplaying(num))
		{
			Npcs.ScrollToGridIndex(num, playGridAnim: false);
		}
	}

	private bool HasUnreadNpc(int listId)
	{
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.ListId == listId && row.IsListVisible && row.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	private EDiceGameMapNpcState GetCategoryState(int listId)
	{
		bool flag = false;
		bool flag2 = true;
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.ListId == listId && row.IsListVisible)
			{
				flag |= row.State != EDiceGameMapNpcState.Locked;
				flag2 &= row.State == EDiceGameMapNpcState.Completed;
			}
		}
		if (flag2)
		{
			return EDiceGameMapNpcState.Completed;
		}
		if (!flag)
		{
			return EDiceGameMapNpcState.Locked;
		}
		return EDiceGameMapNpcState.Available;
	}

	private DiceGameMapNpcData? FindByNpcId(int npcId)
	{
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.NpcId == npcId)
			{
				return row;
			}
		}
		return null;
	}

	private DiceGameMapNpcData? FindByMarkId(int markId)
	{
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.MarkId == markId)
			{
				return row;
			}
		}
		return null;
	}

	private int GetFirstListId()
	{
		return FindFirstListVisible()?.ListId ?? 0;
	}

	private bool HasVisibleRow(int listId)
	{
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.ListId == listId && row.IsListVisible)
			{
				return true;
			}
		}
		return false;
	}

	private DiceGameMapNpcData? FindFirstListVisible()
	{
		foreach (DiceGameMapNpcData row in Rows)
		{
			if (row.IsListVisible)
			{
				return row;
			}
		}
		return null;
	}

	private Nullable GetMapParam()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DiceGameNpcParam> npcParams = DiceGameConfig.Instance.GetNpcParams();
		int mapId = DiceGameMapUtil.GetMapId(FindByNpcId(SelectedNpcId) ?? FindFirstListVisible(), npcParams);
		foreach (DiceGameNpcParam item in npcParams)
		{
			DiceGameNpcParam current = item;
			if (current.MapId == mapId)
			{
				return current;
			}
		}
		return null;
	}
}
