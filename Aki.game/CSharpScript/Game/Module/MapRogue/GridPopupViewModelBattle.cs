using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridPopupViewModelBattle : GridPopupViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GridPopupViewModelBattle _003C_003E4__this;

		private Awaiter<PopupComponentRecommendTip> _003C_003Eu__1;

		private Awaiter<PopupComponentFunctionButton> _003C_003Eu__2;

		private Awaiter<PopupComponentInfoList> _003C_003Eu__3;

		private Awaiter<PopupComponentRewardList> _003C_003Eu__4;

		private Awaiter<PopupComponentEventCost> _003C_003Eu__5;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GridPopupViewModelBattle gridPopupViewModelBattle = _003C_003E4__this;
			try
			{
				Awaiter<PopupComponentRecommendTip> val5;
				Awaiter<PopupComponentFunctionButton> val4;
				Awaiter<PopupComponentInfoList> val3;
				Awaiter<PopupComponentRewardList> val2;
				Awaiter<PopupComponentEventCost> val;
				PopupComponentFunctionButton result;
				PopupComponentRewardList result2;
				PopupComponentRecommendTip result3;
				PopupComponentInfoList result4;
				switch (num)
				{
				default:
					if (!gridPopupViewModelBattle.GridData.IsExplore)
					{
						val5 = gridPopupViewModelBattle.View.InitRecommendTip().GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentRecommendTip>, _003CInit_003Ed__8>(ref val5, ref this);
							return;
						}
						goto IL_0093;
					}
					goto IL_00a2;
				case 0:
					val5 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				case 1:
					val4 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				case 2:
					val3 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				case 3:
					val2 = _003C_003Eu__4;
					_003C_003Eu__4 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e7;
				case 4:
					{
						val = _003C_003Eu__5;
						_003C_003Eu__5 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0103:
					result = val4.GetResult();
					gridPopupViewModelBattle.Button = result;
					val3 = gridPopupViewModelBattle.View.InitInfoList().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentInfoList>, _003CInit_003Ed__8>(ref val3, ref this);
						return;
					}
					goto IL_0175;
					IL_01e7:
					result2 = val2.GetResult();
					gridPopupViewModelBattle.RewardList = result2;
					val = gridPopupViewModelBattle.View.InitEventCost().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__5 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentEventCost>, _003CInit_003Ed__8>(ref val, ref this);
						return;
					}
					break;
					IL_0093:
					result3 = val5.GetResult();
					gridPopupViewModelBattle.RecommendTip = result3;
					goto IL_00a2;
					IL_00a2:
					val4 = gridPopupViewModelBattle.View.InitComponentButton().GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentFunctionButton>, _003CInit_003Ed__8>(ref val4, ref this);
						return;
					}
					goto IL_0103;
					IL_0175:
					result4 = val3.GetResult();
					gridPopupViewModelBattle.InfoList = result4;
					val2 = gridPopupViewModelBattle.View.InitRewardList().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__4 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentRewardList>, _003CInit_003Ed__8>(ref val2, ref this);
						return;
					}
					goto IL_01e7;
				}
				PopupComponentEventCost result5 = val.GetResult();
				gridPopupViewModelBattle.EventCost = result5;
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

	protected PopupComponentRecommendTip RecommendTip;

	protected PopupComponentFunctionButton Button;

	protected PopupComponentInfoList InfoList;

	protected PopupComponentEventCost EventCost;

	protected PopupComponentRewardList RewardList;

	public override bool HasBtnDetail => false;

	public GridPopupViewModelBattle(MapGridData gridData, MapRogueGameInfo gameInfo)
		: base(gridData, gameInfo)
	{
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public override UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string? GetSubTxtInfo()
	{
		if (GridData.Lv == 0)
		{
			return null;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_Block_Level", (string)null), new string[1] { GridData.Lv.ToString() });
	}

	public override void RefreshBottom()
	{
		InfoList.Refresh(GridData);
		RewardList.Refresh(GridData);
	}

	public override void RefreshTop()
	{
		EventCost.Refresh(GridData);
	}

	public override void RefreshFunctional()
	{
		if (!GridData.IsExplore)
		{
			RecommendTip.SetActive(GridData.Lv != 0);
			RecommendTip.SetTextChangeColor(GameInfo.TeamLv < GridData.Lv);
			RecommendTip.SetDescriptionByTextId("RogueRes_Block_Recommend_Level", GridData.Lv.ToString());
		}
		bool flag = EventAvailable();
		Button.SetUiActive(flag);
		if (flag)
		{
			Button.SetButtonTextByTextId("RogueRes_Block_Move");
			Button.SetButtonFunction(MoveButtonFunction);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "EventCost")
		{
			return EventCost?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (configParams[0] == "goto")
		{
			UUIItem val = Button?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams[0] == "InfoList")
		{
			UUIItem val2 = InfoList?.GetRootItem();
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}
}
