using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryQuestPanel : UiPanelBase
{
	private enum EHonamiStoryQuestPanelComponent
	{
		MainContent,
		QuestViewButton,
		MainQuestTitleText,
		MainQuestVerticalLayout,
		MainQuestItem,
		SubContent,
		SubQuestVerticalLayout,
		SubQuestItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryQuestPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryQuestPanel honamiStoryQuestPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)honamiStoryQuestPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				honamiStoryQuestPanel.MainQuestLayout = new GenericScrollViewNew<HonamiStoryQuestPanelQuestItem, HonamiStoryQuestDataBase>(honamiStoryQuestPanel.GetScrollViewWithScrollbar(3), honamiStoryQuestPanel.CreateQuestItem);
				honamiStoryQuestPanel.SubQuestLayout = new GenericLayout<HonamiStoryQuestPanelQuestItem, HonamiStoryQuestDataBase>((UUILayoutBase)(object)honamiStoryQuestPanel.GetVerticalLayout(6), honamiStoryQuestPanel.CreateQuestItem);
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

	private GenericScrollViewNew<HonamiStoryQuestPanelQuestItem, HonamiStoryQuestDataBase>? MainQuestLayout;

	private GenericLayout<HonamiStoryQuestPanelQuestItem, HonamiStoryQuestDataBase>? SubQuestLayout;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnQuestView));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private HonamiStoryQuestPanelQuestItem CreateQuestItem()
	{
		return new HonamiStoryQuestPanelQuestItem();
	}

	public void Refresh(bool showSubQuest = true)
	{
		bool flag = HonamiStoryUtil.CheckInActivityQuest();
		List<HonamiStoryQuestDataBase> questDataListByQuestType = HonamiStoryModel.Instance.GetQuestDataListByQuestType(EHonamiStoryQuestType.Main);
		if (flag && questDataListByQuestType.Count > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), questDataListByQuestType[0].GetNameKey());
			MainQuestLayout?.RefreshByData(questDataListByQuestType);
		}
		GetItem(0).SetUIActive(flag && questDataListByQuestType.Count > 0);
		bool flag2 = FunctionModel.Instance != null && FunctionModel.Instance.IsOpen(10113);
		bool flag3 = showSubQuest & flag2;
		if (flag3)
		{
			List<HonamiStoryQuestDataBase> questDataListByQuestType2 = HonamiStoryModel.Instance.GetQuestDataListByQuestType(EHonamiStoryQuestType.Sub);
			if (questDataListByQuestType2.Count == 0)
			{
				flag3 = false;
			}
			else
			{
				SubQuestLayout?.RefreshByData(questDataListByQuestType2);
			}
		}
		GetItem(5).SetUIActive(flag3);
	}

	private void OnBtnQuestView()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryQuestView);
	}
}
