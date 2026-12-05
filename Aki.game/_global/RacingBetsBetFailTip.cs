using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsBetFailTip : UiViewBase
{
	private enum EComponent
	{
		RankText,
		DangoIcon,
		CostResultText,
		CurrencyIcon,
		BetRewardItem,
		ConfirmButton,
		ReplayButton,
		WinnerDangoIcon,
		WinnerDangoText,
		MatchNameText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsBetFailTip _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBetFailTip racingBetsBetFailTip = _003C_003E4__this;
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
						goto IL_00ef;
					}
					val2 = ((UiPanelBase)racingBetsBetFailTip).OnBeforeStartAsync();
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
				racingBetsBetFailTip.BetRewardItem = new RacingBetsCostItem();
				RacingBetsCostItem? betRewardItem = racingBetsBetFailTip.BetRewardItem;
				UUIItem? item = racingBetsBetFailTip.GetItem(4);
				val2 = betRewardItem.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_00ef;
				IL_00ef:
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

	private int LegMatchId;

	private RacingBetsCostItem? BetRewardItem;

	public RacingBetsBetFailTip(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIArtText)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickConfirmButton)),
			(6, new Action(OnClickReplayButton))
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

	protected override void OnBeforeShow()
	{
		object? openParam = OpenParam;
		RacingBetLegMatchResultNotify val = (RacingBetLegMatchResultNotify)((openParam is RacingBetLegMatchResultNotify) ? openParam : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsFailTip OnBeforeShow matchResult is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData != null)
		{
			RacingBetsLegMatchData legMatchData = racingBetsSeasonData.GetLegMatchData(val.LegMatchId);
			LegMatchId = val.LegMatchId;
			UUIArtText? artText = GetArtText(0);
			if (artText != null)
			{
				artText.SetText(val.BetDangoRank.ToString());
			}
			int racingBetConversionRate = RacingBetsConfig.Instance.GetRacingBetConversionRate(val.BetDangoRank);
			int currencyItemId = racingBetsSeasonData.GetCurrencyItemId();
			ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(currencyItemId);
			if (itemConfig != null)
			{
				SetTextureShowUntilLoaded(itemConfig.Icon, GetTexture(3));
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{val.BetCount} x {racingBetConversionRate / 100}", true);
			}
			BetRewardItem?.RefreshUi(currencyItemId, val.Reward);
			DangoData dangoData = DangoManager.Instance.GetDangoData(val.BetDangoId);
			DangoData dangoData2 = DangoManager.Instance.GetDangoData(val.WinnerDangoId);
			SetTextureShowUntilLoaded(dangoData2.IconAttack, GetTexture(7));
			SetTextureShowUntilLoaded(dangoData.IconDamageLarge, GetTexture(1));
			UUIText? text2 = GetText(9);
			if (text2 != null)
			{
				text2.ShowTextNew(legMatchData?.Name ?? "");
			}
		}
	}

	private void OnClickConfirmButton()
	{
		CloseMe();
	}

	private void OnClickReplayButton()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData != null && racingBetsSeasonData.GetLegMatchData(LegMatchId) != null)
		{
			RacingBetsController.Instance.RacingBetMatchActionRequest(racingBetsSeasonData.Id, LegMatchId);
			CloseMe();
		}
	}
}
