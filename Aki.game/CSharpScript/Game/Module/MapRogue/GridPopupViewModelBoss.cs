using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridPopupViewModelBoss : GridPopupViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GridPopupViewModelBoss _003C_003E4__this;

		private Awaiter<PopupComponentRecommendTip> _003C_003Eu__1;

		private Awaiter<PopupComponentFunctionButton> _003C_003Eu__2;

		private Awaiter<PopupComponentEventCost> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GridPopupViewModelBoss gridPopupViewModelBoss = _003C_003E4__this;
			try
			{
				Awaiter<PopupComponentRecommendTip> val3;
				Awaiter<PopupComponentFunctionButton> val2;
				Awaiter<PopupComponentEventCost> val;
				PopupComponentFunctionButton result;
				PopupComponentRecommendTip result2;
				switch (num)
				{
				default:
					val3 = gridPopupViewModelBoss.View.InitRecommendTip().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentRecommendTip>, _003CInit_003Ed__6>(ref val3, ref this);
						return;
					}
					goto IL_007e;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ee:
					result = val2.GetResult();
					gridPopupViewModelBoss.Button = result;
					val = gridPopupViewModelBoss.View.InitEventCost().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentEventCost>, _003CInit_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_007e:
					result2 = val3.GetResult();
					gridPopupViewModelBoss.RecommendTip = result2;
					val2 = gridPopupViewModelBoss.View.InitComponentButton().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentFunctionButton>, _003CInit_003Ed__6>(ref val2, ref this);
						return;
					}
					goto IL_00ee;
				}
				PopupComponentEventCost result3 = val.GetResult();
				gridPopupViewModelBoss.EventCost = result3;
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

	protected PopupComponentEventCost EventCost;

	public override bool HasBtnDetail => true;

	public GridPopupViewModelBoss(MapGridData gridData, MapRogueGameInfo gameInfo)
		: base(gridData, gameInfo)
	{
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public override UniTask Init()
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

	public override string? GetSubTxtInfo()
	{
		if (GridData.Lv == 0)
		{
			return null;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RogueRes_Block_Level", (string)null), new string[1] { GridData.Lv.ToString() });
	}

	public override void RefreshTop()
	{
		EventCost.Refresh(GridData);
	}

	public override void RefreshFunctional()
	{
		RecommendTip.SetActive(GridData.Lv != 0);
		RecommendTip.SetTextChangeColor(GameInfo.TeamLv < GridData.Lv);
		RecommendTip.SetDescriptionByTextId("RogueRes_Block_Recommend_Level", GridData.Lv.ToString());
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
			return Button?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
