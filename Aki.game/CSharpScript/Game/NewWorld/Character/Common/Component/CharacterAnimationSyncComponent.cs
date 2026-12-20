using System;
using System.Collections.Generic;
using System.Text;
using Aki.Protocol;
using CSharpScript.Game.Module.CombatMessage;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterAnimationSyncComponent : EntityComponent, IStaticVariableResetter
{
	private static TArray<int> animationStateListRef;

	private static TArray<int> specialStateListRef;

	private static TArray<int> animationStates;

	private static TArray<int> specialAnimationStates;

	[StaticVariableRuleIgnore]
	private static readonly int[] animationTagList;

	private const int MAX_ANIM_STATE_CHANGE_COUNT = 600;

	private static readonly int MaxStatesLength;

	protected BaseActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private CreatureDataComponent? CreatureDataComp;

	private readonly List<ITagTask> ListenTagChangedHandles = new List<ITagTask>();

	private int CheckModelId;

	private UAnimInstance? MainAnimInstanceInternal;

	private UAnimInstance? SpecialAnimInstanceInternal;

	private double LastCleanSendPendingTime;

	private readonly float CleanSendPendingInterval = 5f;

	protected UAnimInstance? MainAnimInstance
	{
		get
		{
			if (MainAnimInstanceInternal == null)
			{
				MainAnimInstanceInternal = ((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.MainAnimInstance;
				if (MainAnimInstanceInternal == null)
				{
					MainAnimInstanceInternal = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>()?.MainAnimInstance;
				}
			}
			return MainAnimInstanceInternal;
		}
	}

	private UAnimInstance? SpecialAnimInstance
	{
		get
		{
			if (SpecialAnimInstanceInternal == null)
			{
				SpecialAnimInstanceInternal = ((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.SpecialAnimInstance;
				if (SpecialAnimInstanceInternal == null)
				{
					SpecialAnimInstanceInternal = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>()?.SpecialAnimInstance;
				}
			}
			return SpecialAnimInstanceInternal;
		}
	}

	public override bool NeedClearInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterAnimationSyncComponent()
	{
		animationTagList = new int[13]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身右转融合"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身通用融合"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.专属Special动作"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.动画控制下半身右转融入"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.动画控制下半身右转融出"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.开启全身计算"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.快速进入"],
			GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.覆盖基础层动作"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.投掷"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.控物中"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.控物选取"],
			GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.进入投掷"]
		};
		MaxStatesLength = 600;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnEnd()
	{
		CombatMessageController.Instance.UnregisterAfterTick((EntityComponent)(object)this);
		return true;
	}

	protected override void OnActivate()
	{
		CombatMessageController.Instance.RegisterAfterTick((EntityComponent)(object)this, AfterTickInternal);
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CharacterMorphComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>();
		if (component != null && component.IsEnableMorph())
		{
			CheckModelId = CreatureDataComp?.GetModelConfig().ID ?? 0;
		}
		InitAnimationStates();
		if (TagComp != null)
		{
			int[] array = animationTagList;
			foreach (int value in array)
			{
				ITagTask item = TagComp.ListenForTagAddOrRemove(value, AnimationGameplayTagRequest);
				ListenTagChangedHandles.Add(item);
			}
		}
	}

	private void AfterTickInternal(float delta)
	{
		AfterTickInner(delta);
	}

	protected virtual void AfterTickInner(float delta)
	{
		TryPushAnimationStateChanged();
	}

	protected override bool OnClear()
	{
		foreach (ITagTask listenTagChangedHandle in ListenTagChangedHandles)
		{
			listenTagChangedHandle.EndTask();
		}
		return true;
	}

	private void InitAnimationStates()
	{
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		if (MainAnimInstance == null || !((UnrealObject)MainAnimInstance).IsValid())
		{
			return;
		}
		EntityComponentPb valueOrDefault = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.GetValueOrDefault("AnimationStateComponent");
		RepeatedField<int> val = ((valueOrDefault != null) ? valueOrDefault.AnimationStateComponent.AnimationStates : null);
		RepeatedField<int> val2 = ((valueOrDefault != null) ? valueOrDefault.AnimationStateComponent.SpecialStates : null);
		int? num;
		if (valueOrDefault == null)
		{
			num = null;
		}
		else
		{
			AnimationStateComponentPb animationStateComponent = valueOrDefault.AnimationStateComponent;
			num = ((animationStateComponent != null) ? new int?(animationStateComponent.ModelId) : ((int?)null));
		}
		int? num2 = num;
		if (ActorComp.IsMoveAutonomousProxy)
		{
			MainAnimInstance.SetStateMachineNetMode(false);
			AnimationStateInitPush();
		}
		else
		{
			MainAnimInstance.SetStateMachineNetMode(true);
			if (CheckModelId != 0 && num2 != CheckModelId)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("NotifyModelId", num2);
				buffer[1] = ("CheckModelId", CheckModelId);
				instance.Info(CombatLog.EDebugModule.Animation, entity, "动画状态机初始化, ModelId不匹配", buffer);
			}
			else if (val != null && val.Count > 0)
			{
				TArray<int> val3 = animationStateListRef;
				WorldGlobal.ToUeInt32Array((IList<int>?)val, val3);
				MainAnimInstance.SetStateOrdersReceivePending(val3);
				CombatLog.Instance.Info(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "动画状态机初始化成功", ("v", (object)OrderToString((IList<int>)val)));
			}
			else
			{
				CombatLog.Instance.Info(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "动画状态机初始化失败", default(ReadOnlySpan<(string, object)>));
			}
			if (val2 != null && val2.Count > 0)
			{
				TArray<int> val4 = specialStateListRef;
				WorldGlobal.ToUeInt32Array((IList<int>?)val2, val4);
				UAnimInstance? specialAnimInstance = SpecialAnimInstance;
				if (specialAnimInstance != null)
				{
					specialAnimInstance.SetStateOrdersReceivePending(val4);
				}
			}
			object obj;
			if (valueOrDefault == null)
			{
				obj = null;
			}
			else
			{
				AnimationStateComponentPb animationStateComponent2 = valueOrDefault.AnimationStateComponent;
				obj = ((animationStateComponent2 != null) ? animationStateComponent2.AnimationTags : null);
			}
			RepeatedField<int> val5 = (RepeatedField<int>)obj;
			if (val5 != null && val5.Count > 0)
			{
				foreach (int item in val5)
				{
					TagComp.AddTag(item);
				}
				CombatLog.Instance.Info(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "AnimationTags", ("tags", (object)string.Join(",", (IEnumerable<int>)val5)));
			}
		}
		object obj2;
		if (valueOrDefault == null)
		{
			obj2 = null;
		}
		else
		{
			AnimationStateComponentPb animationStateComponent3 = valueOrDefault.AnimationStateComponent;
			obj2 = ((animationStateComponent3 != null) ? animationStateComponent3.BoneVisibleDatas : null);
		}
		RepeatedField<BoneVisibleData> val6 = (RepeatedField<BoneVisibleData>)obj2;
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (component == null || val6 == null || val6.Count <= 0)
		{
			return;
		}
		foreach (BoneVisibleData item2 in val6)
		{
			component.HideBone(FNameUtil.GetDynamicFName(item2.BoneName).Value, !item2.Visible, sync: false);
		}
	}

	private void TryPushAnimationStateChanged()
	{
		if (MainAnimInstance == null || !((UnrealObject)MainAnimInstance).IsValid())
		{
			return;
		}
		if (!GameModeModel.Instance.IsMulti)
		{
			if (Time.Instance.NowSeconds > LastCleanSendPendingTime + (double)CleanSendPendingInterval)
			{
				MainAnimInstance.ClearStateOrdersSendPending();
				UAnimInstance? specialAnimInstance = SpecialAnimInstance;
				if (specialAnimInstance != null)
				{
					specialAnimInstance.ClearStateOrdersSendPending();
				}
				LastCleanSendPendingTime = Time.Instance.NowSeconds;
			}
		}
		else
		{
			if (!ActorComp.IsMoveAutonomousProxy)
			{
				return;
			}
			MainAnimInstance.GetStateOrdersSendPending(ref animationStateListRef);
			TArray<int> val = animationStateListRef;
			UAnimInstance? specialAnimInstance2 = SpecialAnimInstance;
			if (specialAnimInstance2 != null)
			{
				specialAnimInstance2.GetStateOrdersSendPending(ref specialStateListRef);
			}
			TArray<int> val2 = specialStateListRef;
			if (val.Num() > 0 || (SpecialAnimInstance != null && val2.Num() > 0))
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				WorldGlobal.ToTsArray(val, list);
				if (SpecialAnimInstance != null)
				{
					WorldGlobal.ToTsArray(val2, list2);
				}
				if (list.Count > MaxStatesLength || list2.Count > MaxStatesLength)
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity = ((EntityComponent)this).Entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("v", OrderToString(list));
					buffer[1] = ("length", list.Count);
					instance.Error(CombatLog.EDebugModule.Animation, entity, "状态机增量变化数组超长", buffer);
					AnimationStateInitPush();
				}
				else
				{
					AnimationStateChangedPush(((EntityComponent)this).Entity, list, list2);
				}
			}
		}
	}

	public void ClearOrders()
	{
		UAnimInstance? mainAnimInstance = MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.ClearStateOrdersReceivePending();
		}
		UAnimInstance? mainAnimInstance2 = MainAnimInstance;
		if (mainAnimInstance2 != null)
		{
			mainAnimInstance2.ClearStateOrdersSendPending();
		}
	}

	private void AnimationGameplayTagRequest(int tagId, bool add)
	{
		if (GameModeModel.Instance.IsMulti && ActorComp.IsMoveAutonomousProxy)
		{
			AnimationGameplayTagPush val = AnimationGameplayTagPush.Create();
			val.ChangedTagId = tagId;
			val.IsAdd = add;
			CombatNet.Instance.Send((EPushMessageId)15063, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	public void AnimationGameplayTagHandle(AnimationGameplayTagNotify data)
	{
		if (!ActorComp.IsMoveAutonomousProxy && TagComp != null)
		{
			if (data.IsAdd)
			{
				TagComp.AddTag(data.ChangedTagId);
			}
			else
			{
				TagComp.RemoveTag(data.ChangedTagId);
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void AnimationGameplayTagNotify(Entity? entity, AnimationGameplayTagNotify data, CombatCommon? combatCommon = null)
	{
		if (entity != null)
		{
			entity.GetComponent<CharacterAnimationSyncComponent>()?.AnimationGameplayTagHandle(data);
		}
	}

	public void AnimationStateChangedPush(Entity entity, IList<int> states, IList<int> specialStates)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			AnimationStateChangedPush val = AnimationStateChangedPush.Create();
			val.States.AddRange((IEnumerable<int>)states);
			val.SpecialStates.AddRange((IEnumerable<int>)specialStates);
			val.ModelId = CheckModelId;
			if (val.States.Count > 600 || val.SpecialStates.Count > 600)
			{
				CombatLog instance = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("States", OrderToString((IList<int>)val.States));
				buffer[1] = ("SpecialStates", OrderToString((IList<int>)val.SpecialStates));
				instance.Error(CombatLog.EDebugModule.Animation, entity, "状态机增量变化数组超长", buffer);
			}
			CombatNet.Instance.Send((EPushMessageId)29629, entity, (IMessage)(object)val);
		}
	}

	public void AnimationStateInitPush()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return;
		}
		MainAnimInstance.GetOriginStates(ref animationStateListRef);
		TArray<int> val = animationStateListRef;
		UAnimInstance? specialAnimInstance = SpecialAnimInstance;
		if (specialAnimInstance != null)
		{
			specialAnimInstance.GetOriginStates(ref specialStateListRef);
		}
		TArray<int> val2 = specialStateListRef;
		if (val.Num() > 0 || val2.Num() > 0)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			WorldGlobal.ToTsArray(val, list);
			WorldGlobal.ToTsArray(val2, list2);
			AnimationStateInitPush val3 = AnimationStateInitPush.Create();
			val3.States.AddRange((IEnumerable<int>)list);
			val3.SpecialStates.AddRange((IEnumerable<int>)list2);
			val3.ModelId = CheckModelId;
			if (val3.States.Count > 600 || val3.SpecialStates.Count > 600)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("States", OrderToString((IList<int>)val3.States));
				buffer[1] = ("SpecialStates", OrderToString((IList<int>)val3.SpecialStates));
				instance.Error(CombatLog.EDebugModule.Animation, entity, "状态机增量变化数组超长", buffer);
			}
			CombatLog.Instance.Info(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "动画状态机初始化请求", ("v", (object)OrderToString(list)));
			CombatNet.Instance.Send((EPushMessageId)18393, ((EntityComponent)this).Entity, (IMessage)(object)val3);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void AnimationStateChangedNotify(Entity? entity, AnimationStateChangedNotify data, CombatCommon? combatCommon = null)
	{
		BaseActorComponent baseActorComponent = ((entity != null) ? entity.GetComponent<BaseActorComponent>() : null);
		if (entity == null || baseActorComponent == null || baseActorComponent.IsMoveAutonomousProxy)
		{
			return;
		}
		CharacterAnimationSyncComponent component = entity.GetComponent<CharacterAnimationSyncComponent>();
		if (component.CheckModelId != 0 && data.ModelId != component.CheckModelId)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NotifyModelId", data.ModelId);
			buffer[1] = ("CheckModelId", component.CheckModelId);
			instance.Info(CombatLog.EDebugModule.Animation, entity, "动画状态机修改通知, ModelId不匹配", buffer);
			return;
		}
		WorldGlobal.ToUeInt32Array((IList<int>?)data.States, animationStates);
		WorldGlobal.ToUeInt32Array((IList<int>?)data.SpecialStates, specialAnimationStates);
		if (component != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.SetStateOrdersReceivePending(animationStates);
			}
		}
		if (component != null)
		{
			UAnimInstance? specialAnimInstance = component.SpecialAnimInstance;
			if (specialAnimInstance != null)
			{
				specialAnimInstance.SetStateOrdersReceivePending(specialAnimationStates);
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PackAnimChangedNotify(Entity? entity, PackAnimChangedNotify info, CombatCommon? combatCommon = null)
	{
		foreach (AnimStateChangeInfoList item in info.EntityAnimState)
		{
			long entityId = item.EntityId;
			EntityHandle? entity2 = CreatureModel.Instance.GetEntity(entityId);
			object obj;
			if (entity2 == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity3 = entity2.Entity;
				obj = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			object obj2;
			if (entity2 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity4 = entity2.Entity;
				obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterAnimationSyncComponent>() : null);
			}
			CharacterAnimationSyncComponent characterAnimationSyncComponent = (CharacterAnimationSyncComponent)obj2;
			if (baseActorComponent == null || characterAnimationSyncComponent == null || baseActorComponent.IsMoveAutonomousProxy)
			{
				continue;
			}
			foreach (AnimStateChangeInfo animStateChangeInfo in item.AnimStateChangeInfos)
			{
				if (characterAnimationSyncComponent.CheckModelId != 0 && animStateChangeInfo.ModelId != characterAnimationSyncComponent.CheckModelId)
				{
					CombatLog instance = CombatLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("NotifyModelId", ((EntityComponent)baseActorComponent).Entity);
					buffer[1] = ("CheckModelId", characterAnimationSyncComponent.CheckModelId);
					instance.Info(CombatLog.EDebugModule.Animation, entity, "动画状态机修改通知, ModelId不匹配", buffer);
					continue;
				}
				WorldGlobal.ToUeInt32Array((IList<int>?)animStateChangeInfo.States, animationStates);
				WorldGlobal.ToUeInt32Array((IList<int>?)animStateChangeInfo.SpecialStates, specialAnimationStates);
				if (characterAnimationSyncComponent != null)
				{
					UAnimInstance? mainAnimInstance = characterAnimationSyncComponent.MainAnimInstance;
					if (mainAnimInstance != null)
					{
						mainAnimInstance.SetStateOrdersReceivePending(animationStates);
					}
				}
				if (characterAnimationSyncComponent != null)
				{
					UAnimInstance? specialAnimInstance = characterAnimationSyncComponent.SpecialAnimInstance;
					if (specialAnimInstance != null)
					{
						specialAnimInstance.SetStateOrdersReceivePending(specialAnimationStates);
					}
				}
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void AnimationStateInitNotify(Entity? entity, AnimationStateInitNotify data, CombatCommon? combatCommon = null)
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Animation, entity, "动画状态机初始化通知", ("v", (object)OrderToString((IList<int>)data.States)));
		CharacterAnimationSyncComponent component = entity.GetComponent<CharacterAnimationSyncComponent>();
		if (component.CheckModelId != 0 && data.ModelId != component.CheckModelId)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NotifyModelId", data.ModelId);
			buffer[1] = ("CheckModelId", component.CheckModelId);
			instance.Info(CombatLog.EDebugModule.Animation, entity, "动画状态机初始化通知, ModelId不匹配", buffer);
			return;
		}
		TArray<int> val = new TArray<int>();
		WorldGlobal.ToUeInt32Array((IList<int>?)data.States, val);
		UAnimInstance? mainAnimInstance = component.MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.SetStateOrdersReceivePending(val);
		}
		if (component.SpecialAnimInstance != null)
		{
			TArray<int> val2 = new TArray<int>();
			WorldGlobal.ToUeInt32Array((IList<int>?)data.SpecialStates, val2);
			component.SpecialAnimInstance.SetStateOrdersReceivePending(val2);
		}
	}

	public static string OrderToString(IList<int> states)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = -1;
		while (num + 5 <= states.Count)
		{
			int value = states[++num];
			int num2 = states[++num];
			int num3 = num + num2;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(value);
			stringBuilder3.Append(ref handler);
			while (num + 3 <= num3)
			{
				int value2 = states[++num];
				num++;
				int num4 = states[++num];
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral("=>");
				handler.AppendFormatted(value2);
				stringBuilder4.Append(ref handler);
				num += num4;
			}
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	public void RebuildAnimationStates(bool needCheckModelId = true)
	{
		UAnimInstance val = ((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.MainAnimInstance;
		if (val != null)
		{
			MainAnimInstanceInternal = val;
			if (needCheckModelId)
			{
				CheckModelId = CreatureDataComp?.GetModelConfig().ID ?? 0;
			}
			else
			{
				CheckModelId = 0;
			}
			InitAnimationStates();
		}
		else
		{
			MainAnimInstanceInternal = null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		animationStateListRef = new TArray<int>();
		specialStateListRef = new TArray<int>();
		animationStates = new TArray<int>();
		specialAnimationStates = new TArray<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		animationStateListRef = null;
		specialStateListRef = null;
		animationStates = null;
		specialAnimationStates = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterAnimationSyncComponent characterAnimationSyncComponent = (CharacterAnimationSyncComponent)(object)componentTemplate;
		if (characterAnimationSyncComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterAnimationSyncComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterAnimationSyncComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterAnimationSyncComponent.ListenTagChangedHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ListenTagChangedHandles), "ListenTagChangedHandles"))
		{
			return false;
		}
		CheckModelId = characterAnimationSyncComponent.CheckModelId;
		if (characterAnimationSyncComponent.MainAnimInstanceInternal == null)
		{
			MainAnimInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainAnimInstanceInternal), "MainAnimInstanceInternal"))
		{
			return false;
		}
		if (characterAnimationSyncComponent.SpecialAnimInstanceInternal == null)
		{
			SpecialAnimInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpecialAnimInstanceInternal), "SpecialAnimInstanceInternal"))
		{
			return false;
		}
		LastCleanSendPendingTime = characterAnimationSyncComponent.LastCleanSendPendingTime;
		return true;
	}
}
