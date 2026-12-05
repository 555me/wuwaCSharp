using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NpcPerformSystemUiState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null) : NpcPerformBaseState(owner, state, stateMachine)
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__62_0;

		public static Action<UAnimMontage?, bool> _003C_003E9__62_1;

		internal void _003CPlayDollFlowAndMontage_003Eb__62_0(float _)
		{
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDeliveryFinish, p1: true);
		}

		internal void _003CPlayDollFlowAndMontage_003Eb__62_1(UAnimMontage? montage, bool bInterrupted)
		{
			if (!bInterrupted)
			{
				EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDeliveryFinish, p1: true);
			}
		}
	}

	private const int STAND_BY_MONTAGE_CD = 20;

	private const int SWITCH_MONATGE_CD = 2000;

	private NpcShopPerformParams? ShopParams;

	private ENpcUiInteractType NpcUiInteractType = (ENpcUiInteractType)2;

	private EUiViewName? UiViewName;

	private bool IsViewOpening;

	private int ShopId;

	private NpcPerformSequence? NpcPerformSequence;

	private readonly List<DisableEntityInfo> DisableEntities = new List<DisableEntityInfo>();

	private double StandByMontageCd;

	private double StandByMontageStartTimeStamp;

	private double ShopSuccessCd = -0.0;

	private double ShopSuccessStartTimeStamp = -0.0;

	private double BuySuccessNpcDialogueTimeInterval;

	private double CanPlayBuySuccessTimeStamp;

	private double LastPlaySwitchMontageTime;

	private readonly Dictionary<EUiViewName, EPlotLowLevelPosition> PlotPositionMap = new Dictionary<EUiViewName, EPlotLowLevelPosition>();

	public EUiViewName? SystemUiViewName
	{
		get
		{
			return UiViewName;
		}
		set
		{
			UiViewName = value;
		}
	}

	public int BoardId
	{
		get
		{
			return ShopId;
		}
		set
		{
			ShopId = value;
		}
	}

	protected override void OnCreate(IEntityArgs? args)
	{
		base.OnCreate(args);
		NpcPerformComponent p = args.GetP1<NpcPerformComponent>();
		if (((p != null) ? p.ShowOnUiInteract : null) != null)
		{
			InitShopPerformParams(p.ShowOnUiInteract);
			PlotPositionMap[EUiViewName.MingSuView] = EPlotLowLevelPosition.Right;
		}
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PerformComp?.SightTarget(OneOf<BaseActorComponent, Vector, AActor>.op_Implicit((AActor)(object)CameraController.Instance.MainModel.WidgetCamera.DisplayComponent.CineCamera), EStareActionType.SystemUI);
		if (UiViewName.HasValue && !(UiViewName == EUiViewName.ForgingRootView))
		{
			ShopParams?.TryLoadAllMontage();
			if (UiManager.Instance.IsViewShow(UiViewName.Value))
			{
				IsViewOpening = true;
			}
			else
			{
				IsViewOpening = false;
				EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
			}
			AddEvents();
			SetForcedLod(forcedLod: true);
			TryPlayEnterMontage();
			TryPlayEnterFlow();
			InitCoolDown();
		}
	}

	protected override void OnUpdate(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)NpcUiInteractType != 2 && (int)NpcUiInteractType != 3)
		{
			PlayStandByMontage();
		}
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		SetForcedLod(forcedLod: false);
		SetNpcAndChildEnable();
		PerformComp?.SightTarget(null, EStareActionType.SystemUI);
	}

	protected override void OnDestroy()
	{
		RemoveEvents();
		if (NpcPerformSequence != null)
		{
			NpcPerformSequence.Destroy();
			NpcPerformSequence = null;
		}
		DisableEntities.Clear();
	}

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		return fromState != ENpcPerformState.Destroy;
	}

	private void InitShopPerformParams(INpcUiInteractType config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		NpcUiInteractType = config.Type;
		ShopParams = new NpcShopPerformParams();
		INpcUiInteractOnAntiqueShop val = (INpcUiInteractOnAntiqueShop)(object)((config is INpcUiInteractOnAntiqueShop) ? config : null);
		if (val == null)
		{
			INpcUiInteractOnChengXiaoShanShop val2 = (INpcUiInteractOnChengXiaoShanShop)(object)((config is INpcUiInteractOnChengXiaoShanShop) ? config : null);
			if (val2 == null)
			{
				INpcUiInteractOnGramophone val3 = (INpcUiInteractOnGramophone)(object)((config is INpcUiInteractOnGramophone) ? config : null);
				if (val3 == null)
				{
					if (config is INpcUiInteractOnHandInItem)
					{
						return;
					}
					INpcUiInteractOnShop val4 = (INpcUiInteractOnShop)(object)((config is INpcUiInteractOnShop) ? config : null);
					if (val4 == null)
					{
						INpcUiInteractOnShopNew val5 = (INpcUiInteractOnShopNew)(object)((config is INpcUiInteractOnShopNew) ? config : null);
						if (val5 == null)
						{
							INpcUiInteractOnSoundBox3 val6 = (INpcUiInteractOnSoundBox3)(object)((config is INpcUiInteractOnSoundBox3) ? config : null);
							if (val6 == null)
							{
								INpcUiInteractOnSunSpirit val7 = (INpcUiInteractOnSunSpirit)(object)((config is INpcUiInteractOnSunSpirit) ? config : null);
								if (val7 == null)
								{
									INpcUiInteractOnSoundBox35 val8 = (INpcUiInteractOnSoundBox35)(object)((config is INpcUiInteractOnSoundBox35) ? config : null);
									if (val8 == null)
									{
										INpcUiInteractOnVillageInfr val9 = (INpcUiInteractOnVillageInfr)(object)((config is INpcUiInteractOnVillageInfr) ? config : null);
										if (val9 == null)
										{
											INpcUiInteractOnDollGrabDelivery val10 = (INpcUiInteractOnDollGrabDelivery)(object)((config is INpcUiInteractOnDollGrabDelivery) ? config : null);
											if (val10 != null)
											{
												ShopParams.FirstDollMontageInfo = new NpcSystemUiMontageInfo(val10.OnFirstAchievementPerform.EventMontage);
												ShopParams.FirstDollMontageInfo.Duration = val10.OnFirstAchievementPerform.PerformDuration;
												ShopParams.SubsequentDollMontageInfo = new NpcSystemUiMontageInfo(val10.OnSubsequentAchievementPerform.EventMontage);
												ShopParams.SubsequentDollMontageInfo.Duration = val10.OnSubsequentAchievementPerform.PerformDuration;
												ShopParams.FirstDollPartMontageInfo = new NpcSystemUiMontageInfo(val10.OnNeverAchievementPerform.EventMontage);
												ShopParams.FirstDollPartMontageInfo.Duration = val10.OnNeverAchievementPerform.PerformDuration;
												ShopParams.SubsequentDollPartMontageInfo = new NpcSystemUiMontageInfo(val10.OnAlreadyAchievementPerform.EventMontage);
												ShopParams.SubsequentDollPartMontageInfo.Duration = val10.OnAlreadyAchievementPerform.PerformDuration;
												ShopParams.FirstDollFlow = val10.OnFirstAchievementPerform.Flow;
												ShopParams.SubsequentDollFlow = val10.OnSubsequentAchievementPerform.Flow;
												ShopParams.FirstDollPartFlow = val10.OnNeverAchievementPerform.Flow;
												ShopParams.SubsequentDollPartFlow = val10.OnAlreadyAchievementPerform.Flow;
											}
										}
										else
										{
											ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val9.EnterMontage);
											ShopParams.DeliverSuccessMontageInfo = new NpcSystemUiMontageInfo(val9.DeliverSuccessMontage);
											ShopParams.CompleteMontageInfo = new NpcSystemUiMontageInfo(val9.CompleteMontage);
											ShopParams.EnterFlow = val9.EnterFlow;
											ShopParams.DeliverSuccessFlow = val9.DeliverSuccessFlow;
											ShopParams.CompleteFlow = val9.CompleteFlow;
										}
									}
									else
									{
										ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val8.EnterMontage);
										ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val8.StandByMontage);
										ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val8.ShopSuccessMontage);
										ShopParams.EnterFlow = val8.EnterFlow;
										ShopParams.ShopSuccessFlow = val8.ShopSuccessFlow;
										ShopParams.ShopFailedFlow = val8.ShopFailedFlow;
										ShopParams.UpgradeFlow = val8.UpgradeFlow;
										ShopParams.UpgradeSequencePath = val8.UpgradeSequence;
										ShopParams.ShowNpcWhilePlayingSequence = false;
										IMontageConfig exitMontage = val8.ExitMontage;
										IMontageAsset val11 = (IMontageAsset)(object)((exitMontage is IMontageAsset) ? exitMontage : null);
										if (val11 != null)
										{
											ShopParams.ExitMontageInfo = new NpcSystemUiMontageInfo(val11.Asset);
										}
									}
								}
								else
								{
									ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val7.EnterMontage);
									ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val7.StandByMontage);
									ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val7.ShopSuccessMontage);
									ShopParams.EnterFlow = val7.EnterFlow;
									ShopParams.ShopSuccessFlow = val7.ShopSuccessFlow;
									ShopParams.ShopFailedFlow = val7.ShopFailedFlow;
									ShopParams.UpgradeFlow = val7.UpgradeFlow;
									ShopParams.UpgradeSequencePath = val7.UpgradeSequence;
									ShopParams.ShowNpcWhilePlayingSequence = false;
									IMontageConfig exitMontage2 = val7.ExitMontage;
									IMontageAsset val12 = (IMontageAsset)(object)((exitMontage2 is IMontageAsset) ? exitMontage2 : null);
									if (val12 != null)
									{
										ShopParams.ExitMontageInfo = new NpcSystemUiMontageInfo(val12.Asset);
									}
								}
							}
							else
							{
								ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val6.EnterMontage);
								ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val6.StandByMontage);
								ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val6.ShopSuccessMontage);
								ShopParams.EnterFlow = val6.EnterFlow;
								ShopParams.ShopSuccessFlow = val6.ShopSuccessFlow;
								ShopParams.ShopFailedFlow = val6.ShopFailedFlow;
								ShopParams.UpgradeFlow = val6.UpgradeFlow;
								ShopParams.UpgradeSequencePath = val6.UpgradeSequence;
								ShopParams.ShowNpcWhilePlayingSequence = false;
								IMontageConfig exitMontage3 = val6.ExitMontage;
								IMontageAsset val13 = (IMontageAsset)(object)((exitMontage3 is IMontageAsset) ? exitMontage3 : null);
								if (val13 != null)
								{
									ShopParams.ExitMontageInfo = new NpcSystemUiMontageInfo(val13.Asset);
								}
							}
						}
						else
						{
							ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val5.EnterMontage);
							ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val5.StandByMontage);
							ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val5.ShopSuccessMontage);
							ShopParams.EnterFlow = val5.EnterFlow;
							ShopParams.ShopSuccessFlow = val5.ShopSuccessFlow;
							ShopParams.ShopFailedFlow = val5.ShopFailedFlow;
							ShopParams.ShowNpcWhilePlayingSequence = false;
						}
					}
					else
					{
						ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val4.EnterMontage);
						ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val4.StandByMontage);
						ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val4.ShopSuccessMontage);
						ShopParams.EnterFlow = val4.EnterFlow;
						ShopParams.ShopSuccessFlow = val4.ShopSuccessFlow;
						ShopParams.ShopFailedFlow = val4.ShopFailedFlow;
						ShopParams.ShowNpcWhilePlayingSequence = false;
					}
				}
				else
				{
					ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val3.EnterMontage);
					ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val3.StandByMontage);
					ShopParams.SwitchMusicMontageInfo = new NpcSystemUiMontageInfo(val3.SwitchMusicMontage);
					ShopParams.ExitMontageInfo = new NpcSystemUiMontageInfo(val3.ExitMontage);
					ShopParams.EnterFlow = val3.EnterFlow;
					ShopParams.ShopSuccessFlow = val3.SuccessFlow;
					ShopParams.ShopFailedFlow = val3.FailedFlow;
				}
			}
			else
			{
				ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val2.EnterMontage);
				ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val2.StandByMontage);
				ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val2.ShopSuccessMontage);
				ShopParams.EnterFlow = val2.EnterFlow;
				ShopParams.ShopSuccessFlow = val2.ShopSuccessFlow;
				ShopParams.ShopFailedFlow = val2.ShopFailedFlow;
				ShopParams.UpgradeSequencePath = val2.UpgradeSequence;
				ShopParams.FinishDeliverySequence = val2.FinishDeliverySequence;
				ShopParams.ShowNpcWhilePlayingSequence = val2.ShowNpcWhilePlayingSequence == true;
			}
		}
		else
		{
			ShopParams.EnterMontageInfo = new NpcSystemUiMontageInfo(val.EnterMontage);
			ShopParams.StandByMontageInfo = new NpcSystemUiMontageInfo(val.StandByMontage);
			ShopParams.ShopSuccessMontageInfo = new NpcSystemUiMontageInfo(val.ShopSuccessMontage);
			ShopParams.EnterFlow = val.EnterFlow;
			ShopParams.ShopSuccessFlow = val.ShopSuccessFlow;
			ShopParams.ShopFailedFlow = val.ShopFailedFlow;
			ShopParams.UpgradeSequencePath = val.UpgradeSequence;
			ShopParams.ShowNpcWhilePlayingSequence = false;
		}
	}

	private void TryPlayEnterMontage()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		if (!NpcSystemUiMontageInfo.IsPathValid(ShopParams?.EnterMontageInfo?.Path) || !UiViewName.HasValue || !IsViewOpening)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
		buffer[1] = ("ViewName", UiViewName);
		instance.Info((ELogModule)186, (ELogAuthor)37, "[NpcPerformSystemUiState]当打开界面时,播放进入界面的动作 EnterMontage", (ReadOnlySpan<(string, object)>)buffer);
		bool? isLoop = (((int)NpcUiInteractType == 2 || (int)NpcUiInteractType == 3) ? ((bool?)null) : new bool?(false));
		PlayMontage(new IPlayMontageParam
		{
			MontagePath = ShopParams.EnterMontageInfo.Path,
			IsLoop = isLoop,
			AnimStateParam = ShopParams.EnterMontageInfo.State,
			OnPlayCallback = (UAnimMontage? montage) =>
			{
				if (!IsViewOpening)
				{
					NpcShopPerformParams? shopParams = ShopParams;
					if (shopParams != null)
					{
						NpcSystemUiMontageInfo? enterMontageInfo = shopParams.EnterMontageInfo;
						bool? flag;
						if (enterMontageInfo == null)
						{
							flag = null;
						}
						else
						{
							UAnimMontage? asset = enterMontageInfo.Asset;
							flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
						}
						bool? flag2 = flag;
						if (flag2 == true)
						{
							StopMontage(new IStopMontageParam
							{
								Montage = ShopParams.EnterMontageInfo.Asset
							});
						}
					}
				}
			}
		});
	}

	private void TryPlayEnterFlow()
	{
		if (ShopParams?.EnterFlow != null && UiViewName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			buffer[1] = ("ViewName", UiViewName);
			buffer[2] = ("FlowId", ShopParams.EnterFlow.FlowId);
			instance.Info((ELogModule)186, (ELogAuthor)37, "[NpcPerformSystemUiState]当打开界面时,播放进入界面的D级剧情 EnterFlow", (ReadOnlySpan<(string, object)>)buffer);
			StartFlow(ShopParams.EnterFlow, UiViewName.Value, canBeAbandoned: false);
		}
	}

	private void InitCoolDown()
	{
		BuySuccessNpcDialogueTimeInterval = ConfigCommonParamById.GetIntConfig("BuySuccessNpcDialogueTimeInterval").GetValueOrDefault();
		StandByMontageStartTimeStamp = Time.Instance.WorldTimeSeconds;
		StandByMontageCd = ((UiManager.Instance.IsViewOpen(EUiViewName.PupuVillageItemView) || UiManager.Instance.IsViewOpen(EUiViewName.PhonographView)) ? 1f : 20f);
		ShopSuccessStartTimeStamp = Time.Instance.WorldTimeSeconds;
		ShopSuccessCd = 0.0;
	}

	private void ResetCoolDown()
	{
		LastPlaySwitchMontageTime = 0.0;
		StandByMontageStartTimeStamp = 0.0;
		StandByMontageCd = 0.0;
		ShopSuccessCd = 0.0;
		ShopSuccessStartTimeStamp = 0.0;
	}

	private void FinishUiOpenPerformance()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		RemoveEvents();
		if ((int)NpcUiInteractType == 2 || (int)NpcUiInteractType == 3)
		{
			NpcShopPerformParams? shopParams = ShopParams;
			if (shopParams != null)
			{
				NpcSystemUiMontageInfo? enterMontageInfo = shopParams.EnterMontageInfo;
				bool? flag;
				if (enterMontageInfo == null)
				{
					flag = null;
				}
				else
				{
					UAnimMontage? asset = enterMontageInfo.Asset;
					flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
				}
				bool? flag2 = flag;
				if (flag2 == true)
				{
					PlayMontage(new IPlayMontageParam
					{
						MontageAsset = ShopParams.EnterMontageInfo.Asset,
						InSectionToStartMontageAt = CharacterNameDefines.Instance.END_SECTION,
						AnimStateParam = ShopParams.EnterMontageInfo.State
					});
				}
			}
		}
		SetNpcAndChildEnable();
		IsViewOpening = false;
		UiViewName = null;
		ResetCoolDown();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<int, int>(EEventName.BoughtItem, OnBuySuccess);
		EventSystem.Instance.Add(EEventName.OnSubmitItemSuccess, (Action)OnSubmitItemSuccess);
		EventSystem.Instance.Add(EEventName.OnSubmitItemFail, (Action)OnSubmitItemFail);
		EventSystem.Instance.Add(EEventName.OnSubmitItemLevelUp, (Action)OnSubmitItemLevelUp);
		EventSystem.Instance.Add(EEventName.OnSubmitItemLevelMax, (Action)OnSubmitItemLevelMax);
		EventSystem.Instance.Add(EEventName.OnPhonographSwitchMusic, (Action)OnPhonographSwitchMusic);
		EventSystem.Instance.Add(EEventName.OnExitNpcInteract, (Action)OnExitNpcInteract);
		EventSystem.Instance.Add(EEventName.VillageDeliverySuccess, (Action)OnVillageDeliverySuccess);
		EventSystem.Instance.Add(EEventName.VillageCompleteDelivery, (Action)OnVillageCompleteDelivery);
		EventSystem.Instance.Add<bool, bool>(EEventName.OnDollGrabMachineDelivery, OnDollGrabMachineDelivery);
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.OpenView, OnOpenView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		}
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
		if (EventSystem.Instance.Has<int, int>(EEventName.BoughtItem, OnBuySuccess))
		{
			EventSystem.Instance.Remove<int, int>(EEventName.BoughtItem, OnBuySuccess);
		}
		if (EventSystem.Instance.Has(EEventName.OnSubmitItemSuccess, OnSubmitItemSuccess))
		{
			EventSystem.Instance.Remove(EEventName.OnSubmitItemSuccess, (Action)OnSubmitItemSuccess);
		}
		if (EventSystem.Instance.Has(EEventName.OnSubmitItemFail, OnSubmitItemFail))
		{
			EventSystem.Instance.Remove(EEventName.OnSubmitItemFail, (Action)OnSubmitItemFail);
		}
		if (EventSystem.Instance.Has(EEventName.OnSubmitItemLevelUp, OnSubmitItemLevelUp))
		{
			EventSystem.Instance.Remove(EEventName.OnSubmitItemLevelUp, (Action)OnSubmitItemLevelUp);
		}
		if (EventSystem.Instance.Has(EEventName.OnSubmitItemLevelMax, OnSubmitItemLevelMax))
		{
			EventSystem.Instance.Remove(EEventName.OnSubmitItemLevelMax, (Action)OnSubmitItemLevelMax);
		}
		if (EventSystem.Instance.Has(EEventName.OnPhonographSwitchMusic, OnPhonographSwitchMusic))
		{
			EventSystem.Instance.Remove(EEventName.OnPhonographSwitchMusic, (Action)OnPhonographSwitchMusic);
		}
		if (EventSystem.Instance.Has(EEventName.OnExitNpcInteract, OnExitNpcInteract))
		{
			EventSystem.Instance.Remove(EEventName.OnExitNpcInteract, (Action)OnExitNpcInteract);
		}
		if (EventSystem.Instance.Has(EEventName.VillageDeliverySuccess, OnVillageDeliverySuccess))
		{
			EventSystem.Instance.Remove(EEventName.VillageDeliverySuccess, (Action)OnVillageDeliverySuccess);
		}
		if (EventSystem.Instance.Has(EEventName.VillageCompleteDelivery, OnVillageCompleteDelivery))
		{
			EventSystem.Instance.Remove(EEventName.VillageCompleteDelivery, (Action)OnVillageCompleteDelivery);
		}
		if (EventSystem.Instance.Has<bool, bool>(EEventName.OnDollGrabMachineDelivery, OnDollGrabMachineDelivery))
		{
			EventSystem.Instance.Remove<bool, bool>(EEventName.OnDollGrabMachineDelivery, OnDollGrabMachineDelivery);
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!UiViewName.HasValue)
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		}
		else if (!(UiViewName != viewName))
		{
			IsViewOpening = true;
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
			TryPlayEnterMontage();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!UiViewName.HasValue)
		{
			RemoveEvents();
		}
		else if (!(UiViewName != viewName))
		{
			FinishUiOpenPerformance();
			((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.Idle);
		}
	}

	private void OnBuySuccess(int shopId, int id)
	{
		if (!UiViewName.HasValue || shopId != ShopId)
		{
			return;
		}
		PlotModel instance = PlotModel.Instance;
		if (instance.IsInPlot && instance.PlotConfig.PlotLevel == EPlotLevel.LevelD)
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[NpcPerformSystemUiState]当前正在播放D级剧情，不会再播放购买成功的D级剧情", new ReadOnlySpan<(string, object)>(("EntityId", (object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id)));
			return;
		}
		double worldTime = Time.Instance.WorldTime;
		if (worldTime < CanPlayBuySuccessTimeStamp)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("worldTime", worldTime);
			buffer[1] = ("CanPlayBuySuccessTimeStamp", CanPlayBuySuccessTimeStamp);
			buffer[2] = ("BuySuccessNpcDialogueTimeInterval", BuySuccessNpcDialogueTimeInterval);
			instance2.Info((ELogModule)186, (ELogAuthor)37, "[NpcPerformSystemUiState]处于冷却间隔中，无法再次播放购买成功D级剧情", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CanPlayBuySuccessTimeStamp = worldTime + BuySuccessNpcDialogueTimeInterval;
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			buffer2[1] = ("worldTime", worldTime);
			buffer2[2] = ("BuySuccessNpcDialogueTimeInterval", BuySuccessNpcDialogueTimeInterval);
			buffer2[3] = ("CanPlayBuySuccessTimeStamp", CanPlayBuySuccessTimeStamp);
			instance3.Info((ELogModule)186, (ELogAuthor)37, "[NpcPerformSystemUiState]当购买成功时播放提交成功动作 ShopSuccessMontage", (ReadOnlySpan<(string, object)>)buffer2);
			StartFlow(ShopParams?.ShopSuccessFlow, UiViewName.Value, canBeAbandoned: true);
			PlayBuySuccessMontage();
		}
	}

	private void OnPhonographSwitchMusic()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)NpcUiInteractType != 4)
		{
			return;
		}
		NpcShopPerformParams? shopParams = ShopParams;
		if (shopParams != null)
		{
			NpcSystemUiMontageInfo? switchMusicMontageInfo = shopParams.SwitchMusicMontageInfo;
			bool? flag;
			if (switchMusicMontageInfo == null)
			{
				flag = null;
			}
			else
			{
				UAnimMontage? asset = switchMusicMontageInfo.Asset;
				flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true && !(Time.Instance.WorldTime - LastPlaySwitchMontageTime < 2000.0))
			{
				LastPlaySwitchMontageTime = Time.Instance.WorldTime;
				StandByMontageStartTimeStamp = Time.Instance.WorldTimeSeconds;
				StandByMontageCd = ((UAnimSequenceBase)ShopParams.SwitchMusicMontageInfo.Asset).SequenceLength - 0.1f;
				PlayMontage(new IPlayMontageParam
				{
					MontageAsset = ShopParams.SwitchMusicMontageInfo.Asset,
					IsLoop = false,
					AnimStateParam = ShopParams.SwitchMusicMontageInfo.State
				});
			}
		}
	}

	private void OnExitNpcInteract()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if ((int)NpcUiInteractType != 4 && (int)NpcUiInteractType != 5 && (int)NpcUiInteractType != 6 && (int)NpcUiInteractType != 9)
		{
			return;
		}
		NpcShopPerformParams? shopParams = ShopParams;
		if (shopParams != null)
		{
			NpcSystemUiMontageInfo? exitMontageInfo = shopParams.ExitMontageInfo;
			bool? flag;
			if (exitMontageInfo == null)
			{
				flag = null;
			}
			else
			{
				UAnimMontage? asset = exitMontageInfo.Asset;
				flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				PlayMontage(new IPlayMontageParam
				{
					MontageAsset = ShopParams.ExitMontageInfo.Asset,
					IsLoop = false,
					AnimStateParam = ShopParams.ExitMontageInfo.State
				});
			}
		}
	}

	private void OnVillageDeliverySuccess()
	{
		if (UiViewName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			ref(string, object) reference = ref buffer[1];
			NpcShopPerformParams? shopParams = ShopParams;
			int? num;
			if (shopParams == null)
			{
				num = null;
			}
			else
			{
				PlayFlow? deliverSuccessFlow = shopParams.DeliverSuccessFlow;
				num = ((deliverSuccessFlow != null) ? new int?(deliverSuccessFlow.FlowId) : ((int?)null));
			}
			reference = ("FlowId", num);
			instance.Info((ELogModule)186, (ELogAuthor)87, "[CollectionItemDisplay]当提交物品成功时,播放提交成功剧情 EnterFlow,播放提交成功动作 ShopSuccessMontage", (ReadOnlySpan<(string, object)>)buffer);
			if (ShopParams?.DeliverSuccessFlow != null)
			{
				FlowController.Instance.StartFlow(ShopParams.DeliverSuccessFlow.FlowListName, ShopParams.DeliverSuccessFlow.FlowId, ShopParams.DeliverSuccessFlow.StateId, null, 0L);
				EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			}
			PlayVillageDeliverySuccessMontage();
		}
	}

	private void PlayVillageDeliverySuccessMontage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)NpcUiInteractType != 8)
		{
			return;
		}
		NpcShopPerformParams? shopParams = ShopParams;
		if (shopParams != null)
		{
			NpcSystemUiMontageInfo? deliverSuccessMontageInfo = shopParams.DeliverSuccessMontageInfo;
			bool? flag;
			if (deliverSuccessMontageInfo == null)
			{
				flag = null;
			}
			else
			{
				UAnimMontage? asset = deliverSuccessMontageInfo.Asset;
				flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				PlayMontage(new IPlayMontageParam
				{
					MontageAsset = ShopParams.DeliverSuccessMontageInfo.Asset,
					IsLoop = false,
					AnimStateParam = ShopParams.DeliverSuccessMontageInfo.State
				});
			}
		}
	}

	private void OnVillageCompleteDelivery()
	{
		if (UiViewName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			ref(string, object) reference = ref buffer[1];
			NpcShopPerformParams? shopParams = ShopParams;
			int? num;
			if (shopParams == null)
			{
				num = null;
			}
			else
			{
				PlayFlow? completeFlow = shopParams.CompleteFlow;
				num = ((completeFlow != null) ? new int?(completeFlow.FlowId) : ((int?)null));
			}
			reference = ("FlowId", num);
			instance.Info((ELogModule)186, (ELogAuthor)87, "[CollectionItemDisplay]当提交物品成功时,播放提交成功剧情 EnterFlow,播放提交成功动作 ShopSuccessMontage", (ReadOnlySpan<(string, object)>)buffer);
			if (ShopParams?.CompleteFlow != null)
			{
				FlowController.Instance.StartFlow(ShopParams.CompleteFlow.FlowListName, ShopParams.CompleteFlow.FlowId, ShopParams.CompleteFlow.StateId, null, 0L);
				EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			}
			PlayVillageCompleteMontage();
		}
	}

	private void PlayVillageCompleteMontage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)NpcUiInteractType != 8)
		{
			return;
		}
		NpcShopPerformParams? shopParams = ShopParams;
		if (shopParams != null)
		{
			NpcSystemUiMontageInfo? completeMontageInfo = shopParams.CompleteMontageInfo;
			bool? flag;
			if (completeMontageInfo == null)
			{
				flag = null;
			}
			else
			{
				UAnimMontage? asset = completeMontageInfo.Asset;
				flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				PlayMontage(new IPlayMontageParam
				{
					MontageAsset = ShopParams.CompleteMontageInfo.Asset,
					IsLoop = false,
					AnimStateParam = ShopParams.CompleteMontageInfo.State
				});
			}
		}
	}

	private void OnSubmitItemSuccess()
	{
		if (UiViewName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			ref(string, object) reference = ref buffer[1];
			NpcShopPerformParams? shopParams = ShopParams;
			int? num;
			if (shopParams == null)
			{
				num = null;
			}
			else
			{
				PlayFlow? shopSuccessFlow = shopParams.ShopSuccessFlow;
				num = ((shopSuccessFlow != null) ? new int?(shopSuccessFlow.FlowId) : ((int?)null));
			}
			reference = ("FlowId", num);
			instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品成功时,播放提交成功剧情 EnterFlow,播放提交成功动作 ShopSuccessMontage", (ReadOnlySpan<(string, object)>)buffer);
			StartFlow(ShopParams?.ShopSuccessFlow, UiViewName.Value, canBeAbandoned: true);
			PlayBuySuccessMontage();
		}
	}

	private void OnSubmitItemFail()
	{
		if (UiViewName.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Id);
			ref(string, object) reference = ref buffer[1];
			NpcShopPerformParams? shopParams = ShopParams;
			int? num;
			if (shopParams == null)
			{
				num = null;
			}
			else
			{
				PlayFlow? shopFailedFlow = shopParams.ShopFailedFlow;
				num = ((shopFailedFlow != null) ? new int?(shopFailedFlow.FlowId) : ((int?)null));
			}
			reference = ("FlowId", num);
			instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品失败时,播放提交物品失败剧情 ShopFailedFlow", (ReadOnlySpan<(string, object)>)buffer);
			StartFlow(ShopParams?.ShopFailedFlow, UiViewName.Value, canBeAbandoned: true);
		}
	}

	private void OnSubmitItemLevelUp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)NpcUiInteractType != 2 && (int)NpcUiInteractType != 3 && (int)NpcUiInteractType != 5 && (int)NpcUiInteractType != 6 && (int)NpcUiInteractType != 9)
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品升级成功时,Npc类型不是ChengXiaoShanShop或AntiqueShop,播放失败", new ReadOnlySpan<(string, object)>(("NpcUiInteractType", (object)NpcUiInteractType)));
			return;
		}
		if (ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		if (ShopParams.UpgradeFlow != null)
		{
			FlowController.Instance.StartFlow(ShopParams.UpgradeFlow.FlowListName, ShopParams.UpgradeFlow.FlowId, ShopParams.UpgradeFlow.StateId, null, 0L);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		if (!NpcSystemUiMontageInfo.IsPathValid(ShopParams.UpgradeSequencePath) || !NpcSystemUiMontageInfo.IsPathValid(ShopParams.StandByMontageInfo?.Path))
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品升级成功时,UpgradeSequencePath为空或者StandByMontagePath为Empty,播放失败", new ReadOnlySpan<(string, object)>(("NpcUiInteractType", (object)NpcUiInteractType)));
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequencePlayFail);
			return;
		}
		if (NpcPerformSequence == null)
		{
			NpcPerformSequence = new NpcPerformSequence();
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("NpcUiInteractType", NpcUiInteractType);
		buffer[1] = ("UpgradeSequencePath", ShopParams.UpgradeSequencePath);
		instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品升级成功时,开始加载对应Sequence", (ReadOnlySpan<(string, object)>)buffer);
		NpcPerformSequence.Load(ShopParams.UpgradeSequencePath, OnLevelUpSequenceLoadCompelete);
	}

	private void OnLevelUpSequenceLoadCompelete()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		if (owner == null || !owner.Valid || ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		if (NpcPerformSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ConfigId);
			buffer[1] = ("Path", ShopParams.UpgradeSequencePath);
			instance.Error((ELogModule)88, (ELogAuthor)51, "交付道具播放Sequence时Npc已销毁", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("NpcUiInteractType", NpcUiInteractType);
		buffer2[1] = ("FinishDeliverySequence", ShopParams.UpgradeSequencePath);
		buffer2[2] = ("ShowNpcWhilePlayingSequence", ShopParams.ShowNpcWhilePlayingSequence);
		instance2.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品升级成功时,开始播放对应Sequence", (ReadOnlySpan<(string, object)>)buffer2);
		if (!ShopParams.ShowNpcWhilePlayingSequence)
		{
			SetNpcAndChildDisable();
		}
		NpcPerformSequence.Play(OnLevelUpSequencePlayFinished);
	}

	private void OnLevelUpSequencePlayFinished()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		if (owner == null || !owner.Valid || ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
		}
		else if (NpcPerformSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ConfigId);
			buffer[1] = ("Path", ShopParams.UpgradeSequencePath);
			instance.Error((ELogModule)88, (ELogAuthor)51, "交付道具播放Sequence时Npc已销毁", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NpcUiInteractType", NpcUiInteractType);
			buffer2[1] = ("FinishDeliverySequence", ShopParams.UpgradeSequencePath);
			instance2.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品升级成功时,Sequence播放完成", (ReadOnlySpan<(string, object)>)buffer2);
			PlayMontage(new IPlayMontageParam
			{
				MontageAsset = ShopParams.EnterMontageInfo?.Asset,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.LOOP_SECTION,
				AnimStateParam = ShopParams.EnterMontageInfo?.State
			});
			SetNpcAndChildEnable();
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
		}
	}

	private void OnSubmitItemLevelMax()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		if ((int)NpcUiInteractType != 2 && (int)NpcUiInteractType != 3 && (int)NpcUiInteractType != 5 && (int)NpcUiInteractType != 6 && (int)NpcUiInteractType != 9)
		{
			Log.Instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品等级升至满级时,Npc类型不是ChengXiaoShanShop,播放失败", new ReadOnlySpan<(string, object)>(("NpcUiInteractType", (object)NpcUiInteractType)));
			return;
		}
		if (ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		if (ShopParams.UpgradeFlow != null)
		{
			FlowController.Instance.StartFlow(ShopParams.UpgradeFlow.FlowListName, ShopParams.UpgradeFlow.FlowId, ShopParams.UpgradeFlow.StateId, null, 0L);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		string text = (((int)NpcUiInteractType == 3) ? ShopParams.FinishDeliverySequence : ShopParams.UpgradeSequencePath);
		if (!NpcSystemUiMontageInfo.IsPathValid(text) || !NpcSystemUiMontageInfo.IsPathValid(ShopParams.StandByMontageInfo?.Path))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("NpcUiInteractType", NpcUiInteractType);
			buffer[1] = ("FinishDeliverySequence", text);
			buffer[2] = ("StandByMontagePath", ShopParams.StandByMontageInfo?.Path);
			instance.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品等级升至满级时,FinishDeliverySequence为空或者StandByMontagePath为Empty,播放失败", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequencePlayFail);
			return;
		}
		if (NpcPerformSequence == null)
		{
			NpcPerformSequence = new NpcPerformSequence();
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("NpcUiInteractType", NpcUiInteractType);
		buffer2[1] = ("FinishDeliverySequence", text);
		buffer2[2] = ("ShowNpcWhilePlayingSequence", ShopParams.ShowNpcWhilePlayingSequence);
		instance2.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品等级升至满级时,开始加载对应Sequence", (ReadOnlySpan<(string, object)>)buffer2);
		NpcPerformSequence.Load(text, OnLevelMaxSequenceLoadCompelete);
	}

	private void OnLevelMaxSequenceLoadCompelete()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		if (owner == null || !owner.Valid || ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		string item = (((int)NpcUiInteractType == 3) ? ShopParams.FinishDeliverySequence : ShopParams.UpgradeSequencePath);
		if (NpcPerformSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ConfigId);
			buffer[1] = ("Path", item);
			instance.Error((ELogModule)88, (ELogAuthor)51, "交付道具播放Sequence时Npc已销毁", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("NpcUiInteractType", NpcUiInteractType);
		buffer2[1] = ("FinishDeliverySequence", item);
		instance2.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品等级升至满级时,开始播放对应Sequence", (ReadOnlySpan<(string, object)>)buffer2);
		if (!ShopParams.ShowNpcWhilePlayingSequence)
		{
			SetNpcAndChildDisable();
		}
		NpcPerformSequence.Play(OnLevelMaxSequencePlayFinished);
	}

	private void OnLevelMaxSequencePlayFinished()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		if (owner == null || !owner.Valid || ShopParams == null)
		{
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
			return;
		}
		string item = (((int)NpcUiInteractType == 3) ? ShopParams.FinishDeliverySequence : ShopParams.UpgradeSequencePath);
		if (NpcPerformSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ConfigId);
			buffer[1] = ("Path", ShopParams.UpgradeSequencePath);
			instance.Error((ELogModule)88, (ELogAuthor)51, "交付道具播放Sequence时Npc已销毁", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NpcUiInteractType", NpcUiInteractType);
			buffer2[1] = ("FinishDeliverySequence", item);
			instance2.Info((ELogModule)186, (ELogAuthor)37, "[CollectionItemDisplay]当提交物品等级升至满级时,Sequence播放完成", (ReadOnlySpan<(string, object)>)buffer2);
			PlayMontage(new IPlayMontageParam
			{
				MontageAsset = ShopParams.EnterMontageInfo?.Asset,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.LOOP_SECTION,
				AnimStateParam = ShopParams.EnterMontageInfo?.State
			});
			SetNpcAndChildEnable();
			EventSystem.Instance.Emit(EEventName.OnAntiqueShopUpgradeSequenceFinished);
		}
	}

	private void SetNpcAndChildDisable()
	{
		if (NpcPerformSequence == null)
		{
			return;
		}
		int handleId = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).Disable("播放Sequence隐藏Npc");
		DisableEntities.Add(new DisableEntityInfo
		{
			HandleId = handleId,
			EntityHandle = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner
		});
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		CreatureDataComponent creatureDataComponent = ((owner != null) ? ((Entity)owner.Entity).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null || !((EntityComponent)creatureDataComponent).Valid)
		{
			return;
		}
		List<int> childEntityIds = creatureDataComponent.GetBaseInfo().ChildEntityIds;
		if (childEntityIds == null)
		{
			return;
		}
		if (childEntityIds != null && ((ICollection)childEntityIds).Count < 1)
		{
			return;
		}
		CreatureModel instance = CreatureModel.Instance;
		foreach (int item in childEntityIds)
		{
			EntityHandle entityByPbDataId = instance.GetEntityByPbDataId(item);
			if (entityByPbDataId != null && entityByPbDataId.Valid)
			{
				int handleId2 = ((Entity)entityByPbDataId.Entity).Disable("播放Sequence隐藏子实体");
				DisableEntities.Add(new DisableEntityInfo
				{
					HandleId = handleId2,
					EntityHandle = entityByPbDataId
				});
			}
		}
	}

	private void SetForcedLod(bool forcedLod)
	{
		EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = owner.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (baseActorComponent != null)
		{
			USkeletalMeshComponent? skeletalMesh = baseActorComponent.SkeletalMesh;
			if (((skeletalMesh != null) ? new bool?(((UnrealObject)skeletalMesh).IsValid()) : ((bool?)null)) == true)
			{
				((USkinnedMeshComponent)baseActorComponent.SkeletalMesh).ForcedLodModel = (forcedLod ? 1 : 0);
			}
		}
	}

	public void SetNpcAndChildEnable()
	{
		for (int i = 0; i < DisableEntities.Count; i++)
		{
			DisableEntityInfo disableEntityInfo = DisableEntities[i];
			((Entity)disableEntityInfo.EntityHandle.Entity).Enable(disableEntityInfo.HandleId, "NpcPerformSystemUiState.SetNpcAndChildEnable");
		}
		DisableEntities.Clear();
	}

	private void StartFlow(PlayFlow? playFlow, EUiViewName uiViewName, bool canBeAbandoned)
	{
		if (playFlow != null)
		{
			EPlotLowLevelPosition? valueOrNull = DictionaryExtension.GetValueOrNull<EUiViewName, EPlotLowLevelPosition>((IReadOnlyDictionary<EUiViewName, EPlotLowLevelPosition>)PlotPositionMap, uiViewName);
			UiParam uiParam = new UiParam
			{
				ViewName = uiViewName,
				Position = (valueOrNull ?? EPlotLowLevelPosition.Center),
				TextWidth = EPlotTextWidthType.Short
			};
			FlowController.Instance.StartFlowForView(playFlow.FlowListName, playFlow.FlowId, playFlow.StateId, uiParam, canBeAbandoned);
		}
	}

	private void PlayStandByMontage()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		NpcShopPerformParams? shopParams = ShopParams;
		if (shopParams == null)
		{
			return;
		}
		NpcSystemUiMontageInfo? standByMontageInfo = shopParams.StandByMontageInfo;
		bool? flag;
		if (standByMontageInfo == null)
		{
			flag = null;
		}
		else
		{
			UAnimMontage? asset = standByMontageInfo.Asset;
			flag = ((asset != null) ? new bool?(((UnrealObject)asset).IsValid()) : ((bool?)null));
		}
		bool? flag2 = flag;
		if (flag2 != true || StandByMontageStartTimeStamp == 0.0 || !(Time.Instance.WorldTimeSeconds > StandByMontageStartTimeStamp + StandByMontageCd))
		{
			return;
		}
		bool flag3 = false;
		UAnimMontage asset2 = ShopParams.StandByMontageInfo.Asset;
		int num = asset2.CompositeSections.Num();
		for (int i = 0; i < num; i++)
		{
			FCompositeSection val = asset2.CompositeSections.Get(i);
			if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null && val.SectionName == CharacterNameDefines.Instance.LOOP_SECTION)
			{
				StandByMontageCd = ((FAnimLinkableElement)val).SegmentLength;
				flag3 = true;
			}
		}
		if (flag3)
		{
			PlayMontage(new IPlayMontageParam
			{
				MontageAsset = asset2,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.LOOP_SECTION,
				AnimStateParam = ShopParams.StandByMontageInfo.State
			});
			StandByMontageStartTimeStamp = Time.Instance.WorldTimeSeconds;
		}
		else
		{
			PlayMontage(new IPlayMontageParam
			{
				MontageAsset = asset2,
				AnimStateParam = ShopParams.StandByMontageInfo.State
			});
			StandByMontageStartTimeStamp = Time.Instance.WorldTimeSeconds;
			StandByMontageCd = ((UAnimSequenceBase)asset2).SequenceLength + 20f;
		}
	}

	private void PlayBuySuccessMontage()
	{
		UAnimMontage val = ShopParams?.EnterMontageInfo?.Asset;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			EntityHandle owner = ((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner;
			if (owner != null && owner.Valid)
			{
				BaseAnimationComponent? animComp = AnimComp;
				bool? flag;
				if (animComp == null)
				{
					flag = null;
				}
				else
				{
					UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
					flag = ((mainAnimInstance != null) ? new bool?(mainAnimInstance.Montage_IsPlaying(val)) : ((bool?)null));
				}
				bool? flag2 = flag;
				if (flag2 == true)
				{
					return;
				}
			}
		}
		UAnimMontage val2 = ShopParams?.ShopSuccessMontageInfo?.Asset;
		if (val2 != null && ((UnrealObject)val2).IsValid() && IsViewOpening && Time.Instance.WorldTimeSeconds > ShopSuccessStartTimeStamp + ShopSuccessCd)
		{
			PlayMontage(new IPlayMontageParam
			{
				MontageAsset = val2,
				IsLoop = false,
				AnimStateParam = ShopParams?.ShopSuccessMontageInfo?.State
			});
			ShopSuccessStartTimeStamp = Time.Instance.WorldTimeSeconds;
			ShopSuccessCd = ((UAnimSequenceBase)val2).SequenceLength;
			StandByMontageStartTimeStamp = Time.Instance.WorldTimeSeconds;
			StandByMontageCd = ((UAnimSequenceBase)val2).SequenceLength + 20f;
		}
	}

	private void OnDollGrabMachineDelivery(bool isAlreadyFirst, bool isComplete)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("isAlreadyFirst", isAlreadyFirst);
		buffer[1] = ("isComplete", isComplete);
		instance.Info((ELogModule)186, (ELogAuthor)94, "[DollGrabMachineDelivery]当提交物品成功时,播放提交成功剧情 EnterFlow,播放提交成功动作 ShopSuccessMontage", (ReadOnlySpan<(string, object)>)buffer);
		PlayFlow playFlow = null;
		NpcSystemUiMontageInfo playMontage = null;
		if (!isAlreadyFirst & isComplete)
		{
			playFlow = ShopParams?.FirstDollFlow;
			playMontage = ShopParams?.FirstDollMontageInfo;
		}
		else if (isAlreadyFirst & isComplete)
		{
			playFlow = ShopParams?.SubsequentDollFlow;
			playMontage = ShopParams?.SubsequentDollMontageInfo;
		}
		else if (!isAlreadyFirst && !isComplete)
		{
			playFlow = ShopParams?.FirstDollPartFlow;
			playMontage = ShopParams?.FirstDollPartMontageInfo;
		}
		else if (isAlreadyFirst && !isComplete)
		{
			playFlow = ShopParams?.SubsequentDollPartFlow;
			playMontage = ShopParams?.SubsequentDollPartMontageInfo;
		}
		PlayDollFlowAndMontage(playFlow, playMontage);
	}

	private void PlayDollFlowAndMontage(PlayFlow? playFlow, NpcSystemUiMontageInfo? playMontage)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		if (playFlow != null && UiViewName.HasValue)
		{
			StartFlow(playFlow, UiViewName.Value, canBeAbandoned: true);
		}
		if (playMontage == null)
		{
			return;
		}
		if (playMontage.Duration.HasValue && playMontage.Duration > 0f)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003Ec._003C_003E9__62_0;
			if (val == null)
			{
				TTimerAction val2 = (float _) =>
				{
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDeliveryFinish, p1: true);
				};
				_003C_003Ec._003C_003E9__62_0 = val2;
				val = val2;
			}
			instance.Delay(val, playMontage.Duration.Value * 1000f, (Stat)null, (string)null, true, 1f);
			if (NpcSystemUiMontageInfo.IsPathValid(playMontage.Path))
			{
				PlayMontage(new IPlayMontageParam
				{
					MontagePath = playMontage.Path,
					IsLoop = false,
					AnimStateParam = playMontage.State
				});
			}
		}
		else
		{
			if (!NpcSystemUiMontageInfo.IsPathValid(playMontage.Path))
			{
				return;
			}
			PlayMontage(new IPlayMontageParam
			{
				MontagePath = playMontage.Path,
				IsLoop = false,
				AnimStateParam = playMontage.State,
				OnEndCallback = (UAnimMontage? montage, bool bInterrupted) =>
				{
					if (!bInterrupted)
					{
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDeliveryFinish, p1: true);
					}
				}
			});
		}
	}
}
