using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerVariationShareView : UiPanelBase
{
	private enum EComponents
	{
		Icon,
		TitleText,
		StarNumText,
		StarMaxNumText,
		TowerOneStarNumText,
		TowerOneTeamItem,
		TowerTwoStarNumText,
		TowerTwoTeamItem,
		TowerThreeStarNumText,
		TowerThreeTeamsLayout,
		TowerThreeTeamItem,
		TowerThreeEmptyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerVariationShareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerVariationShareView towerVariationShareView = _003C_003E4__this;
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
						goto IL_0102;
					}
					towerVariationShareView.TowerOneTeamItem = new TowerVariationShareTeamItem();
					val2 = towerVariationShareView.TowerOneTeamItem.CreateThenShowByActorAsync(((UActorComponent)towerVariationShareView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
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
				towerVariationShareView.TowerTwoTeamItem = new TowerVariationShareTeamItem();
				val2 = towerVariationShareView.TowerTwoTeamItem.CreateThenShowByActorAsync(((UActorComponent)towerVariationShareView.GetItem(7)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0102;
				IL_0102:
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

	private TowerVariationShareTeamItem? TowerOneTeamItem;

	private TowerVariationShareTeamItem? TowerTwoTeamItem;

	private GenericLayout<TowerVariationShareTeamItem, int>? TowerThreeTeamsLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(8, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "InstanceDungeonTitle_31_CommonText");
		int difficultyMaxStars = TowerModel.Instance.GetDifficultyMaxStars(3);
		int difficultyAllStars = TowerModel.Instance.GetDifficultyAllStars(3);
		GetText(2).SetText(difficultyMaxStars.ToString(), true);
		GetText(3).SetText("/" + difficultyAllStars, true);
		int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(3);
		int num = 0;
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(difficultyAllAreaFirstFloor[num]);
		TowerModel instance = TowerModel.Instance;
		TowerConfig value = towerInfo.Value;
		int difficulty = value.Difficulty;
		value = towerInfo.Value;
		int areaStars = instance.GetAreaStars(difficulty, value.AreaNum);
		GetText(4).SetText(areaStars.ToString(), true);
		TowerModel instance2 = TowerModel.Instance;
		value = towerInfo.Value;
		int difficulty2 = value.Difficulty;
		value = towerInfo.Value;
		int[] difficultyAreaAllFloor = instance2.GetDifficultyAreaAllFloor(difficulty2, value.AreaNum);
		TowerOneTeamItem.Refresh(difficultyAreaAllFloor[^1], isSelected: true, 0);
		int num2 = 2;
		Nullable towerInfo2 = TowerClimbConfig.Instance.GetTowerInfo(difficultyAllAreaFirstFloor[num2]);
		TowerModel instance3 = TowerModel.Instance;
		value = towerInfo2.Value;
		int difficulty3 = value.Difficulty;
		value = towerInfo2.Value;
		int areaStars2 = instance3.GetAreaStars(difficulty3, value.AreaNum);
		GetText(6).SetText(areaStars2.ToString(), true);
		TowerModel instance4 = TowerModel.Instance;
		value = towerInfo2.Value;
		int difficulty4 = value.Difficulty;
		value = towerInfo2.Value;
		int[] difficultyAreaAllFloor2 = instance4.GetDifficultyAreaAllFloor(difficulty4, value.AreaNum);
		TowerTwoTeamItem.Refresh(difficultyAreaAllFloor2[^1], isSelected: true, 0);
		int num3 = 1;
		Nullable towerInfo3 = TowerClimbConfig.Instance.GetTowerInfo(difficultyAllAreaFirstFloor[num3]);
		TowerModel instance5 = TowerModel.Instance;
		value = towerInfo3.Value;
		int difficulty5 = value.Difficulty;
		value = towerInfo3.Value;
		int areaStars3 = instance5.GetAreaStars(difficulty5, value.AreaNum);
		GetText(8).SetText(areaStars3.ToString(), true);
		TowerThreeTeamsLayout = new GenericLayout<TowerVariationShareTeamItem, int>((UUILayoutBase)(object)GetVerticalLayout(9), InitTowerThreeTeamItem);
		TowerModel instance6 = TowerModel.Instance;
		value = towerInfo3.Value;
		int difficulty6 = value.Difficulty;
		value = towerInfo3.Value;
		int[] difficultyAreaAllFloor3 = instance6.GetDifficultyAreaAllFloor(difficulty6, value.AreaNum);
		TowerThreeTeamsLayout.RefreshByData(difficultyAreaAllFloor3);
		bool flag = true;
		int[] array = difficultyAreaAllFloor3;
		foreach (int towerId in array)
		{
			if (TowerModel.Instance.GetFloorFormation(towerId).Count > 0)
			{
				flag = false;
				break;
			}
		}
		TowerThreeTeamsLayout.GetRootUiItem().SetUIActive(!flag);
		GetItem(11).SetUIActive(flag);
	}

	private TowerVariationShareTeamItem InitTowerThreeTeamItem()
	{
		return new TowerVariationShareTeamItem();
	}
}
