using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

public class QuestFailedBehaviorNode(int NodeId) : BehaviorNodeBase(NodeId), IStaticVariableResetter
{
	public const int STALK_FAILED_DELAY_TIME = 1000;

	public ITimerUiConfig? TimerUiConfig;

	public int? TimerTotalSeconds;

	public bool? CanGiveUp;

	private bool? SneakState;

	private bool RegisterSneakyNotify;

	private bool? NeedConfirm;

	private Nullable TransitionType;

	public string? GiveUpText;

	public string? GiveUpConfirmText;

	private List<int> EntitiesMonitorStalkAlert = new List<int>();

	private bool IsRequesting;

	public bool NeedRequiresSecondConfirmation;

	private RangeFailedParameterContext? RangeFailedParameterContext;

	private static RangeFailedEffectHandler? RangeFailedEffectChainInternal;

	public override EBtNode NodeType => (EBtNode)2;

	public bool? NeedSecondaryConfirm => NeedConfirm;

	public Nullable NowTransitionType => TransitionType;

	public RangeFailedEffectHandler RangeFailedEffectChain
	{
		get
		{
			if (RangeFailedEffectChainInternal == null)
			{
				RangeFailedEffectRangeEntitiesHandler rangeFailedEffectRangeEntitiesHandler = new RangeFailedEffectRangeEntitiesHandler();
				RangeFailedEffectFixedPointHandler next = new RangeFailedEffectFixedPointHandler();
				rangeFailedEffectRangeEntitiesHandler.SetNext(next);
				RangeFailedEffectChainInternal = rangeFailedEffectRangeEntitiesHandler;
			}
			return RangeFailedEffectChainInternal;
		}
	}

	static QuestFailedBehaviorNode()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnCreate(IBtNode config)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (config == null || (int)config.Type != 2)
		{
			return false;
		}
		IQuestFailedCondition failedCondition = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		bool? needConfirm;
		if (failedCondition == null)
		{
			needConfirm = null;
		}
		else
		{
			IFailedTeleport failedTeleport = failedCondition.FailedTeleport;
			needConfirm = ((failedTeleport != null) ? new bool?(failedTeleport.IsConfirm) : ((bool?)null));
		}
		NeedConfirm = needConfirm;
		IQuestFailedCondition failedCondition2 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		Nullable transitionType;
		if (failedCondition2 == null)
		{
			transitionType = null;
		}
		else
		{
			IFailedTeleport failedTeleport2 = failedCondition2.FailedTeleport;
			if (failedTeleport2 == null)
			{
				transitionType = null;
			}
			else
			{
				ITeleportTransitionType transitionOption = failedTeleport2.TransitionOption;
				transitionType = ((transitionOption != null) ? new Nullable(transitionOption.Type) : ((Nullable)null));
			}
		}
		TransitionType = transitionType;
		IQuestFailedCondition failedCondition3 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		object timerUiConfig;
		if (failedCondition3 == null)
		{
			timerUiConfig = null;
		}
		else
		{
			ITimerConfig timer = failedCondition3.Timer;
			timerUiConfig = ((timer != null) ? timer.UiConfig : null);
		}
		TimerUiConfig = (ITimerUiConfig?)timerUiConfig;
		IQuestFailedCondition failedCondition4 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		int? timerTotalSeconds;
		if (failedCondition4 == null)
		{
			timerTotalSeconds = null;
		}
		else
		{
			ITimerConfig timer2 = failedCondition4.Timer;
			timerTotalSeconds = ((timer2 != null) ? timer2.Time : ((int?)null));
		}
		TimerTotalSeconds = timerTotalSeconds;
		IQuestFailedCondition failedCondition5 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		IRangeLimitingCondition val = ((failedCondition5 != null) ? failedCondition5.RangeLimiting : null);
		if (val != null)
		{
			RangeFailedParameterContext = new RangeFailedParameterContext(val);
		}
		IQuestFailedCondition failedCondition6 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		bool? flag;
		if (failedCondition6 == null)
		{
			flag = null;
		}
		else
		{
			IRangeLimitingCondition rangeLimiting = failedCondition6.RangeLimiting;
			flag = ((rangeLimiting != null) ? rangeLimiting.RequiresSecondConfirmation : ((bool?)null));
		}
		bool? flag2 = flag;
		NeedRequiresSecondConfirmation = flag2 == true;
		IQuestFailedCondition failedCondition7 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		if (((failedCondition7 != null) ? failedCondition7.SneakPlayCondition : null) != null)
		{
			AddSneakEvent();
		}
		IQuestFailedCondition failedCondition8 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		object obj;
		if (failedCondition8 == null)
		{
			obj = null;
		}
		else
		{
			IQuestFailedConditionEntityAlert entityAlert = failedCondition8.EntityAlert;
			obj = ((entityAlert != null) ? entityAlert.EntityIds : null);
		}
		if (obj != null && ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition.EntityAlert.EntityIds.Count > 0)
		{
			EntitiesMonitorStalkAlert = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition.EntityAlert.EntityIds;
			AddStalkEvent();
		}
		IQuestFailedCondition failedCondition9 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		CanGiveUp = ((failedCondition9 != null) ? failedCondition9.CanGiveUp : ((bool?)null));
		IQuestFailedCondition failedCondition10 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		GiveUpText = ((failedCondition10 != null) ? failedCondition10.TidGiveUpText : null);
		IQuestFailedCondition failedCondition11 = ((IQuestFailedBtNode)((config is IQuestFailedBtNode) ? config : null)).FailedCondition;
		GiveUpConfirmText = ((failedCondition11 != null) ? failedCondition11.TidGiveUpConfirmText : null);
		if (CanGiveUp == true)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("TreeConfigId", TreeConfigId);
			buffer[1] = ("TreeIncId", TreeIncId);
			buffer[2] = ("NodeId", NodeId);
			buffer[3] = ("GiveUpTextKey", GiveUpText);
			buffer[4] = ("ConfirmTextKey", GiveUpConfirmText);
			buffer[5] = ("UseDbConfig", true);
			instance.Info((ELogModule)157, (ELogAuthor)96, "[GiveUpConfirm] 创建允许放弃的失败节点", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	protected override void OnNodeActive()
	{
		if (CanGiveUp == true)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TreeConfigId", TreeConfigId);
			buffer[1] = ("TreeIncId", TreeIncId);
			buffer[2] = ("NodeId", NodeId);
			buffer[3] = ("ConfirmTextKey", GiveUpConfirmText);
			instance.Info((ELogModule)157, (ELogAuthor)96, "[GiveUpConfirm] 激活允许放弃的失败节点", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (RangeFailedParameterContext != null)
		{
			RangeFailedEffectChain.Handle(RangeFailedParameterContext);
		}
	}

	protected override void OnNodeDeActive(bool success)
	{
		StopFailRangeEffect();
		if (RegisterSneakyNotify)
		{
			AddOrRemoveSneakBuff(isAdd: false);
		}
		RemoveSneakEvent();
		RemoveStalkEvent();
		if (RangeFailedParameterContext != null)
		{
			RangeFailedParameterContext.Clear();
			RangeFailedParameterContext = null;
		}
		base.OnNodeDeActive(success);
		if (QuestNewController.Instance.QuestRangeFailWarningTreeId == TreeIncId)
		{
			QuestNewController.Instance.HideCancelRangeFailWaringEffect();
		}
	}

	private void AddSneakEvent()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		AddOrRemoveSneakBuff(isAdd: true);
		RegisterSneakyNotify = true;
		Net.Instance.Register((ENotifyMessageId)20995, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SneakNotify val2 = (SneakNotify)msg;
			long num = MathUtils.Instance.LongToBigInt(val2.EndTime);
			SneakState = num != 0;
			EventSystem.Instance.Emit(EEventName.OnSneakFoundChange, SneakState.Value, num);
		}));
		if ((int)BtType == 0)
		{
			return;
		}
		EventSystem.Instance.Emit(EEventName.SneakStart);
		int? behaviorTreeOwnerId = GeneralLogicTreeModel.Instance.GetBehaviorTreeOwnerId(TreeIncId);
		SneakTimeRequest val = SneakTimeRequest.Create();
		val.TreeOwnerId = behaviorTreeOwnerId.Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(TreeIncId);
		Net.Instance.Call((ERequestMessageId)27422, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SneakTimeResponse val2 = (SneakTimeResponse)msg;
			if ((int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 25213);
			}
		}), 0);
	}

	private void RemoveSneakEvent()
	{
		EventSystem.Instance.Emit(EEventName.SneakEnd);
		if (EventSystem.Instance.Has(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged)))
		{
			EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		}
		if (RegisterSneakyNotify)
		{
			Net.Instance.UnRegister((ENotifyMessageId)20995);
			RegisterSneakyNotify = false;
		}
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		AddOrRemoveSneakBuff(!isInBattleState);
		if (isInBattleState == SneakState || (int)BtType == 0)
		{
			return;
		}
		SneakState = isInBattleState;
		if (!isInBattleState)
		{
			EventSystem.Instance.Emit(EEventName.OnSneakFoundChange, SneakState.Value, 0L);
		}
		int? behaviorTreeOwnerId = GeneralLogicTreeModel.Instance.GetBehaviorTreeOwnerId(TreeIncId);
		SneakRequest val = SneakRequest.Create();
		val.TreeOwnerId = behaviorTreeOwnerId.Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(TreeIncId);
		val.NodeId = NodeId;
		val.IsStart = isInBattleState;
		Net.Instance.Call((ERequestMessageId)27744, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected I4, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			SneakResponse val2 = (SneakResponse)msg;
			int num = (int)val2.ErrorId;
			if (num != 0 && num != 600067 && num != 1000054)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 15149);
			}
		}), 0);
	}

	private void AddStalkEvent()
	{
		EventSystem.Instance.Add(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound));
	}

	private void RemoveStalkEvent()
	{
		if (EventSystem.Instance.Has(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound)))
		{
			EventSystem.Instance.Remove(EEventName.OnStalkFound, (Delegate)new Action<int>(OnStalkFound));
		}
	}

	private void OnStalkFound(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		Entity val = EntitySystem.Instance.Get(id);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		int pbDataId = val.GetComponent<CreatureDataComponent>().GetPbDataId();
		if (!EntitiesMonitorStalkAlert.Contains(pbDataId))
		{
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (!IsRequesting)
			{
				IsRequesting = true;
				EventSystem.Instance.Emit(EEventName.OnStalkFailed);
				RequestStalkFailed();
			}
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void RequestStalkFailed()
	{
		int? behaviorTreeOwnerId = GeneralLogicTreeModel.Instance.GetBehaviorTreeOwnerId(TreeIncId);
		NpcTraceFailedRequest val = NpcTraceFailedRequest.Create();
		val.TreeOwnerId = behaviorTreeOwnerId.Value;
		val.TreeIncId = MathUtils.Instance.BigIntToLong(TreeIncId);
		val.NodeId = NodeId;
		Net.Instance.Call((ERequestMessageId)18693, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NpcTraceFailedResponse val2 = (NpcTraceFailedResponse)msg;
			if ((int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 26415);
			}
		}), 0);
	}

	private void AddOrRemoveSneakBuff(bool isAdd)
	{
		CharacterBuffComponent component = Global.BaseCharacter.GetEntityNoBlueprint().GetComponent<CharacterBuffComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			if (isAdd)
			{
				component.AddBuff(70000049L, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "QuestFailedBehaviorNode"
				});
			}
			else
			{
				component.RemoveBuff(70000049L, -1, "QuestFailedBehaviorNode");
			}
		}
	}

	public bool IsFadeInScreen()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		return (int)TransitionType.GetValueOrDefault() == 4;
	}

	private void StopFailRangeEffect()
	{
		if (RangeFailedParameterContext != null)
		{
			RangeFailedEffectChain.Stop(RangeFailedParameterContext);
		}
	}

	public bool IsOutFailRange(Vector itemPosition)
	{
		if (RangeFailedParameterContext != null)
		{
			if (RangeFailedParameterContext.FailRangeCheck != null)
			{
				if (!RangeFailedParameterContext.FailRangeCheck.MapCheckReachedPosition(itemPosition).HasValue)
				{
					return true;
				}
				return false;
			}
			if (RangeFailedParameterContext.RangeFailedEffectCenterPos != null)
			{
				_ = RangeFailedParameterContext.RangeFailedEffectRadius;
				return Vector.DistXY(RangeFailedParameterContext.RangeFailedEffectCenterPos, itemPosition) > (double)RangeFailedParameterContext.RangeFailedEffectRadius;
			}
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RangeFailedEffectChainInternal = null;
	}
}
