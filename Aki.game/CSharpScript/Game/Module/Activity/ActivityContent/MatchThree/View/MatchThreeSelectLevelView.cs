using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeSelectLevelView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeSelectLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeSelectLevelView matchThreeSelectLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreeSelectLevelView.CurrentSelectChapter = null;
					matchThreeSelectLevelView.CaptionItem = new PopupCaptionItem(matchThreeSelectLevelView.GetItem(0));
					ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
					matchThreeSelectLevelView.CaptionItem.SetTitle(matchThreeData?.GetTitle() ?? string.Empty);
					matchThreeSelectLevelView.CaptionItem.SetHelpBtnActive(state: true);
					matchThreeSelectLevelView.CaptionItem.SetCloseCallBack(matchThreeSelectLevelView.OnClickedCloseButton);
					matchThreeSelectLevelView.CaptionItem.SetHelpCallBack(matchThreeSelectLevelView.OnClickHelpBtn);
					matchThreeSelectLevelView.LevelScrollView = matchThreeSelectLevelView.GetScrollViewWithScrollbar(1);
					UUIScrollViewWithScrollbarComponent? levelScrollView = matchThreeSelectLevelView.LevelScrollView;
					Nullable val = ((levelScrollView != null) ? new Nullable(((UUIScrollViewComponent)levelScrollView).Content) : ((Nullable)null));
					if (val.HasValue && val.Value.IsValid(false, false))
					{
						Dictionary<int, UUIItem> templateItems = new Dictionary<int, UUIItem>
						{
							[0] = matchThreeSelectLevelView.GetItem(2),
							[1] = matchThreeSelectLevelView.GetItem(3)
						};
						matchThreeSelectLevelView.LevelMultiTemplateComponent = new MultiTemplateComponent(val.Value.Get().GetUIItem(), templateItems);
						matchThreeSelectLevelView.GridAnimController = matchThreeSelectLevelView.LevelMultiTemplateComponent.GetUiAnimController();
					}
					val2 = UniTask.CompletedTask.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private UUIScrollViewWithScrollbarComponent? LevelScrollView;

	private MultiTemplateComponent? LevelMultiTemplateComponent;

	private UUIInturnAnimController? GridAnimController;

	private MatchThreeChapterSelectData? CurrentSelectChapter;

	private int PendingFocusIndex = -1;

	private int PendingLayoutFrameCount;

	private bool IsWaitingSelectedLevelStartAnimationFinish;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int selectedIndex = RefreshLevelList();
		PlayGridAnim();
		ScheduleSelectedLevelOffset(selectedIndex);
	}

	protected override void OnBeforeHide()
	{
		IsWaitingSelectedLevelStartAnimationFinish = false;
		SetAllLevelNavigationActive(active: true);
		PendingLayoutFrameCount = 0;
		PendingFocusIndex = -1;
		UUIScrollViewWithScrollbarComponent? levelScrollView = LevelScrollView;
		if (levelScrollView != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)levelScrollView).OnLateUpdate).Unbind();
		}
	}

	protected override void OnTick(float _)
	{
		if (IsWaitingSelectedLevelStartAnimationFinish)
		{
			UUIInturnAnimController? gridAnimController = GridAnimController;
			if ((gridAnimController == null || !((UnrealObject)gridAnimController).IsValid() || !GridAnimController.IsPlaying()) && LevelMultiTemplateComponent?.GetProxyByDisplayIndex(PendingFocusIndex) is MatchThreeLevelItem && !IsAnyLevelStartAnimationPlaying())
			{
				IsWaitingSelectedLevelStartAnimationFinish = false;
				SetAllLevelNavigationActive(active: true);
				FocusSelectedLevel(PendingFocusIndex);
			}
		}
	}

	private void SetSelectedLevelOffset(int selectedIndex)
	{
		if (LevelScrollView == null || LevelMultiTemplateComponent == null || selectedIndex < 0)
		{
			return;
		}
		UUIItem itemByDisplayIndex = LevelMultiTemplateComponent.GetItemByDisplayIndex(selectedIndex);
		if (itemByDisplayIndex == null || !((UnrealObject)itemByDisplayIndex).IsValid())
		{
			return;
		}
		AUIBaseActor content = ((UUIScrollViewComponent)LevelScrollView).GetContent();
		UUIItem val = ((content != null) ? content.GetUIItem() : null);
		AUIBaseActor viewport = LevelScrollView.GetViewport();
		UUIItem val2 = ((viewport != null) ? viewport.GetUIItem() : null);
		if (val != null && ((UnrealObject)val).IsValid() && val2 != null && ((UnrealObject)val2).IsValid())
		{
			float num = val2.GetWidth() * 0.5f - (itemByDisplayIndex.GetAnchorOffsetX() + itemByDisplayIndex.GetWidth() * 0.5f);
			float num2 = val2.GetWidth() - val.GetWidth();
			if (num2 > 0f)
			{
				num2 = 0f;
			}
			if (num < num2)
			{
				num = num2;
			}
			else if (num > 0f)
			{
				num = 0f;
			}
			val.SetAnchorOffsetX(num);
		}
	}

	private void FocusSelectedLevel(int selectedIndex)
	{
		if (Info.Instance.IsInGamepad() && LevelMultiTemplateComponent != null && selectedIndex >= 0 && LevelMultiTemplateComponent.GetProxyByDisplayIndex(selectedIndex) is MatchThreeLevelItem matchThreeLevelItem)
		{
			UUIItem navigationItem = matchThreeLevelItem.GetNavigationItem();
			if (navigationItem != null && ((UnrealObject)navigationItem).IsValid())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(navigationItem, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private void SetAllLevelNavigationActive(bool active)
	{
		if (LevelMultiTemplateComponent == null)
		{
			return;
		}
		int displayGridNum = LevelMultiTemplateComponent.GetDisplayGridNum();
		for (int i = 0; i < displayGridNum; i++)
		{
			if (LevelMultiTemplateComponent.GetProxyByDisplayIndex(i) is MatchThreeLevelItem matchThreeLevelItem)
			{
				UUIItem navigationItem = matchThreeLevelItem.GetNavigationItem();
				if (navigationItem != null && ((UnrealObject)navigationItem).IsValid())
				{
					navigationItem.SetUIActive(active);
				}
			}
		}
	}

	private bool IsAnyLevelStartAnimationPlaying()
	{
		if (LevelMultiTemplateComponent == null)
		{
			return false;
		}
		int displayGridNum = LevelMultiTemplateComponent.GetDisplayGridNum();
		for (int i = 0; i < displayGridNum; i++)
		{
			if (LevelMultiTemplateComponent.GetProxyByDisplayIndex(i) is MatchThreeLevelItem matchThreeLevelItem && matchThreeLevelItem.IsStartAnimationPlaying())
			{
				return true;
			}
		}
		return false;
	}

	private void PlayGridAnim()
	{
		if (LevelMultiTemplateComponent == null)
		{
			return;
		}
		UUIInturnAnimController? gridAnimController = GridAnimController;
		if (gridAnimController != null && ((UnrealObject)gridAnimController).IsValid())
		{
			if (Info.Instance.IsInGamepad())
			{
				SetAllLevelNavigationActive(active: false);
				IsWaitingSelectedLevelStartAnimationFinish = true;
			}
			GridAnimController.Play("Start", LevelMultiTemplateComponent.GetDisplayGridNum(), false);
		}
	}

	private void ScheduleSelectedLevelOffset(int selectedIndex)
	{
		PendingLayoutFrameCount = 0;
		PendingFocusIndex = -1;
		UUIScrollViewWithScrollbarComponent? levelScrollView = LevelScrollView;
		if (levelScrollView != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)levelScrollView).OnLateUpdate).Unbind();
		}
		if (LevelScrollView != null && selectedIndex >= 0)
		{
			PendingFocusIndex = selectedIndex;
			PendingLayoutFrameCount = 1;
			((ULGUIBehaviour)LevelScrollView).OnLateUpdate.Bind((Action<float>)OnLevelScrollLateUpdate);
		}
	}

	private void OnLevelScrollLateUpdate(float _)
	{
		if (PendingLayoutFrameCount > 0)
		{
			PendingLayoutFrameCount--;
			return;
		}
		UUIScrollViewWithScrollbarComponent? levelScrollView = LevelScrollView;
		if (levelScrollView != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)levelScrollView).OnLateUpdate).Unbind();
		}
		if (IsShowOrShowing)
		{
			SetSelectedLevelOffset(PendingFocusIndex);
		}
	}

	private int RefreshLevelList()
	{
		if (LevelMultiTemplateComponent == null)
		{
			return -1;
		}
		IReadOnlyList<MatchThreeChapterSelectData> allLevelSelectData = ActivityMatchThreeController.Instance.GetAllLevelSelectData();
		int result = ResolveCurrentSelectIndex(allLevelSelectData);
		ScrollDataList.Clear();
		foreach (MatchThreeChapterSelectData item in allLevelSelectData)
		{
			ScrollDataList.Add(new MatchThreeLevelItemTemplateData
			{
				Data = item,
				OnSelected = OnLevelSelected
			});
		}
		LevelMultiTemplateComponent.RefreshByData(ScrollDataList);
		return result;
	}

	private int ResolveCurrentSelectIndex(IReadOnlyList<MatchThreeChapterSelectData> levelData)
	{
		if (levelData.Count == 0)
		{
			CurrentSelectChapter = null;
			return -1;
		}
		int? num = CurrentSelectChapter?.Chapter;
		int num2 = -1;
		if (num.HasValue)
		{
			for (int i = 0; i < levelData.Count; i++)
			{
				if (levelData[i].Chapter == num.Value)
				{
					num2 = i;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			num2 = ActivityMatchThreeController.Instance.GetMatchThreeData()?.GetAutoFocusChapterIndex(levelData) ?? 0;
		}
		CurrentSelectChapter = levelData[num2];
		return num2;
	}

	private void OnLevelSelected(MatchThreeChapterSelectData chapterData)
	{
		CurrentSelectChapter = chapterData;
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	private void OnClickHelpBtn()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData != null && matchThreeData.LocalConfig.HasValue)
		{
			HelpController instance = HelpController.Instance;
			Activity value = matchThreeData.LocalConfig.Value;
			instance.OpenHelpById(value.HelpId);
		}
	}
}
