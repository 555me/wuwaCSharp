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

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreScore : UiPanelBase
{
	private class EChildType
	{
		public const int LayoutItem = 0;

		public const int NewRecordItem = 1;
	}

	public class ScoreItem : UiPanelBase, IGridProxy<IRewardExploreTargetReached>
	{
		private class EScoreItemComponent
		{
			public const int SpriteBg = 0;

			public const int NameText = 1;

			public const int DescText = 2;
		}

		public IScrollViewDelegate<IGridProxy<IRewardExploreTargetReached>, IRewardExploreTargetReached>? ScrollViewDelegate { get; set; }

		public int GridIndex { get; set; }

		public int DisplayIndex { get; set; }

		public void Clear()
		{
		}

		public void OnSelected(bool fireEvent)
		{
		}

		public void OnDeselected(bool fireEvent)
		{
		}

		public object GetKey(IRewardExploreTargetReached data, int gridIndex)
		{
			return null;
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIText));
			ComponentRegisterInfos = list;
			BtnBindInfo = new List<(int, Delegate)>();
		}

		public void Refresh(IRewardExploreTargetReached data, bool isSelected, int gridIndex)
		{
			RefreshName(data);
			RefreshDesc(data);
		}

		private void RefreshName(IRewardExploreTargetReached data)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.DescriptionTextId);
		}

		private void RefreshDesc(IRewardExploreTargetReached data)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(data.Target[0], true);
			}
		}
	}

	public class NewRecordItem : UiPanelBase
	{
		private class ENewRecordCompoent
		{
			public const int TitleText = 0;

			public const int RecordText = 1;

			public const int NewRecordItem = 2;
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list;
			BtnBindInfo = new List<(int, Delegate)>();
		}

		public void Refresh(ReachTargetData data)
		{
			RefreshTitle(data);
			RefreshRecord(data);
			SetNewRecordItemVisible(data.IfNewRecord);
		}

		private void RefreshTitle(ReachTargetData data)
		{
			if (!StringUtils.IsEmpty(data.RecordTextId))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), data.RecordTextId);
			}
		}

		private void RefreshRecord(ReachTargetData data)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(data.FullScore.ToString(), true);
			}
		}

		private void SetNewRecordItemVisible(bool bVisible)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(bVisible);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardExploreScore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardExploreScore rewardExploreScore = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardExploreScore.NewRecordItemInstance = new NewRecordItem();
					UniTask val = rewardExploreScore.NewRecordItemInstance.CreateByActorAsync(((UActorComponent)rewardExploreScore.GetItem(1)).GetOwner());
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
				rewardExploreScore.NewRecordItemInstance.SetActive(visibility: true);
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

	private GenericLayout<ScoreItem, IRewardExploreTargetReached>? Scroller;

	private NewRecordItem? NewRecordItemInstance;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		Scroller = new GenericLayout<ScoreItem, IRewardExploreTargetReached>((UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null), CreateTaskItem);
	}

	private ScoreItem CreateTaskItem()
	{
		return new ScoreItem();
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void Refresh(ReachTargetData data)
	{
		Scroller?.RefreshByData(data.TargetReached);
		NewRecordItemInstance?.Refresh(data);
	}
}
