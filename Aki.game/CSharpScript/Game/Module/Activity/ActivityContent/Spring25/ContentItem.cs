using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class ContentItem : GridProxyAbstract<Spring25InfoContentData>
{
	private class EContentComponent
	{
		public const int ConfirmEItem = 0;

		public const int ConfirmBItem = 1;

		public const int RightText = 2;

		public const int DoneItem = 3;

		public const int NameText = 4;

		public const int NumText = 5;

		public const int ItemScrollView = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ContentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ContentItem contentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIItem? item = contentItem.GetItem(0);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					contentItem.ItemScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(contentItem.GetScrollViewWithScrollbar(6), contentItem.BuildItem);
					contentItem.ConfirmButtonItem = new ButtonItem(contentItem.GetItem(1));
					contentItem.ConfirmButtonItem.SetFunction(contentItem.HandleOnClick);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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

	private Spring25InfoContentData DataCache { get; set; }

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> ItemScrollView { get; set; }

	private ButtonItem ConfirmButtonItem { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(Spring25InfoContentData data, bool isSelected, int gridIndex)
	{
		DataCache = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.NameTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.SubtitleTextId, data.SubtitleTextArgs);
		ItemScrollView.RefreshByData(data.ItemList);
		UUIText text = GetText(2);
		if (data.RightTextId == null)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		else
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, data.RightTextId);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsDone);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(data.CanReward);
		}
	}

	private CommonItemSmallItemGrid BuildItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void HandleOnClick(int index)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Spring25InfoContentData dataCache = DataCache;
		if (dataCache != null)
		{
			_ = dataCache.TaskId;
			if (true)
			{
				ActivitySpring25Controller.Instance.RequestSpringSignDrawRewardRequest(DataCache.TaskId);
			}
		}
	}
}
