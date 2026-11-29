using System;
using Aki.Config;
using Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.BigStuffedDoll;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.LevelGamePlay.FindSunSprite;
using CSharpScript.Game.LevelGamePlay.FishingQte;
using CSharpScript.Game.LevelGamePlay.Hourglass;
using CSharpScript.Game.LevelGamePlay.ItemInspect;
using CSharpScript.Game.LevelGamePlay.LevelPickControl;
using CSharpScript.Game.LevelGamePlay.LifePoint;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.LevelGamePlay.ProjectPuzzle;
using CSharpScript.Game.LevelGamePlay.SceneInspection;
using CSharpScript.Game.LevelGamePlay.SeekTrace;
using CSharpScript.Game.LevelGamePlay.SignalDeviceControl;
using CSharpScript.Game.LevelGamePlay.TuningStand;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.MusicalInstrument;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.WuwaGo.Controller;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventOpenSimpleGameplay : LevelEventBase, ISimpleGameplayOpenHost
{
	private string? FinishSendSelfEvent;

	private string? FailSendSelfEvent;

	private long CreatureDataId = -1L;

	public GeneralContext Context { get; set; } = new GeneralContext();

	public int? ContextEntityId { get; private set; }

	public Entity? ContextEntity
	{
		get
		{
			int? contextEntityId = ContextEntityId;
			if (contextEntityId.HasValue)
			{
				int valueOrDefault = contextEntityId.GetValueOrDefault();
				return EntitySystem.Instance.Get(valueOrDefault);
			}
			return null;
		}
	}

	public Action<string?> SetFinishSendSelfEvent => SetFinishSendSelfEventImpl;

	public Action<string?> SetFailSendSelfEvent => SetFailSendSelfEventImpl;

	public Action<long> SetCreatureDataId => SetCreatureDataIdImpl;

	public Action FinishCallback => FinishCallbackImpl;

	public Action<bool> FinishWithResultCallback => FinishWithResultCallbackImpl;

	private void SetFinishSendSelfEventImpl(string? eventName)
	{
		FinishSendSelfEvent = eventName;
	}

	private void SetFailSendSelfEventImpl(string? eventName)
	{
		FailSendSelfEvent = eventName;
	}

	private void SetCreatureDataIdImpl(long id)
	{
		CreatureDataId = id;
	}

	public LevelEventOpenSimpleGameplay(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		OpenSimpleGameplay val = (OpenSimpleGameplay)(object)((inParams is OpenSimpleGameplay) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int? contextEntityId = null;
		if (context is EntityContext entityContext)
		{
			contextEntityId = entityContext.EntityId;
		}
		else if (context is DynamicInteractContext dynamicInteractContext)
		{
			contextEntityId = dynamicInteractContext.EntityId;
		}
		IUiGame gameplayConfig = val.GameplayConfig;
		if ((gameplayConfig is ISignalDevice || gameplayConfig is ISignalDevice2 || gameplayConfig is ILifePoint || gameplayConfig is IFishingRoulette || gameplayConfig is ITuningStand || gameplayConfig is IItemInspection || gameplayConfig is ITraceTracing || gameplayConfig is IFindSunSpirit || gameplayConfig is IDaemonHack || gameplayConfig is IProjectorPuzzle || gameplayConfig is IProjectionMachine || gameplayConfig is IDartGameplay) && !contextEntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "上下文不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Context = context;
		ContextEntityId = contextEntityId;
		if (SimpleGameplayHandlerRegistry.TryOpen(val, this))
		{
			return;
		}
		gameplayConfig = val.GameplayConfig;
		ICipherGameplay val2 = (ICipherGameplay)(object)((gameplayConfig is ICipherGameplay) ? gameplayConfig : null);
		IPlayPianoGameplay val25;
		Entity val28;
		if (val2 == null)
		{
			ISignalBreakGameplay val3 = (ISignalBreakGameplay)(object)((gameplayConfig is ISignalBreakGameplay) ? gameplayConfig : null);
			if (val3 == null)
			{
				if (!(gameplayConfig is ISundialPuzzleGameplay))
				{
					ISignalDevice val4 = (ISignalDevice)(object)((gameplayConfig is ISignalDevice) ? gameplayConfig : null);
					if (val4 == null)
					{
						ISignalDevice2 val5 = (ISignalDevice2)(object)((gameplayConfig is ISignalDevice2) ? gameplayConfig : null);
						if (val5 == null)
						{
							IMorseCode val6 = (IMorseCode)(object)((gameplayConfig is IMorseCode) ? gameplayConfig : null);
							if (val6 == null)
							{
								IRenjuChess val7 = (IRenjuChess)(object)((gameplayConfig is IRenjuChess) ? gameplayConfig : null);
								if (val7 == null)
								{
									ILifePoint val8 = (ILifePoint)(object)((gameplayConfig is ILifePoint) ? gameplayConfig : null);
									if (val8 == null)
									{
										IBrokenRock val9 = (IBrokenRock)(object)((gameplayConfig is IBrokenRock) ? gameplayConfig : null);
										if (val9 == null)
										{
											if (!(gameplayConfig is IFishingRoulette))
											{
												if (!(gameplayConfig is IDaolingAuthentication))
												{
													IReigns val10 = (IReigns)(object)((gameplayConfig is IReigns) ? gameplayConfig : null);
													if (val10 == null)
													{
														ITuningStand val11 = (ITuningStand)(object)((gameplayConfig is ITuningStand) ? gameplayConfig : null);
														if (val11 == null)
														{
															IItemInspection val12 = (IItemInspection)(object)((gameplayConfig is IItemInspection) ? gameplayConfig : null);
															if (val12 == null)
															{
																ISceneInspection val13 = (ISceneInspection)(object)((gameplayConfig is ISceneInspection) ? gameplayConfig : null);
																if (val13 == null)
																{
																	ITraceTracing val14 = (ITraceTracing)(object)((gameplayConfig is ITraceTracing) ? gameplayConfig : null);
																	if (val14 == null)
																	{
																		IFindSunSpirit val15 = (IFindSunSpirit)(object)((gameplayConfig is IFindSunSpirit) ? gameplayConfig : null);
																		if (val15 == null)
																		{
																			IDaemonHack val16 = (IDaemonHack)(object)((gameplayConfig is IDaemonHack) ? gameplayConfig : null);
																			if (val16 == null)
																			{
																				if (!(gameplayConfig is IProjectorPuzzle))
																				{
																					IDollGrab val17 = (IDollGrab)(object)((gameplayConfig is IDollGrab) ? gameplayConfig : null);
																					if (val17 == null)
																					{
																						IProjectionMachine val18 = (IProjectionMachine)(object)((gameplayConfig is IProjectionMachine) ? gameplayConfig : null);
																						if (val18 == null)
																						{
																							IDollGrabShowcase val19 = (IDollGrabShowcase)(object)((gameplayConfig is IDollGrabShowcase) ? gameplayConfig : null);
																							if (val19 == null)
																							{
																								IWuWaGoGame val20 = (IWuWaGoGame)(object)((gameplayConfig is IWuWaGoGame) ? gameplayConfig : null);
																								if (val20 == null)
																								{
																									ISheriffReasoning val21 = (ISheriffReasoning)(object)((gameplayConfig is ISheriffReasoning) ? gameplayConfig : null);
																									if (val21 == null)
																									{
																										IWriteLetter val22 = (IWriteLetter)(object)((gameplayConfig is IWriteLetter) ? gameplayConfig : null);
																										if (val22 == null)
																										{
																											IQteHourglass val23 = (IQteHourglass)(object)((gameplayConfig is IQteHourglass) ? gameplayConfig : null);
																											if (val23 == null)
																											{
																												IInstrumentQteGameplay val24 = (IInstrumentQteGameplay)(object)((gameplayConfig is IInstrumentQteGameplay) ? gameplayConfig : null);
																												if (val24 == null)
																												{
																													val25 = (IPlayPianoGameplay)(object)((gameplayConfig is IPlayPianoGameplay) ? gameplayConfig : null);
																													if (val25 == null)
																													{
																														IDartGameplay val26 = (IDartGameplay)(object)((gameplayConfig is IDartGameplay) ? gameplayConfig : null);
																														if (val26 != null)
																														{
																															FinishSendSelfEvent = val.FinishSendSelfEvent;
																															FailSendSelfEvent = val.FailSendSelfEvent;
																															Entity val27 = EntitySystem.Instance.Get(contextEntityId.Value);
																															CreatureDataId = val27.GetComponent<CreatureDataComponent>().GetCreatureDataId();
																															UniTaskExtensions.Forget(DartsController.Instance.EnterGameplay(val26, contextEntityId.Value, FinishWithResultCallback));
																														}
																														return;
																													}
																													val28 = null;
																													if (context is EntityContext entityContext2)
																													{
																														EGeneralContextType? type = context.Type;
																														if (type.HasValue && type == EGeneralContextType.Entity)
																														{
																															int? entityId = entityContext2.EntityId;
																															if (entityId.HasValue)
																															{
																																int valueOrDefault = entityId.GetValueOrDefault();
																																val28 = EntitySystem.Instance.Get(valueOrDefault);
																																goto IL_0b0a;
																															}
																														}
																													}
																													if (context is TriggerContext triggerContext)
																													{
																														EGeneralContextType? type = context.Type;
																														if (type.HasValue && type == EGeneralContextType.Trigger)
																														{
																															int? entityId = triggerContext.TriggerEntityId;
																															if (entityId.HasValue)
																															{
																																int valueOrDefault2 = entityId.GetValueOrDefault();
																																val28 = EntitySystem.Instance.Get(valueOrDefault2);
																															}
																														}
																													}
																													goto IL_0b0a;
																												}
																												Nullable config = ConfigMusicalInstrumentQteConfigById.GetConfig(val24.Id, true);
																												if (config.HasValue)
																												{
																													MusicalInstrumentQteConfig valueOrDefault3 = config.GetValueOrDefault();
																													UniTaskExtensions.Forget(MusicalInstrumentController.Instance.Enter(new MusicalInstrumentEnterParam
																													{
																														Type = (EInstrumentType)valueOrDefault3.InstrumentType,
																														QteId = valueOrDefault3.Id
																													}));
																												}
																												else
																												{
																													Log.Instance.Error((ELogModule)343, (ELogAuthor)88, "乐器Qte:获取乐器Qte配置失败", default(ReadOnlySpan<(string, object)>));
																												}
																												return;
																											}
																											HourglassOpenParam param = new HourglassOpenParam
																											{
																												Config = val23,
																												AutoStartQte = false
																											};
																											UiManager.Instance.OpenView(EUiViewName.QteHourglassView, param);
																											return;
																										}
																										WriteLetterController.Instance.OpenWriteLetter(val22);
																										return;
																									}
																									TsInteractionUtils.RegisterOpenViewName(EUiViewName.SheriffMainView);
																									SheriffController.Instance.OpenAnalysisClueView(val21.Id);
																									return;
																								}
																								FinishSendSelfEvent = val.FinishSendSelfEvent;
																								FailSendSelfEvent = val.FailSendSelfEvent;
																								Entity val29 = EntitySystem.Instance.Get(contextEntityId.Value);
																								CreatureDataId = val29.GetComponent<CreatureDataComponent>().GetCreatureDataId();
																								UniTaskExtensions.Forget<bool>(WuWaGoController.Instance.StartGameplay(val20.LevelCenterId, FinishWithResultCallback));
																								return;
																							}
																							FinishSendSelfEvent = val.FinishSendSelfEvent;
																							FailSendSelfEvent = val.FailSendSelfEvent;
																							CreatureDataComponent component = EntitySystem.Instance.Get(contextEntityId.Value).GetComponent<CreatureDataComponent>();
																							CreatureDataId = component.GetCreatureDataId();
																							DollGrabShowcaseController.Instance.StartDollGrabShowcaseView(val19);
																							return;
																						}
																						FinishSendSelfEvent = val.FinishSendSelfEvent;
																						FailSendSelfEvent = val.FailSendSelfEvent;
																						CreatureDataComponent component2 = EntitySystem.Instance.Get(contextEntityId.Value).GetComponent<CreatureDataComponent>();
																						CreatureDataId = component2.GetCreatureDataId();
																						int pbDataId = component2.GetPbDataId();
																						TsInteractionUtils.RegisterOpenViewName(EUiViewName.ProjectionPhotoView);
																						ProjectionPhotoController.Instance.StartProjectionPhotoGameplay(CreatureDataId, pbDataId, val18, FinishWithResultCallback);
																						return;
																					}
																					FinishSendSelfEvent = val.FinishSendSelfEvent;
																					FailSendSelfEvent = val.FailSendSelfEvent;
																					CreatureDataComponent component3 = EntitySystem.Instance.Get(contextEntityId.Value).GetComponent<CreatureDataComponent>();
																					CreatureDataId = component3.GetCreatureDataId();
																					DollGrabMachineController.Instance.StartDollGrabMachine(val17);
																					return;
																				}
																				FinishSendSelfEvent = val.FinishSendSelfEvent;
																				FailSendSelfEvent = val.FailSendSelfEvent;
																				CreatureDataComponent component4 = EntitySystem.Instance.Get(contextEntityId.Value).GetComponent<CreatureDataComponent>();
																				CreatureDataId = component4.GetCreatureDataId();
																				TsInteractionUtils.RegisterOpenViewName(EUiViewName.ProjectorPuzzleView);
																				ProjectorPuzzleController.StartProjectorPuzzle(contextEntityId.Value, FinishWithResultCallback);
																				return;
																			}
																			FinishSendSelfEvent = val.FinishSendSelfEvent;
																			FailSendSelfEvent = val.FailSendSelfEvent;
																			Entity val30 = EntitySystem.Instance.Get(contextEntityId.Value);
																			if (val30 != null)
																			{
																				CreatureDataComponent component5 = val30.GetComponent<CreatureDataComponent>();
																				CreatureDataId = component5.GetCreatureDataId();
																			}
																			TsInteractionUtils.RegisterOpenViewName(EUiViewName.GolemHackingGameView);
																			int configId = 0;
																			configId = GolemHackingController.Instance.OpenGameplayView(val16.Ids, (bool result) =>
																			{
																				if (result)
																				{
																					FinishCallback();
																					GolemHackingController.Instance.OnUiGameplayFinish(configId);
																				}
																			}, val16.FinishOnClose == true);
																			return;
																		}
																		FinishSendSelfEvent = val.FinishSendSelfEvent;
																		FailSendSelfEvent = val.FailSendSelfEvent;
																		CreatureDataComponent component6 = EntitySystem.Instance.Get(contextEntityId.Value).GetComponent<CreatureDataComponent>();
																		CreatureDataId = component6.GetCreatureDataId();
																		TsInteractionUtils.RegisterOpenViewName(EUiViewName.FindSunSpiritView);
																		FindSunSpiritController.Instance.StartFindSunSpirit(val15, FinishWithResultCallback, component6.GetPbDataId());
																		return;
																	}
																	FinishSendSelfEvent = val.FinishSendSelfEvent;
																	Entity val31 = EntitySystem.Instance.Get(contextEntityId.Value);
																	CreatureDataId = val31.GetComponent<CreatureDataComponent>().GetCreatureDataId();
																	TsInteractionUtils.RegisterOpenViewName(EUiViewName.SeekTraceView);
																	SeekTraceController.OpenSeekTrace(val14, contextEntityId.Value, (bool result) =>
																	{
																		if (result)
																		{
																			FinishCallback();
																		}
																	});
																	return;
																}
																TsInteractionUtils.RegisterOpenViewName(EUiViewName.CheckInteractionView);
																CheckInteractionOpenParam param2 = new CheckInteractionOpenParam
																{
																	Config = val13,
																	Context = GeneralContext.Copy(context)
																};
																UiManager.Instance.OpenView(EUiViewName.CheckInteractionView, param2);
																return;
															}
															FinishSendSelfEvent = val.FinishSendSelfEvent;
															Entity val32 = EntitySystem.Instance.Get(contextEntityId.Value);
															CreatureDataId = val32.GetComponent<CreatureDataComponent>().GetCreatureDataId();
															ItemInspectController.Instance.OpenItemInspect(val12, TsInteractionUtils.RegisterOpenViewName, (bool result) =>
															{
																if (result)
																{
																	FinishCallback();
																}
															});
															return;
														}
														FinishSendSelfEvent = val.FinishSendSelfEvent;
														Entity val33 = EntitySystem.Instance.Get(contextEntityId.Value);
														CreatureDataId = val33.GetComponent<CreatureDataComponent>().GetCreatureDataId();
														TsInteractionUtils.RegisterOpenViewName(EUiViewName.TuningStandView);
														TuningStandView.Params param3 = new TuningStandView.Params
														{
															Config = val11,
															Cb = FinishCallback
														};
														UiManager.Instance.OpenView(EUiViewName.TuningStandView, param3);
														return;
													}
													TsInteractionUtils.RegisterOpenViewName(EUiViewName.KingShipMainView);
													IKingShipMainViewOpenData kingShipOpenData = KingShipUtil.GetKingShipOpenData(val10.ReignsId);
													UiManager.Instance.OpenView(EUiViewName.KingShipLoadingView, kingShipOpenData);
													return;
												}
												TsInteractionUtils.RegisterOpenViewName(EUiViewName.LiuLiDaoLingView);
												UiManager.Instance.OpenView(EUiViewName.LiuLiDaoLingView);
												return;
											}
											FinishSendSelfEvent = val.FinishSendSelfEvent;
											Entity val34 = EntitySystem.Instance.Get(contextEntityId.Value);
											CreatureDataId = val34.GetComponent<CreatureDataComponent>().GetCreatureDataId();
											FishingQteController.Instance.OpenGameplay(val34, (bool success) =>
											{
												if (success)
												{
													TsInteractionUtils.RegisterOpenViewName(EUiViewName.FishingQteView);
												}
											});
											return;
										}
										if (context is GeneralLogicTreeContext generalLogicTreeContext)
										{
											EGeneralContextType? type = context.Type;
											if (type.HasValue && type == EGeneralContextType.GeneralLogicTree)
											{
												FinishSendSelfEvent = val.FinishSendSelfEvent;
												TsInteractionUtils.RegisterOpenViewName(EUiViewName.BigStuffedDollView);
												BigStuffedDollController.Instance.Open(val9.Id, generalLogicTreeContext.TreeConfigId, FinishCallback);
												return;
											}
										}
										Log.Instance.Error((ELogModule)10, (ELogAuthor)30, "大个布偶坚固岩石玩法开启失败：只能由行为中打开", default(ReadOnlySpan<(string, object)>));
										return;
									}
									LifePointView.Params param4 = new LifePointView.Params
									{
										Config = val8,
										EntityId = contextEntityId.Value,
										Callback = FinishCallback
									};
									FinishSendSelfEvent = val.FinishSendSelfEvent;
									Entity val35 = EntitySystem.Instance.Get(contextEntityId.Value);
									CreatureDataId = val35.GetComponent<CreatureDataComponent>().GetCreatureDataId();
									TsInteractionUtils.RegisterOpenViewName(EUiViewName.LifePointView);
									UiManager.Instance.OpenView(EUiViewName.LifePointView, param4);
									return;
								}
								LevelPickInteractController.Instance.EnterPickInteractModel(val7);
								return;
							}
							TsInteractionUtils.RegisterOpenViewName(EUiViewName.SignalDecodeView);
							SignalDecodeController.Instance.Open(val6.MorseCodeId);
							return;
						}
						FinishSendSelfEvent = val.FinishSendSelfEvent;
						Entity val36 = EntitySystem.Instance.Get(contextEntityId.Value);
						CreatureDataId = val36.GetComponent<CreatureDataComponent>().GetCreatureDataId();
						TsInteractionUtils.RegisterOpenViewName(EUiViewName.SignalDeviceChasingMoonView);
						SignalDeviceController.Instance.OpenGameplayChasingMoon(val5.Config, FinishCallback);
						return;
					}
					FinishSendSelfEvent = val.FinishSendSelfEvent;
					Entity val37 = EntitySystem.Instance.Get(contextEntityId.Value);
					CreatureDataId = val37.GetComponent<CreatureDataComponent>().GetCreatureDataId();
					TsInteractionUtils.RegisterOpenViewName(EUiViewName.SignalDeviceView);
					SignalDeviceController.Instance.OpenGameplay(val4.Config, FinishCallback);
					return;
				}
				TsInteractionUtils.RegisterOpenViewName(EUiViewName.SundialControlView);
				UiManager.Instance.OpenView(EUiViewName.SundialControlView);
				return;
			}
			TsInteractionUtils.RegisterOpenViewName(EUiViewName.SignalDecodeView);
			UiManager.Instance.OpenView(EUiViewName.SignalDecodeView, val3.SignalBreakId);
			return;
		}
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.CipherView);
		OpenCipher(val2.CipherId);
		return;
		IL_0b0a:
		if (val28 == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)94, "钢琴玩法开启失败：找不到实体", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CreatureDataComponent component7 = val28.GetComponent<CreatureDataComponent>();
		CreatureDataId = component7.GetCreatureDataId();
		FinishSendSelfEvent = val.FinishSendSelfEvent;
		FailSendSelfEvent = val.FailSendSelfEvent;
		PianoGameplayController.Instance.StartPianoGameplay(component7.GetPbDataId(), val25, FinishWithResultCallback);
	}

	private void OpenCipher(string cipherId)
	{
		CipherController.Instance.OpenCipherView(cipherId);
	}

	private void FinishCallbackImpl()
	{
		if (FinishSendSelfEvent != null)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(CreatureDataId, FinishSendSelfEvent);
		}
	}

	private void FinishWithResultCallbackImpl(bool result)
	{
		if (result && FinishSendSelfEvent != null)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(CreatureDataId, FinishSendSelfEvent);
		}
		if (!result && FailSendSelfEvent != null)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(CreatureDataId, FailSendSelfEvent);
		}
		FinishSendSelfEvent = null;
		FailSendSelfEvent = null;
	}
}
