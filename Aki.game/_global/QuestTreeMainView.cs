using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeMainView : UiTickViewBase
{
	private class EComponentDefine
	{
		public const int ScrollBackground = 0;

		public const int TextureBackground = 1;

		public const int ItemCaption = 2;

		public const int ScrollChapter = 3;

		public const int LayoutContent = 4;

		public const int ItemChapterGroup = 5;

		public const int BtnPickUp = 6;

		public const int BtnTracking = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeMainView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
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
						goto IL_01e8;
					}
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(3);
					Func<QuestTreeChapterGroupItem> gridProxyCreateFunction = () => new QuestTreeChapterGroupItem();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(5)).GetOwner();
					CS_0024_003C_003E8__locals12.ScrollChapter = new GenericScrollViewNew<QuestTreeChapterGroupItem, List<QuestTreeChapterData>>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
					val2 = CS_0024_003C_003E8__locals12.ScrollChapter.RefreshByDataAsync(QuestTreeModel.Instance.ViewModelMain.GetViewDataList());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				List<UniTask> list = new List<UniTask>();
				CS_0024_003C_003E8__locals12.Caption = new PopupCaptionItem();
				PopupCaptionItem caption = CS_0024_003C_003E8__locals12.Caption;
				UUIItem? item = CS_0024_003C_003E8__locals12.GetItem(2);
				list.Add(caption.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null));
				CS_0024_003C_003E8__locals12.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals12.CloseMe();
				});
				CS_0024_003C_003E8__locals12.Caption.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(404);
				});
				string path = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? UiResourceConfig.Instance.GetResourcePath("T_TaskTreeMainBgRoleNv") : UiResourceConfig.Instance.GetResourcePath("T_TaskTreeMainBgRoleNan"));
				list.Add(CS_0024_003C_003E8__locals12.SetTextureAsync(path, CS_0024_003C_003E8__locals12.GetTexture(1)));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_01e8;
				IL_01e8:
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

	private GenericScrollViewNew<QuestTreeChapterGroupItem, List<QuestTreeChapterData>> ScrollChapter;

	private PopupCaptionItem Caption;

	private HomeBtnItem HomeBtn;

	private float LastScrollOffsetX;

	private const float BG_MOVEMENT_RATE = 0.2f;

	private bool TickDefaultLocate;

	public QuestTreeMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickBtnPickUp));
		num++;
		span2[num] = (7, new Action(OnClickBtnTracking));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(0);
		if (scrollViewWithScrollbar2 != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar2).SetCanScroll(false);
		}
		QuestTreeModel.Instance.ViewModelMain.InitLocatingHelper((UUIScrollViewComponent)(object)scrollViewWithScrollbar);
		((ULGUIBehaviour)GetButton(6)).GetRootComponent().SetUIActive(false);
		RefreshTrackBtn();
		QuestTreeEnterLogEvent logData = new QuestTreeEnterLogEvent();
		LogReportController.Instance.LogReport(logData);
	}

	protected override void OnBeforeShow()
	{
		TickDefaultLocate = true;
		ScrollChapter.RefreshByData(QuestTreeModel.Instance.ViewModelMain.GetViewDataList());
		RefreshTrackBtn();
	}

	protected override void OnAfterShow()
	{
		LocateToDefaultNode();
		TickDefaultLocate = false;
	}

	protected override void OnBeforeDestroy()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange).Unbind();
		}
		QuestTreeModel.Instance.ViewModelMain.SetShouldLocateToDefaultNode(should: true);
		QuestTreeModel.Instance.ViewModelMain.OnViewClose();
	}

	protected override void OnTick(float delta)
	{
		if (TickDefaultLocate)
		{
			LocateToDefaultNode(tween: false);
		}
	}

	private void RefreshTrackBtn()
	{
		((ULGUIBehaviour)GetButton(7)).GetRootComponent().SetUIActive(QuestTreeModel.Instance.GetCurTrackingChapterData() != null);
	}

	private void LocateToDefaultNode(bool tween = true)
	{
		QuestTreeChapterData defaultLocatingNode = QuestTreeModel.Instance.ViewModelMain.GetDefaultLocatingNode();
		if (defaultLocatingNode != null && QuestTreeModel.Instance.ViewModelMain.ShouldLocateToDefaultNode)
		{
			QuestTreeModel.Instance.ViewModelMain.LocateNode(defaultLocatingNode, tween);
		}
	}

	private void OnScrollValueChange(FVector2D value)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(4);
		float? num;
		if (horizontalLayout == null)
		{
			num = null;
		}
		else
		{
			UUIItem rootComponent = ((ULGUIBehaviour)horizontalLayout).GetRootComponent();
			num = ((rootComponent != null) ? new float?(rootComponent.GetAnchorOffsetX()) : ((float?)null));
		}
		float? num2 = num;
		float valueOrDefault = num2.GetValueOrDefault();
		float num3 = valueOrDefault - LastScrollOffsetX;
		LastScrollOffsetX = valueOrDefault;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		Nullable val = ((scrollViewWithScrollbar != null) ? new Nullable(((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem) : ((Nullable)null));
		float? num4;
		if (!val.HasValue)
		{
			num4 = null;
		}
		else
		{
			UUIItem val2 = val.GetValueOrDefault().Get();
			num4 = ((val2 != null) ? new float?(val2.GetAnchorOffsetX()) : ((float?)null));
		}
		num2 = num4;
		float valueOrDefault2 = num2.GetValueOrDefault();
		if (val.HasValue)
		{
			UUIItem val3 = val.GetValueOrDefault().Get();
			if (val3 != null)
			{
				val3.SetAnchorOffsetX(valueOrDefault2 + num3 * 0.2f);
			}
		}
	}

	private void OnClickBtnPickUp()
	{
		List<QuestTreeNodeData> allAcceptableNodeList = QuestTreeModel.Instance.GetAllAcceptableNodeList();
		if (allAcceptableNodeList.Count != 0)
		{
			QuestTreeController.Instance.OpenAvailableListView(allAcceptableNodeList);
		}
	}

	private void OnClickBtnTracking()
	{
		QuestTreeChapterData curTrackingChapterData = QuestTreeModel.Instance.GetCurTrackingChapterData();
		if (curTrackingChapterData != null)
		{
			QuestTreeModel.Instance.ViewModelMain.LocateNode(curTrackingChapterData);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "Chapter")
		{
			return null;
		}
		if (ScrollChapter == null)
		{
			return null;
		}
		int num = int.Parse(configParams[1]);
		QuestTreeChapterData chapterDataById = QuestTreeModel.Instance.GetChapterDataById(num);
		if (chapterDataById == null)
		{
			return null;
		}
		QuestTreeModel.Instance.ViewModelMain.SetShouldLocateToDefaultNode(should: false);
		QuestTreeModel.Instance.ViewModelMain.LocateNode(chapterDataById, tween: false);
		foreach (QuestTreeChapterGroupItem scrollItem in ScrollChapter.GetScrollItemList())
		{
			UUIItem chapterToggleUiItem = scrollItem.GetChapterToggleUiItem(num);
			if (chapterToggleUiItem != null)
			{
				return new UUIItem[2] { chapterToggleUiItem, chapterToggleUiItem };
			}
		}
		return null;
	}
}
