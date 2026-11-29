using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeInstanceBtnPanel : UiPanelBase
{
	private class ERoguelikeInstanceBtnPanelDefine
	{
		public const int BtnSkillTree = 0;

		public const int BtnShop = 1;

		public const int TxtShopTime = 2;

		public const int TxtShopPoint = 3;

		public const int SpriteProgress = 4;

		public const int SkillTreeRedItem = 5;

		public const int ShopRedItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (RoguelikeModel.Instance.CheckRogueIsOpen())
				{
					RogueSeasonData val2 = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
					if (val2 != null)
					{
						UniTask val3 = RoguelikeController.Instance.RoguelikeTalentInfoRequest(val2.SeasonId);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0096;
					}
				}
				goto end_IL_0007;
				IL_0096:
				val.GetResult();
				end_IL_0007:;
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

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnShopClick));
		num++;
		span2[num] = (0, new Action(OnBtnSkillTreeClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Refresh();
	}

	protected override void OnBeforeShow()
	{
		BindRedDot();
	}

	protected override void OnAfterHide()
	{
		UnBindRedDot();
	}

	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RogueSkillUnlock, GetItem(5));
		RedDotController.Instance.BindRedDot(ERedDotName.RoguelikeShop, GetItem(6));
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RogueSkillUnlock, GetItem(5));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RoguelikeShop, GetItem(6));
	}

	private void OnBtnShopClick()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val != null)
		{
			Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
			PayShopViewData payShopViewData = new PayShopViewData();
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			ref int reference = ref span[index];
			RogueSeason value = rogueSeasonConfigById.Value;
			reference = value.ShopId;
			payShopViewData.ShowShopIdList = list;
			value = rogueSeasonConfigById.Value;
			payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)value.ShopId;
			RoguelikeModel.Instance.RecordRoguelikeShopRedDot();
			PayShopController.Instance.OpenPayShopView(payShopViewData);
		}
	}

	private void OnBtnSkillTreeClick()
	{
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val != null)
		{
			RoguelikeController.Instance.OpenRoguelikeSkillView(val.SeasonId);
		}
	}

	public void Refresh()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val != null)
		{
			Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
			int num;
			if (!paramConfigBySeasonId.HasValue)
			{
				num = 1;
			}
			else
			{
				RogueParam valueOrDefault = paramConfigBySeasonId.GetValueOrDefault();
				num = valueOrDefault.WeekTokenMaxCount;
			}
			int num2 = num;
			float fillAmount = (float)val.TokenItemCount / (float)num2;
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				sprite.SetFillAmount(fillAmount);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Roguelike_ActivityMain_Score", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { val.TokenItemCount, num2 }));
		}
		double time = (double)RoguelikeModel.Instance.TempCountdown.GetValueOrDefault() - TimeUtil.Instance.GetServerTime();
		IRemainTime val2 = TimeUtil.Instance.CalculateRemainingTime(time, (ETimeType)1);
		if (val2 != null)
		{
			LguiUtil.Instance.SetLocalText(GetText(2), val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
		}
	}
}
