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

public class MapExploreStoryView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		ItemCaption,
		ScrollView,
		ItemStory,
		ItemExploreArea,
		TxtAreaProgress,
		TxtTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreStoryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapExploreStoryView mapExploreStoryView = _003C_003E4__this;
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
						goto IL_01e0;
					}
					mapExploreStoryView.DataParam = mapExploreStoryView.OpenParam as MapExploreStoryViewParams;
					mapExploreStoryView.PopupCaption = new PopupCaptionItem(mapExploreStoryView.GetItem(0));
					mapExploreStoryView.PopupCaption.SetCloseCallBack(mapExploreStoryView.OnCloseBtn);
					mapExploreStoryView.PopupCaption.SetHelpBtnActive(state: false);
					mapExploreStoryView.ScrollView = new GenericScrollViewNew<MapExploreStoryItem, IMapExploreStoryItemData>(mapExploreStoryView.GetScrollViewWithScrollbar(1), () => new MapExploreStoryItem());
					mapExploreStoryView.StoryList = mapExploreStoryView.DataParam?.AreaData.GetStoryList();
					val2 = mapExploreStoryView.ScrollView.RefreshByDataAsync(mapExploreStoryView.StoryList, playGridAnim: true);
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
				mapExploreStoryView.JumpIndex = mapExploreStoryView.StoryList.FindIndex((IMapExploreStoryItemData item) => item.IsNewOpen == true);
				mapExploreStoryView.ScrollView.LateScrollTo(mapExploreStoryView.ScrollView.GetItemByIndex(mapExploreStoryView.JumpIndex));
				mapExploreStoryView.AreaShowItem = new MapAreaOnlyShowItem();
				AActor owner = ((UActorComponent)mapExploreStoryView.GetItem(3)).GetOwner();
				val2 = mapExploreStoryView.AreaShowItem.CreateThenShowByActorAsync(owner);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_01e0;
				IL_01e0:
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

	private MapExploreStoryViewParams? DataParam;

	private PopupCaptionItem? PopupCaption;

	private GenericScrollViewNew<MapExploreStoryItem, IMapExploreStoryItemData>? ScrollView;

	private MapAreaOnlyShowItem? AreaShowItem;

	private int JumpIndex = -1;

	private List<IMapExploreStoryItemData>? StoryList;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		ExploreAreaData exploreAreaData = DataParam?.AreaData;
		if (exploreAreaData != null)
		{
			string storyViewTitle = exploreAreaData.GetStoryViewTitle();
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(storyViewTitle, true);
			}
			float value = exploreAreaData.GetProgress();
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText($"{value}%", true);
			}
			AreaShowItem?.Refresh(exploreAreaData.GetIconPercentDataAreaStory());
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (JumpIndex < 0 || StoryList == null)
		{
			return;
		}
		for (int i = JumpIndex; i < StoryList.Count; i++)
		{
			if (StoryList[i].IsNewOpen == true)
			{
				ScrollView?.GetScrollItemByIndex(i)?.PlayNewOpenAnim();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		DataParam?.AreaData?.SaveLocalAreaStoryProgress();
		DataParam?.AreaData?.SaveLocalIconPercentAreaStory();
		PopupCaption = null;
		ScrollView = null;
		AreaShowItem = null;
	}

	private void OnCloseBtn()
	{
		CloseMe();
	}
}
