using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossEntranceView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int Scroller = 1;

		public const int Item = 2;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public LineCrossEntranceView _003C_003E4__this;

		public int targetIndex;

		internal void _003CRefreshScroller_003Eb__0(float delta)
		{
			UUIItem itemByIndex = _003C_003E4__this.ScrollView.GetItemByIndex(targetIndex);
			UiNavigationNewController.Instance.SetNavigationFocusForView(itemByIndex, checkDirty: true);
			_003C_003E4__this.ScrollView.UnBindLateUpdate();
			_003C_003E4__this.ScrollView.LateScrollTo(itemByIndex);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LineCrossEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossEntranceView lineCrossEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					lineCrossEntranceView.LineCrossActivityData = lineCrossEntranceView.OpenParam as LineCrossActivityData;
					lineCrossEntranceView.CaptionItem = new PopupCaptionItem(lineCrossEntranceView.GetItem(0));
					lineCrossEntranceView.CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("LineCrossTitle", (string)null) ?? "");
					lineCrossEntranceView.CaptionItem.SetHelpBtnActive(state: true);
					lineCrossEntranceView.CaptionItem.SetCloseCallBack(lineCrossEntranceView.OnCloseBtnClick);
					lineCrossEntranceView.ScrollView = new GenericScrollViewNew<LineCrossItem, ItemData>(lineCrossEntranceView.GetScrollViewWithScrollbar(1), lineCrossEntranceView.CreateItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshScroller_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LineCrossEntranceView _003C_003E4__this;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private int[] _003CshowGroupList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossEntranceView lineCrossEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CshowGroupList_003E5__2 = LineCrossModel.Instance.GetShowGroupList(lineCrossEntranceView.LineCrossActivityData.Id);
					List<ItemData> list = new List<ItemData>();
					int[] array = _003CshowGroupList_003E5__2;
					foreach (int groupId in array)
					{
						list.Add(new ItemData
						{
							GroupId = groupId,
							Data = lineCrossEntranceView.LineCrossActivityData
						});
					}
					UniTask val = lineCrossEntranceView.ScrollView.RefreshByDataAsync(list, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshScroller_003Ed__10>(ref val2, ref this);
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
				int num2 = _003CshowGroupList_003E5__2.Length;
				_003C_003E8__1.targetIndex = 0;
				for (int j = 0; j < num2; j++)
				{
					if (!LineCrossModel.Instance.GetGroupRewardState(lineCrossEntranceView.LineCrossActivityData.Id, _003CshowGroupList_003E5__2[j]))
					{
						_003C_003E8__1.targetIndex = j;
						break;
					}
				}
				lineCrossEntranceView.ScrollView.BindLateUpdate((float delta) =>
				{
					UUIItem itemByIndex = _003C_003E8__1._003C_003E4__this.ScrollView.GetItemByIndex(_003C_003E8__1.targetIndex);
					UiNavigationNewController.Instance.SetNavigationFocusForView(itemByIndex, checkDirty: true);
					_003C_003E8__1._003C_003E4__this.ScrollView.UnBindLateUpdate();
					_003C_003E8__1._003C_003E4__this.ScrollView.LateScrollTo(itemByIndex);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CshowGroupList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CshowGroupList_003E5__2 = null;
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

	private LineCrossActivityData LineCrossActivityData;

	private PopupCaptionItem CaptionItem;

	protected GenericScrollViewNew<LineCrossItem, ItemData> ScrollView;

	public LineCrossEntranceView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private LineCrossItem CreateItem()
	{
		return new LineCrossItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshScroller();
	}

	[AsyncStateMachine(typeof(_003CRefreshScroller_003Ed__10))]
	private UniTask RefreshScroller()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshScroller_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshScroller_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, LineCrossActivityData.Id);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstLevel")
		{
			UUIItem val = ScrollView?.GetItemByIndex(0);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
