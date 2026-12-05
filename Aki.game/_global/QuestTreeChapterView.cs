using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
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
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterView _003C_003E4__this;

		private QuestTreeChapterData _003CchapterData_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterView CS_0024_003C_003E8__locals40 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				QuestTreeChapter value;
				List<UniTask> list2;
				FMargin padding;
				LguiUtil instance;
				UUIText? text;
				LguiUtil instance2;
				UUIText? text2;
				switch (num)
				{
				default:
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals40.GetScrollViewWithScrollbar(5);
					((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(true);
					((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(true);
					int chapterId = (CS_0024_003C_003E8__locals40.OpenParam as QuestTreeChapterViewParam).ChapterId;
					_003CchapterData_003E5__2 = QuestTreeModel.Instance?.GetChapterDataById(chapterId);
					if (_003CchapterData_003E5__2 != null)
					{
						CS_0024_003C_003E8__locals40.Data = _003CchapterData_003E5__2;
						_003Cpromises_003E5__3 = new List<UniTask>();
						CS_0024_003C_003E8__locals40.Factory = QuestTreeNodeItemFactory.Instance;
						UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = CS_0024_003C_003E8__locals40.GetScrollViewWithScrollbar(5);
						Func<QuestTreeNodeItemBase<QuestTreeNodeData>> gridProxyCreateFunction = () => CS_0024_003C_003E8__locals40.Factory.CreateLogicalNodeItem<QuestTreeNodeData>(EQuestTreeNodeType.Picture);
						AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals40.GetItem(7)).GetOwner();
						CS_0024_003C_003E8__locals40.ScrollQuests = new GenericScrollViewNew<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData>(scrollViewWithScrollbar2, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
						val2 = CS_0024_003C_003E8__locals40.ScrollQuests.RefreshByDataAsync(_003CchapterData_003E5__2.GetMainNodeList(), playGridAnim: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_0129;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d0;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0129:
					val.GetResult();
					CS_0024_003C_003E8__locals40.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals40.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals40.CloseMe();
					});
					CS_0024_003C_003E8__locals40.Caption.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(404);
					});
					_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals40.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals40.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals40.StartNode = new QuestTreeChapterStartNodeItem(_003CchapterData_003E5__2);
					_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals40.StartNode.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals40.GetItem(12)).GetOwner()));
					list = _003Cpromises_003E5__3;
					value = CS_0024_003C_003E8__locals40.Data.Config.Value;
					list.Add(CS_0024_003C_003E8__locals40.SetTextureAsync(value.RegionImage, CS_0024_003C_003E8__locals40.GetTexture(8)));
					CS_0024_003C_003E8__locals40.CollectBtn = new QuestTreeCollectBtnItem(_003CchapterData_003E5__2);
					_003Cpromises_003E5__3.Add(CS_0024_003C_003E8__locals40.CollectBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals40.GetItem(13)).GetOwner()));
					list2 = _003Cpromises_003E5__3;
					value = CS_0024_003C_003E8__locals40.Data.Config.Value;
					list2.Add(CS_0024_003C_003E8__locals40.SetTextureAsync(value.InnerBackgroundImage, CS_0024_003C_003E8__locals40.GetTexture(11)));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_02d0;
					IL_02d0:
					val.GetResult();
					padding = CS_0024_003C_003E8__locals40.GetHorizontalLayout(6).GetPadding();
					CS_0024_003C_003E8__locals40.LayoutMargin = new FMargin(padding.Left, padding.Top, padding.Right, padding.Bottom);
					CS_0024_003C_003E8__locals40.LongPressIncrease = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(CS_0024_003C_003E8__locals40.GetButton(2)), LongPressButtonItem.ELongPressConfigId.LongPressOne, CS_0024_003C_003E8__locals40.OnPressIncrease);
					CS_0024_003C_003E8__locals40.LongPressReduce = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(CS_0024_003C_003E8__locals40.GetButton(3)), LongPressButtonItem.ELongPressConfigId.LongPressOne, CS_0024_003C_003E8__locals40.OnPressReduce);
					CS_0024_003C_003E8__locals40.LongPressIncrease.ShouldPlayLongPressSound = true;
					CS_0024_003C_003E8__locals40.LongPressReduce.ShouldPlayLongPressSound = true;
					instance = LguiUtil.Instance;
					text = CS_0024_003C_003E8__locals40.GetText(10);
					value = _003CchapterData_003E5__2.Config.Value;
					instance.SetLocalTextNew(text, value.Name);
					instance2 = LguiUtil.Instance;
					text2 = CS_0024_003C_003E8__locals40.GetText(9);
					value = _003CchapterData_003E5__2.Config.Value;
					instance2.SetLocalTextNew(text2, value.TitleText);
					CS_0024_003C_003E8__locals40.GetItem(7).SetUIActive(false);
					BlackScreenController.Instance.AddBlackScreen("Start", "QuestTreeChapterView");
					val2 = TimerSystem.Instance.Wait(200f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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
	private struct _003CRefreshByData_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeChapterView _003C_003E4__this;

		public QuestTreeChapterData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeChapterView questTreeChapterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questTreeChapterView.Data = data;
					List<UniTask> list = new List<UniTask>
					{
						questTreeChapterView.ScrollQuests.RefreshByDataAsync(data.GetMainNodeList(), playGridAnim: true),
						questTreeChapterView.StartNode.RefreshByData(data)
					};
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByData_003Ed__34>(ref val2, ref this);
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
				questTreeChapterView.GetItem(7).SetUIActive(false);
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

	private QuestTreeChapterData Data;

	private GenericScrollViewNew<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData> ScrollQuests;

	private PopupCaptionItem Caption;

	private QuestTreeNodeItemFactory Factory;

	private FMargin LayoutMargin;

	private FVector ScaleVector = new FVector(1f, 1f, 1f);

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

	private Vector TempTouchVector2D = Vector.Create();

	private Vector TouchCenter = Vector.Create();

	private Dictionary<int, InputDistributeDefine.ITouchData> TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();

	private bool IsInMultiTouch => TouchMap.Count > 1;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnLocate));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		GetSlider(4).OnValueChangeCb.Bind((Action<float>)OnValueChange);
		QuestTreeModel.Instance.ViewModelChapter.InitLocatingHelper((UUIScrollViewComponent)(object)scrollViewWithScrollbar);
		QuestTreeModel.Instance.ViewModelChapter.OnViewOpen(this);
		CollectBtn.SetActive(Data.GetAcceptableNodeList().Count > 0);
		((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(Data.GetCurTrackingNode() != null);
		GetDraggable(15).OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScroll);
		Elasticity = ((UUIScrollViewComponent)scrollViewWithScrollbar).Elasticity;
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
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
		QuestTreeModel.Instance.ViewModelChapter.SetShouldLocateToDefaultNode(should: true);
	}

	protected override void OnAfterShow()
	{
		QuestTreeModel.Instance.ViewModelChapter.NotifyUpdateNode();
		OnDataUpdate(null);
		int chapterId = (OpenParam as QuestTreeChapterViewParam).ChapterId;
		QuestTreeChapterData questTreeChapterData = QuestTreeModel.Instance?.GetChapterDataById(chapterId);
		if (questTreeChapterData != null)
		{
			int? nodeId = (OpenParam as QuestTreeChapterViewParam).NodeId;
			QuestTreeNodeData questTreeNodeData = (nodeId.HasValue ? questTreeChapterData.NodeMap.GetValueOrDefault(nodeId.Value) : questTreeChapterData.GetDefaultLocatingNode());
			if (QuestTreeModel.Instance.ViewModelChapter.LastSelectedDataCache != null)
			{
				questTreeNodeData = QuestTreeModel.Instance.ViewModelChapter.LastSelectedDataCache;
			}
			if (questTreeNodeData != null && QuestTreeModel.Instance.ViewModelChapter.ShouldLocateToDefaultNode)
			{
				QuestTreeModel.Instance.ViewModelChapter.LocateToNode(questTreeNodeData);
			}
			BlackScreenController.Instance.RemoveBlackScreen("Close", "QuestTreeChapterView");
		}
	}

	protected override void OnBeforeHide()
	{
		QuestTreeController.Instance.CloseNodeDetailView();
	}

	protected override void OnBeforeDestroy()
	{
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
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		_ = LayoutMargin;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(6);
		float maxTopHeight = QuestTreeModel.Instance.ViewModelChapter.MaxTopHeight;
		float num = QuestTreeModel.Instance.ViewModelChapter.MaxBottomHeight - maxTopHeight;
		if (num > 0f)
		{
			LayoutMargin.Top = 0f - num + QuestTreeModel.Instance.ViewModelChapter.MaxToggleHeight * (float)((!(maxTopHeight > 0f)) ? 1 : 0) + 50f;
			LayoutMargin.Bottom = 50f;
		}
		else
		{
			LayoutMargin.Top = 50f;
			LayoutMargin.Bottom = 0f - num;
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

	[AsyncStateMachine(typeof(_003CRefreshByData_003Ed__34))]
	public UniTask RefreshByData(QuestTreeChapterData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByData_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByData_003Ed__34>(ref obj);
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
		if (nodeDataFromNodeId == null || nodeDataFromNodeId.ChapterId != Data.Id)
		{
			return null;
		}
		GuideFocusNodeData = nodeDataFromNodeId;
		QuestTreeModel.Instance.ViewModelChapter.SetShouldLocateToDefaultNode(should: false);
		QuestTreeModel.Instance.ViewModelChapter.LocateToNode(nodeDataFromNodeId, tween: false);
		int num = Data.GetMainNodeList().FindIndex((QuestTreeNodeData n) => n.Id == nodeId);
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
		CollectBtn.SetActive(Data.GetAcceptableNodeList().Count > 0);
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
