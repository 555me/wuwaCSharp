using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridPopupViewModelEvent : GridPopupViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GridPopupViewModelEvent _003C_003E4__this;

		private Awaiter<PopupComponentRecommendTip> _003C_003Eu__1;

		private Awaiter<PopupComponentFunctionButton> _003C_003Eu__2;

		private Awaiter<PopupComponentInfoList> _003C_003Eu__3;

		private Awaiter<PopupComponentEventCost> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GridPopupViewModelEvent gridPopupViewModelEvent = _003C_003E4__this;
			try
			{
				Awaiter<PopupComponentRecommendTip> val4;
				Awaiter<PopupComponentFunctionButton> val3;
				Awaiter<PopupComponentInfoList> val2;
				Awaiter<PopupComponentEventCost> val;
				PopupComponentInfoList result;
				PopupComponentFunctionButton result2;
				PopupComponentRecommendTip result3;
				switch (num)
				{
				default:
					if (!gridPopupViewModelEvent.GridData.IsExplore)
					{
						val4 = gridPopupViewModelEvent.View.InitRecommendTip().GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentRecommendTip>, _003CInit_003Ed__7>(ref val4, ref this);
							return;
						}
						goto IL_008f;
					}
					goto IL_009e;
				case 0:
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				case 3:
					{
						val = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0171:
					result = val2.GetResult();
					gridPopupViewModelEvent.InfoList = result;
					val = gridPopupViewModelEvent.View.InitEventCost().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__4 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentEventCost>, _003CInit_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_00ff:
					result2 = val3.GetResult();
					gridPopupViewModelEvent.Button = result2;
					val2 = gridPopupViewModelEvent.View.InitInfoList().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentInfoList>, _003CInit_003Ed__7>(ref val2, ref this);
						return;
					}
					goto IL_0171;
					IL_008f:
					result3 = val4.GetResult();
					gridPopupViewModelEvent.RecommendTip = result3;
					goto IL_009e;
					IL_009e:
					val3 = gridPopupViewModelEvent.View.InitComponentButton().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PopupComponentFunctionButton>, _003CInit_003Ed__7>(ref val3, ref this);
						return;
					}
					goto IL_00ff;
				}
				PopupComponentEventCost result4 = val.GetResult();
				gridPopupViewModelEvent.EventCost = result4;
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

	public override bool HasBtnDetail => false;

	public GridPopupViewModelEvent(MapGridData gridData, MapRogueGameInfo gameInfo)
		: base(gridData, gameInfo)
	{
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public override UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void RefreshTop()
	{
		EventCost.Refresh(GridData);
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
			return Button?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (configParams[0] == "InfoList")
		{
			UUIItem val = InfoList?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
