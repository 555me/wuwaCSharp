using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsBettingView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewCameraBehavior
{
	private class EComponent
	{
		public const int DangoNameText = 0;

		public const int DangoSkillText = 1;

		public const int DangoLayout = 2;

		public const int LegMatchName = 3;

		public const int BetPanel = 4;

		public const int BetResultPanel = 5;

		public const int CurrencyItem = 6;

		public const int CloseButton = 7;

		public const int BetsGearLayout = 8;

		public const int BetsCostItem = 9;

		public const int BetsRewardItem = 10;

		public const int BetsButton = 11;

		public const int DangoTexture = 12;

		public const int DangoName = 13;

		public const int BetsResultCostItem = 14;

		public const int BetsResultRewardItem = 15;

		public const int RemainCancelItem = 16;

		public const int RemainCancelNumText = 17;

		public const int CancelButton = 18;

		public const int BetUpdateDescText = 19;

		public const int BetUpdateTimeText = 20;

		public const int TimeText = 21;

		public const int TimeDescText = 22;

		public const int BetOddsText = 23;

		public const int NotBetOddsText = 24;

		public const int OddsTimeItem = 25;

		public const int BetInfoPanel = 26;

		public const int AbuInfoPanel = 27;

		public const int AbuDescText = 28;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitComponents_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsBettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBettingView racingBetsBettingView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					racingBetsBettingView.BetsCostItem = new RacingBetsCostItem();
					val2 = racingBetsBettingView.BetsCostItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsBettingView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a0;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021d;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0299;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033e;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0299:
					val.GetResult();
					racingBetsBettingView.BetGearLayout = new GenericLayout<RacingBetsGearItem, RacingBettingGear>((UUILayoutBase)(object)racingBetsBettingView.GetHorizontalLayout(8), racingBetsBettingView.BetsGearItemCreate);
					racingBetsBettingView.GearConfigList = RacingBetsModel.Instance.GetRacingBetsGearList();
					val2 = racingBetsBettingView.BetGearLayout.RefreshByDataAsync(racingBetsBettingView.GearConfigList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_033e;
					IL_00a6:
					val.GetResult();
					racingBetsBettingView.BetsRewardItem = new RacingBetsCostItem();
					val2 = racingBetsBettingView.BetsRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsBettingView.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0123;
					IL_021d:
					val.GetResult();
					racingBetsBettingView.CommonCurrencyItem = new CommonCurrencyItem();
					val2 = racingBetsBettingView.CommonCurrencyItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsBettingView.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0299;
					IL_0123:
					val.GetResult();
					racingBetsBettingView.BetsResultCostItem = new RacingBetsCostItem();
					val2 = racingBetsBettingView.BetsResultCostItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsBettingView.GetItem(14)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_01a0;
					IL_033e:
					val.GetResult();
					racingBetsBettingView.CurSelectGearConfig = racingBetsBettingView.GearConfigList[0];
					racingBetsBettingView.BetGearLayout.SelectGridProxy(0);
					racingBetsBettingView.DangoLayout = new GenericLayout<RacingBetsDangoOddsItem, IRacingBetsDangoActorData>((UUILayoutBase)(object)racingBetsBettingView.GetHorizontalLayout(2), racingBetsBettingView.DangoItemCreate);
					val2 = racingBetsBettingView.DangoLayout.RefreshByDataAsync(racingBetsBettingView.DangoActorDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_01a0:
					val.GetResult();
					racingBetsBettingView.BetsResultRewardItem = new RacingBetsCostItem();
					val2 = racingBetsBettingView.BetsResultRewardItem.CreateThenShowByActorAsync(((UActorComponent)racingBetsBettingView.GetItem(15)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitComponents_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_021d;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsBettingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsBettingView racingBetsBettingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				}
				IRacingBetsBettingViewData viewData = racingBetsBettingView.OpenParam as IRacingBetsBettingViewData;
				if (viewData != null)
				{
					racingBetsBettingView.LegMatchData = viewData.LegMatchData;
					racingBetsBettingView.DangoActorDataList = racingBetsBettingView.LegMatchData.GetAllDangoActorDataList();
					int index = racingBetsBettingView.DangoActorDataList.FindIndex((IRacingBetsDangoActorData data) => viewData.SelectDangoId == data.DangoId);
					racingBetsBettingView.CurSelectDango = racingBetsBettingView.DangoActorDataList[index];
					racingBetsBettingView.DangoActorList = viewData.DangoActorList;
					UniTask val2 = racingBetsBettingView.InitComponents();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_010d;
				}
				Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsBettingView Invalid Param", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_010d:
				val.GetResult();
				end_IL_000e:;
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

	private bool Tickable = true;

	private IRacingBetsDangoActorData CurSelectDango;

	private Nullable CurSelectGearConfig;

	private TsUiSceneDangoActor? CurSelectDangoActor;

	private RacingBetsLegMatchData LegMatchData;

	private List<IRacingBetsDangoActorData> DangoActorDataList = new List<IRacingBetsDangoActorData>();

	private List<TsUiSceneDangoActor> DangoActorList = new List<TsUiSceneDangoActor>();

	private IReadOnlyList<RacingBettingGear> GearConfigList = new List<RacingBettingGear>();

	private RacingBetsCostItem BetsCostItem;

	private RacingBetsCostItem BetsRewardItem;

	private RacingBetsCostItem BetsResultCostItem;

	private RacingBetsCostItem BetsResultRewardItem;

	private CommonCurrencyItem CommonCurrencyItem;

	private GenericLayout<RacingBetsGearItem, RacingBettingGear> BetGearLayout;

	private GenericLayout<RacingBetsDangoOddsItem, IRacingBetsDangoActorData> DangoLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIText)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIText)),
			(20, typeof(UUIText)),
			(21, typeof(UUIText)),
			(22, typeof(UUIText)),
			(23, typeof(UUIText)),
			(24, typeof(UUIText)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickCloseButton)),
			(11, new Action(OnClickBetsButton)),
			(18, new Action(OnClickCancelBetsButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitComponents_003Ed__19))]
	private UniTask InitComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitComponents_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitComponents_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)CurSelectDango.DangoCamera, viewId, operationType);
	}

	protected override void OnBeforeShow()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int num = DangoActorDataList.FindIndex((IRacingBetsDangoActorData data) => data == CurSelectDango);
		DangoLayout.SelectGridProxy(num);
		CurSelectDangoActor = DangoActorList[num];
		FadeAllDangoActor(DangoActorList, num, isFadeIn: true);
		RefreshUi(LegMatchData, CurSelectDango, CurSelectGearConfig.Value);
		RefreshCurrencyItem();
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsController.Instance.TryRegisterNextDangoOddsUpdateRequest(racingBetsSeasonData);
		RacingBetsController.Instance.RacingBetsUpdateOddsRequest(0f);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsPlayerInfoUpdate, (Action)OnRacingBetsPlayerInfoUpdate);
		EventSystem.Instance.Add<int, bool>(EEventName.OnRacingBetsBettingInfoUpdate, OnRacingBetsBettingInfoUpdate);
	}

	protected override void OnTick(float delta)
	{
		if (Tickable)
		{
			if (LegMatchData.GetLegMatchState() == ERacingBetsLegMatchState.BettingPeriod)
			{
				RefreshOddsTimeText(LegMatchData);
				RefreshBetRemindTimeText();
			}
			else
			{
				Tickable = false;
				ShowCloseConfirmBox();
			}
		}
	}

	private void RefreshUi(RacingBetsLegMatchData legMatchData, IRacingBetsDangoActorData dangoActorData, RacingBettingGear gearConfig)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (dangoActorData.IsAbuDango)
		{
			GetItem(26).SetUIActive(false);
			GetItem(27).SetUIActive(true);
		}
		else
		{
			GetItem(26).SetUIActive(true);
			GetItem(27).SetUIActive(false);
			if (legMatchData.HasBetting)
			{
				RefreshBetsResultPanel(legMatchData, dangoActorData);
				GetItem(5).SetUIActive(true);
				GetItem(4).SetUIActive(false);
			}
			else
			{
				RefreshBetsPanel(legMatchData, dangoActorData, gearConfig);
				GetItem(4).SetUIActive(true);
				GetItem(5).SetUIActive(false);
			}
		}
		DangoData dangoData = DangoManager.Instance.GetDangoData(dangoActorData.DangoId);
		GetText(0).ShowTextNew(dangoData.NameKey);
		UUIText? text = GetText(1);
		Nullable skillConfig = dangoData.GetSkillConfig();
		object obj;
		if (!skillConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoSkill valueOrDefault = skillConfig.GetValueOrDefault();
			obj = valueOrDefault.Desc;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		GetText(3).ShowTextNew(legMatchData.Name);
		GetItem(16).SetUIActive(false);
		RefreshOddsTimeText(legMatchData);
		foreach (RacingBetsDangoOddsItem layoutItem in DangoLayout.GetLayoutItemList())
		{
			layoutItem.RefreshOddsDango(legMatchData.BetDangoId);
		}
		GetText(22).ShowTextNew("Dango_MainPage_StatusTime_Bet");
		RefreshBetRemindTimeText();
	}

	private void RefreshBetsPanel(RacingBetsLegMatchData legMatchData, IRacingBetsDangoActorData oddsData, RacingBettingGear gearConfig)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsSeasonData? racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		int currencyItemId = racingBetsSeasonData.GetCurrencyItemId();
		int betCostCount = racingBetsSeasonData.GetBetCostCount(gearConfig);
		BetsCostItem.RefreshUi(currencyItemId, betCostCount);
		int count = (int)Math.Ceiling((double)(betCostCount * oddsData.Odds) / 100.0);
		BetsRewardItem.RefreshUi(currencyItemId, count);
		GetText(24).SetText($"×{oddsData.Odds / 100}", true);
	}

	private void RefreshBetsResultPanel(RacingBetsLegMatchData legMatchData, IRacingBetsDangoActorData oddsData)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		int currencyItemId = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurrencyItemId();
		DangoData dangoData = DangoManager.Instance.GetDangoData(legMatchData.BetDangoId);
		SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(12));
		GetText(13).ShowTextNew(dangoData.NameKey);
		BetsResultCostItem.RefreshUi(currencyItemId, legMatchData.BetGearCash);
		BetsResultRewardItem.RefreshUi(currencyItemId, legMatchData.GetOddsRewardCount());
		GetText(17).SetText(legMatchData.LeaveCancelNum.ToString(), true);
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(legMatchData.LeaveCancelNum > 0);
		GetText(23).SetText($"×{legMatchData.Odds / 100}", true);
	}

	private void RefreshOddsTimeText(RacingBetsLegMatchData legMatchData)
	{
		if (legMatchData.IsFinalOddsRefresh)
		{
			GetItem(25).SetUIActive(false);
			return;
		}
		GetItem(25).SetUIActive(true);
		GetText(19).ShowTextNew("Dango_BetPage_Function_NextBetRate");
		string text = TimeUtil.Instance.DateFormat7String(LegMatchData.NextOddsRateRefreshTime);
		GetText(20).SetText(text, true);
	}

	private void RefreshBetRemindTimeText()
	{
		ICountDown val = null;
		double serverTime = TimeUtil.Instance.GetServerTime();
		val = TimeUtil.Instance.GetRemainTimeDataFormat3(LegMatchData.BetsEndTime * TimeUtil.Instance.Millisecond - serverTime);
		if (val != null && val.CountDownText != null)
		{
			GetText(21).SetText(val.CountDownText, true);
		}
	}

	private void RefreshCurrencyItem()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		CommonCurrencyItem.RefreshTemp(racingBetsSeasonData.GetCurrencyItemId(), racingBetsSeasonData.GetCurrencyCount().ToString());
		CommonCurrencyItem.SetButtonActive(bActive: false);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsPlayerInfoUpdate, (Action)OnRacingBetsPlayerInfoUpdate);
		EventSystem.Instance.Remove(EEventName.OnRacingBetsBettingInfoUpdate, (Delegate)new Action<int, bool>(OnRacingBetsBettingInfoUpdate));
	}

	protected override void OnBeforeHide()
	{
		int exceptIndex = DangoActorDataList.FindIndex((IRacingBetsDangoActorData data) => data == CurSelectDango);
		FadeAllDangoActor(DangoActorList, exceptIndex, isFadeIn: false);
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)CurSelectDango.DangoCamera, nextViewName, closeViewId, operationType);
	}

	private void SelectDangoActor(TsUiSceneDangoActor dangoActor)
	{
		if (CurSelectDangoActor == dangoActor)
		{
			return;
		}
		if (CurSelectDangoActor != null)
		{
			TsUiSceneDangoActor selectActor = CurSelectDangoActor;
			UiModelUtil.Instance.DangoFadeIn(CurSelectDangoActor, ERoleFadeCurveDefine.RoleFadeInCurve, () =>
			{
				if (selectActor.Model != null)
				{
					UiModelUtil.Instance.SetVisible(selectActor.Model, visible: false);
				}
			});
		}
		CurSelectDangoActor = dangoActor;
		if (CurSelectDangoActor.Model != null)
		{
			UiModelUtil.Instance.SetVisible(CurSelectDangoActor.Model, visible: true);
			UiModelUtil.Instance.DangoFadeOut(CurSelectDangoActor, null);
		}
	}

	private void FadeAllDangoActor(List<TsUiSceneDangoActor> dangoActorList, int exceptIndex, bool isFadeIn)
	{
		int index;
		for (index = 0; index < dangoActorList.Count; index++)
		{
			if (index == exceptIndex)
			{
				continue;
			}
			if (isFadeIn)
			{
				UiModelUtil.Instance.DangoFadeIn(dangoActorList[index], ERoleFadeCurveDefine.RoleFadeInCurve, () =>
				{
					if (dangoActorList[index].Model != null)
					{
						UiModelUtil.Instance.SetVisible(dangoActorList[index].Model, visible: false);
					}
				});
			}
			else if (dangoActorList[index].Model != null)
			{
				UiModelUtil.Instance.SetVisible(dangoActorList[index].Model, visible: true);
				UiModelUtil.Instance.DangoFadeOut(dangoActorList[index], null);
			}
		}
	}

	private void ShowCloseConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RacingBetsBettingEndConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			CloseMe();
		});
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			CloseMe();
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private RacingBetsGearItem BetsGearItemCreate()
	{
		RacingBetsGearItem racingBetsGearItem = new RacingBetsGearItem();
		racingBetsGearItem.BindClickGearItemCallBack(OnClickGearItem);
		return racingBetsGearItem;
	}

	private RacingBetsDangoOddsItem DangoItemCreate()
	{
		RacingBetsDangoOddsItem racingBetsDangoOddsItem = new RacingBetsDangoOddsItem();
		racingBetsDangoOddsItem.BindClickGearItemCallBack(OnClickDangoItem);
		return racingBetsDangoOddsItem;
	}

	private void OnClickGearItem(RacingBettingGear data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		CurSelectGearConfig = data;
		int gridIndex = -1;
		for (int i = 0; i < GearConfigList.Count; i++)
		{
			int id = data.Id;
			RacingBettingGear val = GearConfigList[i];
			if (id == val.Id)
			{
				gridIndex = i;
				break;
			}
		}
		BetGearLayout.SelectGridProxy(gridIndex);
		RefreshBetsPanel(LegMatchData, CurSelectDango, CurSelectGearConfig.Value);
	}

	private void OnClickDangoItem(IRacingBetsDangoActorData data)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		CurSelectDango = data;
		int num = DangoActorDataList.FindIndex((IRacingBetsDangoActorData racingBetsDangoActorData) => racingBetsDangoActorData == CurSelectDango);
		DangoLayout.SelectGridProxy(num);
		RefreshUi(LegMatchData, data, CurSelectGearConfig.Value);
		SelectDangoActor(DangoActorList[num]);
		UiCameraModel.Instance.PushCameraHandleByHandleName(CurSelectDango.DangoCamera);
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private void OnClickBetsButton()
	{
		if (CurSelectDango.IsAbuDango)
		{
			Log.Instance.Warn((ELogModule)242, (ELogAuthor)79, "阿布团子不能下注", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RacingBetsBettingConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
			int betCostCount = racingBetsSeasonData.GetBetCostCount(CurSelectGearConfig.Value);
			RacingBetsController instance = RacingBetsController.Instance;
			int id = racingBetsSeasonData.Id;
			RacingBetsLegMatchData legMatchData = LegMatchData;
			int dangoId = CurSelectDango.DangoId;
			RacingBettingGear value = CurSelectGearConfig.Value;
			instance.RacingBetsGearRequest(id, legMatchData, dangoId, value.Id, betCostCount);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickCancelBetsButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RacingBetsCancelBettingConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
			RacingBetsController.Instance.RacingBetsGearRefundRequest(racingBetsSeasonData.Id, LegMatchData, LegMatchData.BetDangoId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnRacingBetsPlayerInfoUpdate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RefreshUi(LegMatchData, CurSelectDango, CurSelectGearConfig.Value);
	}

	private void OnRacingBetsBettingInfoUpdate(int dangoId, bool isBetting)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		RefreshUi(LegMatchData, CurSelectDango, CurSelectGearConfig.Value);
		DangoData dangoData = DangoManager.Instance.GetDangoData(CurSelectDango.DangoId);
		Dango value;
		if (isBetting)
		{
			CurSelectDangoActor?.SetState(EDangoState.ActionPerform, 1f);
			AudioSystem instance = AudioSystem.Instance;
			value = dangoData.DangoConfig.Value;
			instance.PostEvent(value.CheerAudio);
		}
		else if (dangoId == CurSelectDango.DangoId)
		{
			CurSelectDangoActor?.SetState(EDangoState.ActionPerform, 4f);
			AudioSystem instance2 = AudioSystem.Instance;
			value = dangoData.DangoConfig.Value;
			instance2.PostEvent(value.DeathAudio);
		}
	}
}
