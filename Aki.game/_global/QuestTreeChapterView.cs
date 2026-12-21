using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Chronicle;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeChapterView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int ItemScaleBar = 1;

		public const int BtnIncrease = 2;

		public const int BtnReduce = 3;

		public const int SliderScale = 4;

		public const int ScrollQuests = 5;

		public const int LayoutContent = 6;

		public const int ItemNode = 7;

		public const int TextureRegionIcon = 8;

		public const int TextChapterTitle = 9;

		public const int TextChapterName = 10;

		public const int TextureBg = 11;

		public const int ItemStartNode = 12;

		public const int BtnPick = 13;

		public const int BtnLocate = 14;

		public const int Draggable = 15;

		public const int ScrollBar = 16;

		public const int ItemBlurOverride = 17;

		public const int ItemChangeRegion = 18;

		public const int BtnSideQuests = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeZoneAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterView _003C_003E4__this;

		public ChronicleZoneData zoneData;

		private QuestTreeNodeData _003CfirstNode_003E5__2;

		private QuestTreeChapterData _003CchapterData_003E5__3;

		private ChronicleZoneData _003CdestinationZone_003E5__4;

		private bool _003CshowUnavailableTips_003E5__5;

		private QuestTreeChapterViewModel _003CviewModel_003E5__6;

		private bool _003CisChapterChanged_003E5__7;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterView questTreeChapterView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0092;
				}
				_003CfirstNode_003E5__2 = questTreeChapterView.GetFirstNodeInZone(zoneData);
				_003CchapterData_003E5__3 = ((_003CfirstNode_003E5__2 == null) ? null : QuestTreeModel.Instance.GetChapterDataById(_003CfirstNode_003E5__2.ChapterId));
				if (!questTreeChapterView.IsChangingZone && _003CchapterData_003E5__3 != null && (zoneData.ZoneId != 102 || ChronicleModel.Instance.HasServerData))
				{
					questTreeChapterView.IsChangingZone = true;
					UiLayer.Instance.SetShowMaskLayer("QuestTreeChangeZone", show: true);
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				try
				{
					Awaiter<bool> val2;
					Awaiter val;
					UniTask val3;
					switch (num)
					{
					default:
						QuestTreeController.Instance.CloseNodeDetailView();
						questTreeChapterView.ResetNodeSelection();
						val2 = UiManager.Instance.CloseViewAsync(EUiViewName.ChronicleChangeZoneView).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeZoneAsync_003Ed__70>(ref val2, ref this);
							return;
						}
						goto IL_0114;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0114;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_025f;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02e9;
						}
						IL_025f:
						val.GetResult();
						if (!questTreeChapterView.IsDestroyOrDestroying)
						{
							goto IL_0273;
						}
						goto end_IL_0092;
						IL_0114:
						val2.GetResult();
						if (!questTreeChapterView.IsDestroyOrDestroying)
						{
							_003CdestinationZone_003E5__4 = zoneData;
							_003CshowUnavailableTips_003E5__5 = false;
							if (zoneData.ZoneId == 102 && !ChronicleModel.Instance.IsZoneUnlocked(zoneData.ZoneId))
							{
								_003CdestinationZone_003E5__4 = ChronicleModel.Instance.GetZoneData(101);
								_003CshowUnavailableTips_003E5__5 = true;
							}
							_003CviewModel_003E5__6 = QuestTreeModel.Instance.ViewModelChapter;
							_003CisChapterChanged_003E5__7 = questTreeChapterView.Data.Id != _003CchapterData_003E5__3.Id;
							if (_003CisChapterChanged_003E5__7 || !NoLinq.SequenceEqual<QuestTreeNodeData>((IEnumerable<QuestTreeNodeData>)questTreeChapterView.MainNodes, (IEnumerable<QuestTreeNodeData>)_003CchapterData_003E5__3.GetMainNodeList()))
							{
								val3 = _003CviewModel_003E5__6.RefreshViewByData(_003CchapterData_003E5__3, _003CisChapterChanged_003E5__7, _003CisChapterChanged_003E5__7 ? new int?(_003CdestinationZone_003E5__4.ZoneId) : ((int?)null));
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeZoneAsync_003Ed__70>(ref val, ref this);
									return;
								}
								goto IL_025f;
							}
							goto IL_0273;
						}
						goto end_IL_0092;
						IL_02e9:
						val.GetResult();
						if (!questTreeChapterView.IsDestroyOrDestroying)
						{
							QuestTreeNodeData questTreeNodeData = ((_003CdestinationZone_003E5__4.ZoneId == 102) ? _003CfirstNode_003E5__2 : questTreeChapterView.GetLastVisibleMainNodeInZone(_003CdestinationZone_003E5__4));
							if (questTreeNodeData != null && questTreeChapterView.GetMainNodeUiItem(questTreeNodeData) != null)
							{
								_003CviewModel_003E5__6.LocateToNode(questTreeNodeData);
								_003CviewModel_003E5__6.LastSelectedDataCache = questTreeNodeData;
							}
							break;
						}
						goto end_IL_0092;
						IL_0273:
						if (_003CisChapterChanged_003E5__7)
						{
							break;
						}
						questTreeChapterView.TickLayoutMargin(0f);
						val3 = questTreeChapterView.ScrollQuests.WaitLateUpdate();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeZoneAsync_003Ed__70>(ref val, ref this);
							return;
						}
						goto IL_02e9;
					}
					questTreeChapterView.RefreshRegionByScrollPosition();
					if (_003CshowUnavailableTips_003E5__5)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("Sheriff_CommonAccess");
					}
					_003CdestinationZone_003E5__4 = null;
					_003CviewModel_003E5__6 = null;
					end_IL_0092:;
				}
				finally
				{
					if (num < 0)
					{
						questTreeChapterView.IsChangingZone = false;
						UiLayer.Instance.SetShowMaskLayer("QuestTreeChangeZone", show: false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfirstNode_003E5__2 = null;
				_003CchapterData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfirstNode_003E5__2 = null;
			_003CchapterData_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterView _003C_003E4__this;

		private QuestTreeChapterData _003CchapterData_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterView CS_0024_003C_003E8__locals52 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0342;
				}
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = CS_0024_003C_003E8__locals52.GetScrollViewWithScrollbar(5);
				CS_0024_003C_003E8__locals52.InitialContentOffset = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent().GetUIItem().GetAnchorOffset();
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(true);
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(true);
				int chapterId = (CS_0024_003C_003E8__locals52.OpenParam as QuestTreeChapterViewParam).ChapterId;
				_003CchapterData_003E5__2 = QuestTreeModel.Instance?.GetChapterDataById(chapterId);
				UniTask val2;
				if (_003CchapterData_003E5__2 != null)
				{
					CS_0024_003C_003E8__locals52.Data = _003CchapterData_003E5__2;
					CS_0024_003C_003E8__locals52.ZoneDataList = ChronicleModel.Instance.GetZoneDataList();
					_003Cpromises_003E5__3 = new List<UniTask>();
					CS_0024_003C_003E8__locals52.Factory = QuestTreeNodeItemFactory.Instance;
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = CS_0024_003C_003E8__locals52.GetScrollViewWithScrollbar(5);
					Func<QuestTreeNodeItemBase<QuestTreeNodeData>> gridProxyCreateFunction = () => CS_0024_003C_003E8__locals52.Factory.CreateLogicalNodeItem<QuestTreeNodeData>(EQuestTreeNodeType.Picture);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals52.GetItem(7)).GetOwner();
					CS_0024_003C_003E8__locals52.ScrollQuests = new GenericScrollViewNew<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData>(scrollViewWithScrollbar2, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
					CS_0024_003C_003E8__locals52.MainNodes = _003CchapterData_003E5__2.GetMainNodeList();
					val2 = CS_0024_003C_003E8__locals52.ScrollQuests.RefreshByDataAsync(CS_0024_003C_003E8__locals52.MainNodes, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0159;
				}
				goto end_IL_000e;
				IL_0159:
				val.GetResult();
				CS_0024_003C_003E8__locals52.Caption = new PopupCaptionItem();
				CS_0024_003C_003E8__locals52.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals52.CloseMe();
				});
				CS_0024_003C_003E8__locals52.Caption.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(404);
				});
				_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals52.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals52.GetItem(0)).GetOwner()));
				CS_0024_003C_003E8__locals52.StartNode = new QuestTreeChapterStartNodeItem(_003CchapterData_003E5__2);
				_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals52.StartNode.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals52.GetItem(12)).GetOwner()));
				List<UniTask> list = _003Cpromises_003E5__3;
				QuestTreeChapter value = CS_0024_003C_003E8__locals52.Data.Config.Value;
				list.Add(CS_0024_003C_003E8__locals52.SetTextureAsync(value.RegionImage, CS_0024_003C_003E8__locals52.GetTexture(8)));
				CS_0024_003C_003E8__locals52.CollectBtn = new QuestTreeCollectBtnItem(_003CchapterData_003E5__2);
				_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals52.CollectBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals52.GetItem(13)).GetOwner()));
				CS_0024_003C_003E8__locals52.ChangeRegionItem = new QuestTreeChangeRegionItem
				{
					OnClick = CS_0024_003C_003E8__locals52.OnClickChangeRegion
				};
				_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals52.ChangeRegionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals52.GetItem(18)).GetOwner()));
				List<UniTask> list2 = _003Cpromises_003E5__3;
				value = CS_0024_003C_003E8__locals52.Data.Config.Value;
				list2.Add(CS_0024_003C_003E8__locals52.SetTextureAsync(value.InnerBackgroundImage, CS_0024_003C_003E8__locals52.GetTexture(11)));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
					return;
				}
				goto IL_0342;
				IL_0342:
				val.GetResult();
				FMargin padding = CS_0024_003C_003E8__locals52.GetHorizontalLayout(6).GetPadding();
				CS_0024_003C_003E8__locals52.LayoutMargin = new FMargin(padding.Left, padding.Top, padding.Right, padding.Bottom);
				CS_0024_003C_003E8__locals52.OriginalLeftPadding = padding.Left;
				CS_0024_003C_003E8__locals52.OriginalRightPadding = padding.Right;
				CS_0024_003C_003E8__locals52.TickLayoutMargin(0f);
				CS_0024_003C_003E8__locals52.RefreshRegionForChapter();
				CS_0024_003C_003E8__locals52.LongPressIncrease = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(CS_0024_003C_003E8__locals52.GetButton(2)), LongPressButtonItem.ELongPressConfigId.LongPressOne, CS_0024_003C_003E8__locals52.OnPressIncrease);
				CS_0024_003C_003E8__locals52.LongPressReduce = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(CS_0024_003C_003E8__locals52.GetButton(3)), LongPressButtonItem.ELongPressConfigId.LongPressOne, CS_0024_003C_003E8__locals52.OnPressReduce);
				CS_0024_003C_003E8__locals52.LongPressIncrease.ShouldPlayLongPressSound = true;
				CS_0024_003C_003E8__locals52.LongPressReduce.ShouldPlayLongPressSound = true;
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = CS_0024_003C_003E8__locals52.GetText(10);
				value = _003CchapterData_003E5__2.Config.Value;
				instance.SetLocalTextNew(text, value.Name);
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = CS_0024_003C_003E8__locals52.GetText(9);
				value = _003CchapterData_003E5__2.Config.Value;
				instance2.SetLocalTextNew(text2, value.TitleText);
				CS_0024_003C_003E8__locals52.GetItem(7).SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchapterData_003E5__2 = null;
				_003Cpromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchapterData_003E5__2 = null;
			_003Cpromises_003E5__3 = null;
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
	private struct _003CRefreshByData_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterView _003C_003E4__this;

		public int? entryZoneId;

		public QuestTreeChapterData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterView questTreeChapterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questTreeChapterView.ResetNodeSelection();
					if (entryZoneId.HasValue)
					{
						questTreeChapterView.RestoreInitialScale();
						questTreeChapterView.TickLayoutMargin(0f);
						((UUIScrollViewComponent)questTreeChapterView.GetScrollView()).GetContent().GetUIItem().SetAnchorOffset(questTreeChapterView.InitialContentOffset);
					}
					QuestTreeModel.Instance.ViewModelChapter.NodeHeightDeltaMap.Clear();
					questTreeChapterView.Data = data;
					QuestTreeChapterViewParam questTreeChapterViewParam = (QuestTreeChapterViewParam)questTreeChapterView.OpenParam;
					questTreeChapterViewParam.ChapterId = data.Id;
					questTreeChapterViewParam.NodeId = ((!entryZoneId.HasValue) ? ((int?)null) : ChronicleModel.Instance.GetChapterDisplayData(entryZoneId.Value).Node?.Id);
					if (entryZoneId.HasValue && questTreeChapterViewParam.ChronicleZoneId.HasValue)
					{
						questTreeChapterViewParam.ChronicleZoneId = entryZoneId;
					}
					List<UniTask> list = new List<UniTask>();
					questTreeChapterView.MainNodes = data.GetMainNodeList();
					list.Add(questTreeChapterView.ScrollQuests.RefreshByDataAsync(questTreeChapterView.MainNodes, playGridAnim: true));
					list.Add(questTreeChapterView.StartNode.RefreshByData(data));
					QuestTreeChapter value = data.Config.Value;
					list.Add(questTreeChapterView.SetTextureAsync(value.RegionImage, questTreeChapterView.GetTexture(8)));
					value = data.Config.Value;
					list.Add(questTreeChapterView.SetTextureAsync(value.InnerBackgroundImage, questTreeChapterView.GetTexture(11)));
					questTreeChapterView.CollectBtn.RefreshByData(data);
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = questTreeChapterView.GetText(10);
					value = data.Config.Value;
					instance.SetLocalTextNew(text, value.Name);
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = questTreeChapterView.GetText(9);
					value = data.Config.Value;
					instance2.SetLocalTextNew(text2, value.TitleText);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByData_003Ed__53>(ref val2, ref this);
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
				if (!questTreeChapterView.IsDestroyOrDestroying)
				{
					questTreeChapterView.GetItem(7).SetUIActive(false);
					questTreeChapterView.RefreshRegionForChapter();
					questTreeChapterView.OnDataUpdate(null);
					if (entryZoneId.HasValue)
					{
						questTreeChapterView.TickLayoutMargin(0f);
						QuestTreeModel.Instance.ViewModelChapter.SetShouldLocateToDefaultNode(should: true);
						questTreeChapterView.LocateDefaultNodeWhenReady(tween: false);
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

	private const float SCALE_STEP = 0.01f;

	private const float EXTRA_BALANCE_UP_REDUCE = 50f;

	private const int DEFAULT_NODE_LAYOUT_STABLE_UPDATES = 2;

	private const int JINZHOU_ZONE_ID = 101;

	private const int BLACK_SHORES_ZONE_ID = 102;

	private QuestTreeChapterData Data;

	private GenericScrollViewNew<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData> ScrollQuests;

	private PopupCaptionItem Caption;

	private QuestTreeNodeItemFactory Factory;

	private FMargin LayoutMargin;

	private FVector ScaleVector = new FVector(1f, 1f, 1f);

	private float InitialScale;

	private FVector2D InitialContentOffset;

	private bool ScaleDirty;

	private float DeltaTime;

	private LongPressButtonItem LongPressIncrease;

	private LongPressButtonItem LongPressReduce;

	private QuestTreeChapterStartNodeItem StartNode;

	private QuestTreeCollectBtnItem CollectBtn;

	private float Elasticity;

	private bool IsPointerScrolling;

	private bool HasPointerScrolled;

	private QuestTreeNodeData? GuideFocusNodeData;

	private QuestTreeChangeRegionItem ChangeRegionItem;

	private IReadOnlyList<ChronicleZoneData> ZoneDataList = Array.Empty<ChronicleZoneData>();

	private List<QuestTreeNodeData> MainNodes = new List<QuestTreeNodeData>();

	private int CurrentZoneId;

	private bool IsChangingZone;

	private bool IsDefaultNodeLocationPending;

	private TimerHandle? DefaultNodeLocationTimer;

	private float OriginalLeftPadding;

	private float OriginalRightPadding;

	private Vector TempTouchVector2D = Vector.Create();

	private Vector TouchCenter = Vector.Create();

	private Dictionary<int, InputDistributeDefine.ITouchData> TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();

	private bool IsInMultiTouch => TouchMap.Count > 1;

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUISliderComponent));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (16, typeof(UUIScrollbarComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnLocate));
		num++;
		span2[num] = (19, new Action(OnClickSideQuests));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		UUISliderComponent slider = GetSlider(4);
		InitialScale = slider.GetValue();
		slider.OnValueChangeCb.Bind((Action<float>)OnValueChange);
		QuestTreeModel.Instance.ViewModelChapter.InitLocatingHelper((UUIScrollViewComponent)(object)scrollViewWithScrollbar);
		QuestTreeModel.Instance.ViewModelChapter.OnViewOpen(this);
		CollectBtn.SetActive(Data.GetAcceptableNodeList(onlyMainAndRole: true).Count > 0);
		((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(Data.GetCurTrackingNode() != null);
		GetDraggable(15).OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScroll);
		Elasticity = ((UUIScrollViewComponent)scrollViewWithScrollbar).Elasticity;
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		if (OpenParam is QuestTreeChapterViewParam { ChronicleZoneId: not null })
		{
			LogReportController.Instance.LogReport(new QuestTreeEnterLogEvent());
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnDataUpdate));
	}

	protected override void OnBeforeShow()
	{
		SetButtonUiActive(19, value: false);
		QuestTreeModel.Instance.ViewModelChapter.SetShouldLocateToDefaultNode(!IsChangingZone);
		if (!IsChangingZone)
		{
			RestoreInitialScale();
		}
		QuestTreeModel.Instance.ViewModelChapter.NotifyUpdateNode();
		OnDataUpdate(null);
		TickLayoutMargin(0f);
		if (!IsChangingZone)
		{
			LocateDefaultNodeWhenReady();
		}
	}

	private void RestoreInitialScale()
	{
		UUISliderComponent slider = GetSlider(4);
		slider.SetValue(InitialScale, false);
		OnValueChange(slider.GetValue());
	}

	private void LocateDefaultNodeWhenReady(bool tween = true)
	{
		int? nodeId = ((QuestTreeChapterViewParam)OpenParam).NodeId;
		QuestTreeNodeData defaultNode = (nodeId.HasValue ? Data.NodeMap.GetValueOrDefault(nodeId.Value) : null);
		QuestTreeNodeData lastSelectedDataCache = QuestTreeModel.Instance.ViewModelChapter.LastSelectedDataCache;
		if (lastSelectedDataCache?.ChapterId == Data.Id)
		{
			defaultNode = lastSelectedDataCache;
		}
		if (defaultNode == null || !defaultNode.IsMainOrRoleQuest || defaultNode.State == EQuestTreeNodeState.None)
		{
			defaultNode = Data.GetDefaultLocatingNode();
		}
		if (defaultNode == null || !QuestTreeModel.Instance.ViewModelChapter.ShouldLocateToDefaultNode)
		{
			return;
		}
		(float Width, float Height, float Top, float Bottom, float MaxTop, float MaxBottom, float NodeX, float NodeY) lastLayoutState = GetDefaultNodeLayoutState(defaultNode);
		int stableUpdates = 0;
		bool wereNodesReady = false;
		IsDefaultNodeLocationPending = true;
		ScrollQuests.BindLateUpdate((float _) =>
		{
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Expected Obj, but got Unknown
			if (IsDestroyOrDestroying || !QuestTreeModel.Instance.ViewModelChapter.ShouldLocateToDefaultNode)
			{
				CancelDefaultNodeLocation();
			}
			else
			{
				(float Width, float Height, float Top, float Bottom, float MaxTop, float MaxBottom, float NodeX, float NodeY) layoutState = GetDefaultNodeLayoutState(defaultNode);
				bool flag = AreDefaultNodeItemsReady();
				if (!flag || !wereNodesReady)
				{
					wereNodesReady = flag;
					stableUpdates = 0;
					lastLayoutState = layoutState;
					TimerHandle? defaultNodeLocationTimer = DefaultNodeLocationTimer;
					if (defaultNodeLocationTimer != null)
					{
						defaultNodeLocationTimer.Remove();
					}
					DefaultNodeLocationTimer = null;
				}
				else
				{
					(float, float, float, float, float, float, float, float) tuple = layoutState;
					(float, float, float, float, float, float, float, float) tuple2 = lastLayoutState;
					stableUpdates = ((tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2 && tuple.Item3 == tuple2.Item3 && tuple.Item4 == tuple2.Item4 && tuple.Item5 == tuple2.Item5 && tuple.Item6 == tuple2.Item6 && tuple.Item7 == tuple2.Item7 && tuple.Item8 == tuple2.Item8) ? (stableUpdates + 1) : 0);
					lastLayoutState = layoutState;
					if (stableUpdates >= 2 && DefaultNodeLocationTimer == null)
					{
						DefaultNodeLocationTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float delta) =>
						{
							DefaultNodeLocationTimer = null;
							if (IsDestroyOrDestroying || !QuestTreeModel.Instance.ViewModelChapter.ShouldLocateToDefaultNode)
							{
								CancelDefaultNodeLocation();
							}
							else
							{
								wereNodesReady = AreDefaultNodeItemsReady();
								if (wereNodesReady)
								{
									(float, float, float, float, float, float, float, float) defaultNodeLayoutState = GetDefaultNodeLayoutState(defaultNode);
									(float, float, float, float, float, float, float, float) tuple3 = layoutState;
									if (defaultNodeLayoutState.Item1 == tuple3.Item1 && defaultNodeLayoutState.Item2 == tuple3.Item2 && defaultNodeLayoutState.Item3 == tuple3.Item3 && defaultNodeLayoutState.Item4 == tuple3.Item4 && defaultNodeLayoutState.Item5 == tuple3.Item5 && defaultNodeLayoutState.Item6 == tuple3.Item6 && defaultNodeLayoutState.Item7 == tuple3.Item7 && defaultNodeLayoutState.Item8 == tuple3.Item8)
									{
										CancelDefaultNodeLocation();
										QuestTreeModel.Instance.ViewModelChapter.LocateToNode(defaultNode, tween);
										return;
									}
								}
								stableUpdates = 0;
							}
						}), (Stat)null, (string)null);
					}
				}
			}
		});
	}

	private bool AreDefaultNodeItemsReady()
	{
		if (!ScaleDirty && ScrollQuests.GetScrollItemList().Count == MainNodes.Count && QuestTreeNodeItemBase<QuestTreeNodeData>.AreLayoutNodesReady(ScrollQuests.GetGenericLayout()))
		{
			return StartNode.IsNodeTreeReady;
		}
		return false;
	}

	private (float Width, float Height, float Top, float Bottom, float MaxTop, float MaxBottom, float NodeX, float NodeY) GetDefaultNodeLayoutState(QuestTreeNodeData node)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootComponent = ((ULGUIBehaviour)GetHorizontalLayout(6)).GetRootComponent();
		QuestTreeChapterViewModel viewModelChapter = QuestTreeModel.Instance.ViewModelChapter;
		FVector val = new FVector(0f, 0f, 0f);
		UUIItem val2 = GetMainNodeUiItem(node);
		while (val2 != null && val2 != rootComponent)
		{
			FTransform relativeTransform = ((USceneComponent)val2).GetRelativeTransform();
			val = relativeTransform.TransformPosition(ref val);
			val2 = val2.GetParentAsUIItem();
		}
		return (Width: rootComponent.GetWidth(), Height: rootComponent.GetHeight(), Top: LayoutMargin.Top, Bottom: LayoutMargin.Bottom, MaxTop: viewModelChapter.MaxTopHeight, MaxBottom: viewModelChapter.MaxBottomHeight, NodeX: val.X, NodeY: val.Y);
	}

	protected override void OnBeforeHide()
	{
		CancelDefaultNodeLocation();
		QuestTreeController.Instance.CloseNodeDetailView();
	}

	private void CancelDefaultNodeLocation()
	{
		if (IsDefaultNodeLocationPending)
		{
			ScrollQuests.UnBindLateUpdate();
			IsDefaultNodeLocationPending = false;
		}
		TimerHandle? defaultNodeLocationTimer = DefaultNodeLocationTimer;
		if (defaultNodeLocationTimer != null)
		{
			defaultNodeLocationTimer.Remove();
		}
		DefaultNodeLocationTimer = null;
	}

	protected override void OnBeforeDestroy()
	{
		CancelDefaultNodeLocation();
		Factory = null;
		((FScriptDelegate)GetSlider(4).OnValueChangeCb).Unbind();
		QuestTreeModel.Instance.ViewModelChapter.OnViewClose();
		((FScriptDelegate)((UUIScrollViewComponent)GetScrollViewWithScrollbar(5)).OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)GetDraggable(15).OnPointerScrollCallBack).Unbind();
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
		HasPointerScrolled = false;
		GuideFocusNodeData = null;
	}

	protected override void OnTick(float delta)
	{
		TickRebuildLayout(delta);
		TickLayoutMargin(delta);
		TickPointerScrolling(delta);
		TickLocateToGuideFocusNodeData();
	}

	protected override void OnAfterTick(float delta)
	{
		if (!IsChangingZone)
		{
			RefreshRegionByScrollPosition();
		}
	}

	private void TickRebuildLayout(float delta)
	{
		DeltaTime += delta;
		if (DeltaTime >= 100f)
		{
			DeltaTime = 0f;
			if (ScaleDirty)
			{
				UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
				((ULGUIBehaviour)horizontalLayout).GetRootComponent().SetUIActive(false);
				((ULGUIBehaviour)horizontalLayout).GetRootComponent().SetUIActive(true);
				ScaleDirty = false;
			}
		}
	}

	private void TickLayoutMargin(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		_ = LayoutMargin;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
		UUIItem? uiRootItem = UiLayer.Instance.UiRootItem;
		UUIItem rootComponent = ((ULGUIBehaviour)GetScrollViewWithScrollbar(5)).GetRootComponent();
		FVector centerInCanvas = GetCenterInCanvas(rootComponent);
		FVector2D localSpaceCenter = uiRootItem.GetLocalSpaceCenter();
		UUIItem rootComponent2 = ((ULGUIBehaviour)horizontalLayout).GetRootComponent();
		float x = ((USceneComponent)rootComponent2).RelativeScale3D.X;
		float num = Math.Max(OriginalLeftPadding, (localSpaceCenter.X - centerInCanvas.X + rootComponent.GetWidth() * 0.5f) / x);
		if (LayoutMargin.Left != num)
		{
			rootComponent2.SetAnchorOffsetX(rootComponent2.GetAnchorOffset().X + (LayoutMargin.Left - num) * x);
			LayoutMargin.Left = num;
		}
		LayoutMargin.Right = Math.Max(OriginalRightPadding, (centerInCanvas.X - localSpaceCenter.X + rootComponent.GetWidth() * 0.5f) / x);
		float maxTopHeight = QuestTreeModel.Instance.ViewModelChapter.MaxTopHeight;
		float num2 = QuestTreeModel.Instance.ViewModelChapter.MaxBottomHeight - maxTopHeight;
		if (num2 > 0f)
		{
			LayoutMargin.Top = 0f - num2 + QuestTreeModel.Instance.ViewModelChapter.MaxToggleHeight * (float)((!(maxTopHeight > 0f)) ? 1 : 0) + 50f;
			LayoutMargin.Bottom = 50f;
		}
		else
		{
			LayoutMargin.Top = 50f;
			LayoutMargin.Bottom = 0f - num2;
		}
		horizontalLayout.SetPadding(LayoutMargin);
	}

	private void TickPointerScrolling(float delta)
	{
		if (IsPointerScrolling)
		{
			IsPointerScrolling = false;
		}
		else if (HasPointerScrolled)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(true);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(true);
		}
	}

	private void TickLocateToGuideFocusNodeData()
	{
		if (GuideFocusNodeData != null && GuideModel.Instance.HasFocusGuideGroupOnView(ViewInfo.Name))
		{
			QuestTreeModel.Instance.ViewModelChapter.LocateToNode(GuideFocusNodeData, tween: false);
		}
		else
		{
			GuideFocusNodeData = null;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshByData_003Ed__53))]
	public UniTask RefreshByData(QuestTreeChapterData data, int? entryZoneId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByData_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.entryZoneId = entryZoneId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByData_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIScrollViewWithScrollbarComponent GetScrollView()
	{
		return GetScrollViewWithScrollbar(5);
	}

	public UUIItem GetOverrideBlurItem()
	{
		return GetItem(17);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "Node")
		{
			return null;
		}
		int nodeId = int.Parse(configParams[1]);
		if (Data == null || ScrollQuests == null)
		{
			return null;
		}
		QuestTreeNodeData nodeDataFromNodeId = QuestTreeModel.Instance.GetNodeDataFromNodeId(nodeId);
		if (nodeDataFromNodeId == null || nodeDataFromNodeId.ChapterId != Data.Id || !nodeDataFromNodeId.IsMainOrRoleQuest)
		{
			return null;
		}
		GuideFocusNodeData = nodeDataFromNodeId;
		QuestTreeModel.Instance.ViewModelChapter.SetShouldLocateToDefaultNode(should: false);
		QuestTreeModel.Instance.ViewModelChapter.LocateToNode(nodeDataFromNodeId, tween: false);
		int num = MainNodes.FindIndex((QuestTreeNodeData n) => n.Id == nodeId);
		if (num < 0)
		{
			return null;
		}
		QuestTreeNodeItemBase<QuestTreeNodeData> scrollItemByIndex = ScrollQuests.GetScrollItemByIndex(num);
		if (scrollItemByIndex == null)
		{
			return null;
		}
		UUIItem guideFocusUiItem = scrollItemByIndex.GetGuideFocusUiItem();
		if (guideFocusUiItem == null)
		{
			return null;
		}
		if (Info.Instance.IsInGamepad())
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(guideFocusUiItem);
		}
		return new UUIItem[2] { guideFocusUiItem, guideFocusUiItem };
	}

	private void OnValueChange(float value)
	{
		UUISliderComponent slider = GetSlider(4);
		LongPressIncrease.SetInteractive(value < slider.GetMaxValue());
		LongPressReduce.SetInteractive(value > slider.GetMinValue());
		ScaleVector.X = value;
		ScaleVector.Y = value;
		ScaleVector.Z = value;
		((ULGUIBehaviour)GetHorizontalLayout(6)).GetRootComponent().SetUIRelativeScale3D(ref ScaleVector);
		ScaleDirty = true;
	}

	private void OnPressIncrease(bool _)
	{
		UUISliderComponent slider = GetSlider(4);
		slider.SetValue(Math.Min(slider.GetValue() + 0.01f, slider.GetMaxValue()), true);
	}

	private void OnPressReduce(bool _)
	{
		UUISliderComponent slider = GetSlider(4);
		slider.SetValue(Math.Max(slider.GetValue() - 0.01f, slider.GetMinValue()), true);
	}

	private void OnLocate()
	{
		QuestTreeNodeData curTrackingNode = Data.GetCurTrackingNode();
		if (curTrackingNode != null)
		{
			QuestTreeModel.Instance.ViewModelChapter.LocateToNode(curTrackingNode);
		}
	}

	private void OnClickSideQuests()
	{
		if (OpenParam is QuestTreeChapterViewParam { ChronicleZoneId: not null } && CurrentZoneId != 0)
		{
			ChronicleController.Instance.OpenBranchView(CurrentZoneId);
		}
	}

	private QuestTreeNodeData? GetFirstNodeInZone(ChronicleZoneData zoneData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		if (zoneConfig.QuestTreeNodeIdsLength <= 0)
		{
			return null;
		}
		QuestTreeModel instance = QuestTreeModel.Instance;
		zoneConfig = zoneData.ZoneConfig;
		return instance.GetNodeDataFromNodeId(zoneConfig.QuestTreeNodeIds(0));
	}

	private void RefreshRegionForChapter()
	{
		foreach (ChronicleZoneData zoneData in ZoneDataList)
		{
			if (GetFirstNodeInZone(zoneData)?.ChapterId == Data.Id)
			{
				SetCurrentZone(zoneData);
				break;
			}
		}
	}

	private void SetCurrentZone(ChronicleZoneData zoneData)
	{
		if (CurrentZoneId != zoneData.ZoneId)
		{
			CurrentZoneId = zoneData.ZoneId;
			ChangeRegionItem.Refresh(zoneData);
		}
	}

	private void RefreshRegionByScrollPosition()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ChronicleZoneData zoneData = ChronicleModel.Instance.GetZoneData(102);
		QuestTreeNodeData questTreeNodeData = ((zoneData == null) ? null : GetFirstNodeInZone(zoneData));
		if (questTreeNodeData != null && questTreeNodeData.ChapterId == Data.Id)
		{
			UUIItem mainNodeUiItem = GetMainNodeUiItem(questTreeNodeData);
			bool flag = mainNodeUiItem != null && GetCenterInCanvas(mainNodeUiItem).X <= UiLayer.Instance.UiRootItem.GetLocalSpaceCenter().X + 0.1f;
			ChronicleZoneData zoneData2 = ChronicleModel.Instance.GetZoneData(flag ? 102 : 101);
			if (zoneData2 != null)
			{
				SetCurrentZone(zoneData2);
			}
		}
	}

	private UUIItem? GetMainNodeUiItem(QuestTreeNodeData node)
	{
		int num = MainNodes.IndexOf(node);
		if (num < 0)
		{
			return null;
		}
		return ScrollQuests.GetScrollItemByIndex(num)?.GetGuideFocusUiItem();
	}

	private FVector GetCenterInCanvas(UUIItem item)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FTransform val = ((USceneComponent)UiLayer.Instance.UiRootItem).K2_GetComponentToWorld();
		FVector uIWorldPosition = item.GetUIWorldPosition();
		return val.InverseTransformPosition(ref uIWorldPosition);
	}

	private QuestTreeNodeData? GetLastVisibleMainNodeInZone(ChronicleZoneData zoneData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		Span<int> questTreeNodeIdsBytes = zoneConfig.GetQuestTreeNodeIdsBytes();
		for (int num = MainNodes.Count - 1; num >= 0; num--)
		{
			int value = ((MainNodes[num].IsDummy && num > 0) ? MainNodes[num - 1].Id : MainNodes[num].Id);
			if (questTreeNodeIdsBytes.Contains(value))
			{
				return MainNodes[num];
			}
		}
		return null;
	}

	private void OnClickChangeRegion()
	{
		if (!IsChangingZone)
		{
			RefreshRegionByScrollPosition();
			ChronicleChangeZoneViewParams param = new ChronicleChangeZoneViewParams
			{
				ZoneIdList = NoLinq.WhereSelectToList<ChronicleZoneData, int>((IEnumerable<ChronicleZoneData>)ZoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					WanderingTrailsZone zoneConfig = zone.ZoneConfig;
					return zoneConfig.QuestTreeNodeIdsLength > 0;
				}), (Func<ChronicleZoneData, int>)((ChronicleZoneData zone) => zone.ZoneId)),
				CurrentZoneId = CurrentZoneId,
				OnChangeZoneClick = (ChronicleZoneData zoneData) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(ChangeZoneAsync(zoneData));
				},
				BlurSourceView = this
			};
			UiManager.Instance.OpenView(EUiViewName.ChronicleChangeZoneView, param);
		}
	}

	[AsyncStateMachine(typeof(_003CChangeZoneAsync_003Ed__70))]
	private UniTask ChangeZoneAsync(ChronicleZoneData zoneData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeZoneAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.zoneData = zoneData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeZoneAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetNodeSelection()
	{
		CancelDefaultNodeLocation();
		GuideFocusNodeData = null;
		QuestTreeChapterViewModel viewModelChapter = QuestTreeModel.Instance.ViewModelChapter;
		viewModelChapter.LocatingHelper?.Clear();
		viewModelChapter.SelectData(null);
		viewModelChapter.LastSelectedDataCache = null;
		((UUIScrollViewComponent)GetScrollView()).StopMovement();
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData? _)
	{
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(5)).Elasticity = Elasticity;
		return true;
	}

	private void OnPointerScroll(ULGUIPointerEventData? eventData)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(false);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(false);
			IsPointerScrolling = true;
			HasPointerScrolled = true;
			((UUIScrollViewComponent)GetScrollViewWithScrollbar(5)).Elasticity = 0f;
			float num = eventData.scrollAxisValue * QuestTreeConfig.Instance.GetScrollingScaleDelta();
			UUISliderComponent slider = GetSlider(4);
			float value = slider.GetValue();
			float num2 = MathUtils.Instance.Clamp(value + num, slider.GetMinValue(), slider.GetMaxValue());
			SetScaleImp(num2, eventData.pointerPosition);
		}
	}

	private void OnDataUpdate(QuestTreeNodeData data)
	{
		CollectBtn.SetActive(Data.GetAcceptableNodeList(onlyMainAndRole: true).Count > 0);
		((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(Data.GetCurTrackingNode() != null);
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin)
		{
			OnTouchBegin(touchData);
		}
		else if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchEnd)
		{
			OnTouchEnd(touchData);
		}
		else if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			OnTouchMove(touchData);
		}
	}

	private void OnTouchBegin(InputDistributeDefine.ITouchData touchData)
	{
		int touchId = touchData.TouchId;
		if (LguiEventSystemManager.Instance.IsPressComponentIsValid(touchId))
		{
			TouchMap[touchId] = touchData;
		}
		TouchCenter.Reset();
		foreach (InputDistributeDefine.ITouchData value in TouchMap.Values)
		{
			TempTouchVector2D.Set(value.TouchPosition.X, value.TouchPosition.Y, 0.0);
			TouchCenter.AdditionEqual(TempTouchVector2D);
		}
		if (TouchMap.Count > 0)
		{
			TouchCenter.DivisionEqual((double)TouchMap.Count);
		}
	}

	private void OnTouchEnd(InputDistributeDefine.ITouchData touchData)
	{
		int touchId = touchData.TouchId;
		TouchMap.Remove(touchId);
		TouchCenter.Reset();
		foreach (InputDistributeDefine.ITouchData value in TouchMap.Values)
		{
			TempTouchVector2D.Set(value.TouchPosition.X, value.TouchPosition.Y, 0.0);
			TouchCenter.AdditionEqual(TempTouchVector2D);
		}
		if (TouchMap.Count > 0)
		{
			TouchCenter.DivisionEqual((double)TouchMap.Count);
		}
	}

	private void OnTouchMove(InputDistributeDefine.ITouchData touchData)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (IsInMultiTouch)
		{
			IsPointerScrolling = true;
			var (eFingerExpandCloseType, num) = TouchFingerManager.Instance.GetFingerExpandCloseType(EFingerIndex.One, EFingerIndex.Two);
			if (eFingerExpandCloseType != EFingerExpandCloseType.None)
			{
				float value = GetSlider(4).GetValue();
				SetScaleImp(value + num, TouchCenter.ToUeVectorOld());
			}
		}
	}

	private void SetScaleImp(double newScale, FVector center)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create((double)center.X, (double)center.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		FVector2D val3 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2);
		UUIItem rootComponent = ((ULGUIBehaviour)GetHorizontalLayout(6)).GetRootComponent();
		FVector lGUISpaceAbsolutePosition = rootComponent.GetLGUISpaceAbsolutePosition();
		float num = val3.X - lGUISpaceAbsolutePosition.X;
		float num2 = val3.Y - lGUISpaceAbsolutePosition.Y;
		UUISliderComponent slider = GetSlider(4);
		float value = slider.GetValue();
		double num3 = newScale / (double)value;
		double num4 = (double)num * (1.0 - num3);
		double num5 = (double)num2 * (1.0 - num3);
		double num6 = (double)rootComponent.GetAnchorOffset().X + num4;
		double num7 = (double)rootComponent.GetAnchorOffset().Y + num5;
		rootComponent.SetAnchorOffsetX((float)num6);
		rootComponent.SetAnchorOffsetY((float)num7);
		slider.SetValue((float)newScale, true);
	}
}
