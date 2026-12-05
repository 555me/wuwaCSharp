using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AchievementSearchItem : UiPanelBase
{
	private enum EComponents
	{
		SearchScroller,
		TemplateItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementSearchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementSearchItem achievementSearchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = achievementSearchItem.CreateByActorAsync(((UActorComponent)achievementSearchItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementSearchItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementSearchItem achievementSearchItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					achievementSearchItem.AchievementSearchResultDynItem = new AchievementSearchResultDynItem();
					achievementSearchItem.ScrollView = new DynamicScrollView<AchievementSearchResultItem, AchievementSearchResultDynItem, AchievementSearchData>(achievementSearchItem.GetUIDynScrollViewComponent(0), achievementSearchItem.GetItem(1), achievementSearchItem.AchievementSearchResultDynItem, achievementSearchItem.CreateResultItem);
					UniTask val = achievementSearchItem.ScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private DynamicScrollView<AchievementSearchResultItem, AchievementSearchResultDynItem, AchievementSearchData>? ScrollView;

	private AchievementSearchResultDynItem? AchievementSearchResultDynItem;

	private bool CurrentSearchScrollerState;

	private string CurrentSearchingText = string.Empty;

	private readonly UUIItem? SourceItem;

	public AchievementSearchItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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

	protected override void OnStart()
	{
		((ULGUIBehaviour)GetUIDynScrollViewComponent(0)).GetRootComponent().SetUIActive(CurrentSearchScrollerState);
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnGetAchievementSearchTextChange, (Action)OnGetAchievementSearchTextChange);
		EventSystem.Instance.Add(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnGetAchievementSearchTextChange, (Action)OnGetAchievementSearchTextChange);
		EventSystem.Instance.Remove(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollView != null)
		{
			ScrollView.ClearChildren();
			ScrollView = null;
		}
		if (AchievementSearchResultDynItem != null)
		{
			AchievementSearchResultDynItem.ClearItem();
			AchievementSearchResultDynItem = null;
		}
		RemoveEventListener();
	}

	public void Update()
	{
		RefreshSearchResult();
	}

	public void ResetSearchState()
	{
		CurrentSearchingText = string.Empty;
	}

	private void RefreshSearchResult()
	{
		string currentSearchText = AchievementModel.Instance.CurrentSearchText;
		if (!(CurrentSearchingText == currentSearchText))
		{
			RefreshUi();
		}
	}

	private void RefreshUi()
	{
		AchievementModel instance = AchievementModel.Instance;
		if (instance.AchievementSearchState)
		{
			string currentSearchText = instance.CurrentSearchText;
			Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>> searchResult = instance.GetSearchResult();
			CurrentSearchingText = currentSearchText;
			bool searchResultIfNull = instance.GetSearchResultIfNull();
			((ULGUIBehaviour)GetUIDynScrollViewComponent(0)).GetRootComponent().SetUIActive(!searchResultIfNull);
			CurrentSearchScrollerState = !searchResultIfNull;
			List<AchievementSearchData> list = (instance.CurrentCacheSearchData = instance.GetSearchResultData(searchResult));
			ScrollView.RefreshByData(list.ToArray());
		}
	}

	private AchievementSearchResultItem CreateResultItem(AchievementSearchData data, UUIItem uiItem, int index)
	{
		return new AchievementSearchResultItem();
	}

	private void OnGetAchievementSearchTextChange()
	{
		if (AchievementModel.Instance.AchievementSearchState)
		{
			RefreshSearchResult();
		}
	}

	private void OnAchievementDataNotify()
	{
		AchievementModel.Instance.RefreshSearchResult();
		RefreshUi();
	}
}
