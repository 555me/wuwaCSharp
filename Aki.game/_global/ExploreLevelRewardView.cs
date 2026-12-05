using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExploreLevelRewardView : UiViewBase
{
	private enum EChildType
	{
		ExploreLevelTexture,
		ExploreLevelNameText,
		RewardListItem,
		CloseButton,
		CurrentLevelText,
		TargetLevelText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreLevelRewardView _003C_003E4__this;

		private List<RewardItemData> _003CrewardItemDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreLevelRewardView exploreLevelRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				exploreLevelRewardView.RewardData = exploreLevelRewardView.OpenParam as RewardData<IExploreLevelRewardInfo>;
				_003CrewardItemDataList_003E5__2 = exploreLevelRewardView.RewardData?.GetItemList();
				CountryExploreLevelData currentCountryExploreLevelData = ExploreLevelModel.Instance.GetCurrentCountryExploreLevelData();
				if (currentCountryExploreLevelData != null)
				{
					IExploreLevelRewardInfo exploreLevelRewardInfo = exploreLevelRewardView.RewardData?.GetRewardInfo();
					if (exploreLevelRewardInfo != null)
					{
						int currentExploreLevel = exploreLevelRewardInfo.CurrentExploreLevel;
						int targetExploreLevel = exploreLevelRewardInfo.TargetExploreLevel;
						CountryExploreLevelRewardData exploreLevelRewardData = currentCountryExploreLevelData.GetExploreLevelRewardData(targetExploreLevel);
						if (exploreLevelRewardData != null)
						{
							string scoreTexturePath = exploreLevelRewardData.GetScoreTexturePath();
							exploreLevelRewardView.SetTextureByPath(scoreTexturePath, exploreLevelRewardView.GetTexture(0));
							LguiUtil.Instance.SetLocalTextNew(exploreLevelRewardView.GetText(1), "ExploreLevelRewardTitleText");
							LguiUtil.Instance.SetLocalTextNew(exploreLevelRewardView.GetText(4), "Text_PlayerLevelNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(currentExploreLevel));
							LguiUtil.Instance.SetLocalTextNew(exploreLevelRewardView.GetText(5), "Text_PlayerLevelNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(targetExploreLevel));
							UUIItem item = exploreLevelRewardView.GetItem(2);
							exploreLevelRewardView.RewardItemList = new RewardItemList();
							UniTask val2 = exploreLevelRewardView.RewardItemList.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), item);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_018b;
						}
					}
				}
				goto end_IL_000e;
				IL_018b:
				val.GetResult();
				exploreLevelRewardView.RewardItemList.Refresh(_003CrewardItemDataList_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItemDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItemDataList_003E5__2 = null;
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

	private RewardData<IExploreLevelRewardInfo>? RewardData;

	private RewardItemList? RewardItemList;

	public ExploreLevelRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		RewardItemList = null;
	}

	protected override void OnAfterDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnExploreRewardShowEnd);
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ExploreLevelRewardView);
	}
}
