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

public class HonamiStoryQuestItem : UiPanelBase, IGridProxy<EHonamiStoryQuestType>
{
	private enum EHonamiStoryQuestItemComponent
	{
		RootItem,
		TaskLayout,
		TitleText,
		TitleSprite,
		TitleItem,
		TaskItem,
		TitleBgItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryQuestItem _003C_003E4__this;

		public EHonamiStoryQuestType data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryQuestItem honamiStoryQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryQuestItem.TaskType = data;
					honamiStoryQuestItem.RefreshItem();
					List<HonamiStoryQuestDataBase> questDataListByQuestType = HonamiStoryModel.Instance.GetQuestDataListByQuestType(honamiStoryQuestItem.TaskType);
					UniTask val = honamiStoryQuestItem.TaskLayout.RefreshByDataAsync(questDataListByQuestType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__21>(ref val2, ref this);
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
				if (honamiStoryQuestItem.ScrollToHandle >= 0)
				{
					honamiStoryQuestItem.TaskLayout.GetLayoutItemByIndex(honamiStoryQuestItem.ScrollToHandle)?.OnSelected();
					honamiStoryQuestItem.ScrollToHandle = -1;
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

	private EHonamiStoryQuestType TaskType = EHonamiStoryQuestType.Main;

	private GenericLayout<HonamiStoryQuestItemChildItem, HonamiStoryQuestDataBase>? TaskLayout;

	private readonly List<HonamiStoryQuestItemChildItem> TaskChildItemList = new List<HonamiStoryQuestItemChildItem>();

	private int ScrollToHandle = -1;

	private Action<HonamiStoryQuestItemChildItem>? OnClickTask;

	public IScrollViewDelegate<IGridProxy<EHonamiStoryQuestType>, EHonamiStoryQuestType>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TaskLayout = new GenericLayout<HonamiStoryQuestItemChildItem, HonamiStoryQuestDataBase>((UUILayoutBase)(object)GetVerticalLayout(1), InitQuestChildItem);
	}

	private HonamiStoryQuestItemChildItem InitQuestChildItem()
	{
		HonamiStoryQuestItemChildItem honamiStoryQuestItemChildItem = new HonamiStoryQuestItemChildItem();
		if (OnClickTask != null)
		{
			honamiStoryQuestItemChildItem.BindOnClickTask(OnClickTask);
		}
		else
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryQuestItem do not have callback", default(ReadOnlySpan<(string, object)>));
		}
		TaskChildItemList.Add(honamiStoryQuestItemChildItem);
		return honamiStoryQuestItemChildItem;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__21))]
	public UniTask RefreshAsync(EHonamiStoryQuestType data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BindOnClickTask(Action<HonamiStoryQuestItemChildItem> callback)
	{
		OnClickTask = callback;
	}

	private void RefreshItem()
	{
		if (TaskType == EHonamiStoryQuestType.Main)
		{
			GetText(2).ShowTextNew("HonamiStory_MainMission");
		}
		else
		{
			GetText(2).ShowTextNew("HonamiStory_SideMission");
		}
	}

	public IReadOnlyList<HonamiStoryQuestItemChildItem> GetTaskChildItemList()
	{
		return TaskChildItemList;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(EHonamiStoryQuestType data, int gridIndex)
	{
		return GridIndex;
	}
}
