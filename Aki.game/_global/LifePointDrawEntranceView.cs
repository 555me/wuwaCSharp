using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LifePointDrawEntranceView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int ItemScroll = 1;

		public const int Point1 = 2;

		public const int Point2 = 3;

		public const int Point3 = 4;

		public const int Point4 = 5;

		public const int Point5 = 6;

		public const int Point6 = 7;

		public const int Point7 = 8;

		public const int ProgressText = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LifePointDrawEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LifePointDrawEntranceView lifePointDrawEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lifePointDrawEntranceView.LifePointDrawActivityData = lifePointDrawEntranceView.OpenParam as LifePointDrawActivityData;
					lifePointDrawEntranceView.CaptionItem = new PopupCaptionItem(lifePointDrawEntranceView.GetItem(0));
					lifePointDrawEntranceView.CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("Activity_105600001_Title", (string)null) ?? "");
					lifePointDrawEntranceView.CaptionItem.SetHelpBtnActive(state: true);
					lifePointDrawEntranceView.CaptionItem.SetCloseCallBack(lifePointDrawEntranceView.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					int num2 = 0;
					for (int i = 2; i <= 8; i++)
					{
						LifePointDrawItem lifePointDrawItem = new LifePointDrawItem();
						lifePointDrawItem.SetIndex(num2);
						UUIItem item = lifePointDrawEntranceView.GetItem(i);
						list.Add(lifePointDrawItem.CreateThenShowByResourceIdAsync("UiItem_ColorLevelItem", item));
						num2++;
						lifePointDrawEntranceView.LifePointItemList.Add(lifePointDrawItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private LifePointDrawActivityData? LifePointDrawActivityData;

	private readonly List<LifePointDrawItem> LifePointItemList = new List<LifePointDrawItem>();

	private PopupCaptionItem? CaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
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

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		RefreshScrollPercentage();
	}

	public void RefreshView()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		LifePointEntrance value = LifePointDrawConfig.Instance.GetLifePointEntranceById(LifePointDrawActivityData.Id).Value;
		int groupListLength = value.GroupListLength;
		int count = LifePointItemList.Count;
		for (int i = 0; i < count; i++)
		{
			if (i < groupListLength)
			{
				LifePointItemList[i].RefreshView(value.GroupList(i), LifePointDrawActivityData);
				LifePointItemList[i].SetUiActive(visibility: true);
				LifePointItemList[i].PlaySequence("Start");
			}
			else
			{
				LifePointItemList[i].SetUiActive(visibility: false);
			}
		}
		RefreshProgressText();
	}

	private void RefreshScrollPercentage()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		LifePointEntrance value = LifePointDrawConfig.Instance.GetLifePointEntranceById(LifePointDrawActivityData.Id).Value;
		int groupListLength = value.GroupListLength;
		int num = 0;
		for (int i = 0; i < groupListLength; i++)
		{
			if (!LifePointDrawModel.Instance.GetGroupRewardState(LifePointDrawActivityData.Id, value.GroupList(i)))
			{
				num = i;
				break;
			}
		}
		UUIScrollViewWithScrollbarComponent scrollItem = GetScrollViewWithScrollbar(1);
		float percentage = (float)num / (float)groupListLength;
		if (!(percentage < 0f))
		{
			Action<float> action = (float _) =>
			{
				((UUIScrollViewComponent)scrollItem).SetScrollProgress(1f - percentage);
				((FScriptDelegate)((ULGUIBehaviour)scrollItem).OnLateUpdate).Unbind();
			};
			((ULGUIBehaviour)scrollItem).OnLateUpdate.Bind(action);
		}
	}

	private void RefreshProgressText()
	{
		string progressByActivityId = LifePointDrawModel.Instance.GetProgressByActivityId(LifePointDrawActivityData.Id, "Colorful_Finish_Progress");
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(progressByActivityId, true);
		}
	}
}
