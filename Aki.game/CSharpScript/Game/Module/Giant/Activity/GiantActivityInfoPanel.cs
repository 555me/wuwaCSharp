using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.Activity;

public class GiantActivityInfoPanel : UiPanelBase
{
	private enum EComponent
	{
		Title,
		Desc,
		Reward,
		Bottom
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantActivityInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantActivityInfoPanel giantActivityInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					giantActivityInfoPanel.Title = new ActivityTitleTypeA();
					giantActivityInfoPanel.Desc = new ActivityDescriptionTypeA();
					giantActivityInfoPanel.Reward = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					giantActivityInfoPanel.Bottom = new ActivityFunctionalTypeA(giantActivityInfoPanel.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						giantActivityInfoPanel.Title.CreateThenShowByActorAsync(((UActorComponent)giantActivityInfoPanel.GetItem(0)).GetOwner()),
						giantActivityInfoPanel.Desc.CreateThenShowByActorAsync(((UActorComponent)giantActivityInfoPanel.GetItem(1)).GetOwner()),
						giantActivityInfoPanel.Reward.CreateThenShowByActorAsync(((UActorComponent)giantActivityInfoPanel.GetItem(2)).GetOwner()),
						giantActivityInfoPanel.Bottom.CreateThenShowByActorAsync(((UActorComponent)giantActivityInfoPanel.GetItem(3)).GetOwner())
					});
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
				giantActivityInfoPanel.Reward.InitGridLayout(giantActivityInfoPanel.Reward.InitCommonGridItem);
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

	private ActivityTitleTypeA? Title;

	private ActivityDescriptionTypeA? Desc;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? Reward;

	private ActivityFunctionalTypeA? Bottom;

	private readonly ActivityBaseData ActivityBaseData;

	private readonly Action OnEnterClick;

	public GiantActivityInfoPanel(ActivityBaseData ActivityBaseData, Action OnEnterClick)
	{
		this.ActivityBaseData = ActivityBaseData;
		this.OnEnterClick = OnEnterClick;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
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

	public void SetTitle(string text)
	{
		Title?.SetActivityBaseData(ActivityBaseData);
		Title?.SetTitleByText(text);
	}

	public void SetTimer(bool visible, string text)
	{
		Title?.SetTimeTextVisible(visible);
		if (visible)
		{
			Title?.SetTimeTextByText(text);
		}
	}

	public void SetDesc(string textId)
	{
		Desc?.SetContentByTextId(textId);
	}

	public void SetReward(List<TItem> rewardList)
	{
		Reward?.RefreshItemLayout(rewardList);
	}

	public void RefreshFunctionArea()
	{
		IActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "GiantSystemEnterText",
			UnlockBtnFunction = OnEnterClick
		};
		Bottom?.RefreshGeneralPerformance(parameters);
		Bottom?.SetFunctionRedDotVisible(ActivityBaseData.RedPointShowState);
	}
}
