using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Plot.Flow;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CharacterFlowLogic
{
	private const float DEFAULT_WAIT_TIME = 3f;

	private const float DEFAULT_LOOP_TIME = 10f;

	private readonly int EntityConfigId;

	protected readonly BaseActorComponent? ActorComp;

	protected readonly PawnHeadInfoComponent? HeadInfoComp;

	protected readonly List<IConditionBubbleData> FlowInfoList = new List<IConditionBubbleData>();

	protected readonly List<IConditionBubbleData> TempFlowInfoList = new List<IConditionBubbleData>();

	protected IConditionBubbleData? CurrentFlowInfo;

	protected List<int> EntityList = new List<int>();

	private bool? StaticIsAudioOccludedByScene;

	private bool? StaticIsPlayMouthAnim;

	protected List<ITalkItem>? CurrentTalkItems;

	protected int CurrentTalkId;

	protected AddPlayBubble? DynamicFlowData;

	public bool IsPause = true;

	public bool EnableUpdate;

	protected bool IsExecuteFlowEndInternal = true;

	protected double WaitSecondsRemain;

	protected bool IsWaitForDialogueUi;

	protected bool IsExecuteFlowEnd
	{
		get
		{
			return IsExecuteFlowEndInternal;
		}
		set
		{
			if (IsExecuteFlowEndInternal != value)
			{
				IsExecuteFlowEndInternal = value;
				HeadInfoComp?.UpdateDialogUseState(!value);
			}
		}
	}

	public bool IsPlaying => !IsExecuteFlowEnd;

	protected bool IsAudioOccludedByScene
	{
		get
		{
			AddPlayBubble? dynamicFlowData = DynamicFlowData;
			return ((dynamicFlowData != null) ? dynamicFlowData.IsAudioOccludedByScene : ((bool?)null)) ?? (StaticIsAudioOccludedByScene == true);
		}
	}

	protected bool IsPlayMouthAnim
	{
		get
		{
			AddPlayBubble? dynamicFlowData = DynamicFlowData;
			return ((dynamicFlowData != null) ? dynamicFlowData.IsPlayMouthAnim : ((bool?)null)) ?? (StaticIsPlayMouthAnim == true);
		}
	}

	public bool IsShowDialogue()
	{
		if (!IsExecuteFlowEnd && EnableUpdate && WaitSecondsRemain > 0.0)
		{
			return !IsWaitForDialogueUi;
		}
		return false;
	}

	public CharacterFlowLogic(BaseActorComponent actorComp, BubbleComponent bubbleData)
	{
		ActorComp = actorComp;
		HeadInfoComp = ((EntityComponent)actorComp).Entity.GetComponent<PawnHeadInfoComponent>();
		TempFlowInfoList = new List<IConditionBubbleData>();
		EntityConfigId = ActorComp.CreatureData.GetPbDataId();
		if (bubbleData != null)
		{
			EntityList = bubbleData.NpcIds;
			FlowInfoList = bubbleData.Flows;
			StaticIsAudioOccludedByScene = bubbleData.IsAudioOccludedByScene;
			StaticIsPlayMouthAnim = bubbleData.IsPlayMouthAnim;
		}
	}

	public virtual void Tick(float deltaSeconds)
	{
		if (!EnableUpdate || IsWaitForDialogueUi)
		{
			return;
		}
		WaitSecondsRemain -= deltaSeconds;
		if (!(WaitSecondsRemain <= 0.0))
		{
			return;
		}
		if (IsExecuteFlowEnd)
		{
			if (!IsPause)
			{
				StartFlow();
			}
			else
			{
				EnableUpdate = false;
			}
		}
		else
		{
			PlayTalk(CurrentTalkId + 1);
		}
	}

	public void StartFlow()
	{
		FindRandomFlow();
		PlayFlow();
	}

	public void StopFlow()
	{
		IsExecuteFlowEnd = true;
		WaitSecondsRemain = 0.0;
		List<int> list = null;
		list = ((DynamicFlowData == null) ? EntityList : DynamicFlowData.EntityIds);
		if (list != null && list.Count >= 2)
		{
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				Entity entity = GetEntity(list[i]);
				if (entity != null)
				{
					entity.GetComponent<CharacterFlowComponent>()?.RemoveFlowActions();
				}
			}
		}
		else
		{
			((EntityComponent)ActorComp).Entity.GetComponent<CharacterFlowComponent>()?.RemoveFlowActions();
		}
	}

	protected void PlayFlow()
	{
		if (CurrentFlowInfo == null && DynamicFlowData == null)
		{
			HandleFlowEnd();
		}
		else
		{
			if (!IsFlowActorsReady())
			{
				return;
			}
			IBubbleIndex val = null;
			int value = 0;
			if (DynamicFlowData != null)
			{
				val = DynamicFlowData.Flow;
				IBubbleIndex flow = DynamicFlowData.Flow;
				value = ((flow != null) ? flow.StateId : ((int?)null)).GetValueOrDefault();
			}
			else
			{
				IBubbleData flow2 = CurrentFlowInfo.Flow;
				if (flow2 != null)
				{
					val = flow2.FlowIndex;
					IBubbleIndex flowIndex = flow2.FlowIndex;
					value = ((flowIndex != null) ? flowIndex.StateId : ((int?)null)).GetValueOrDefault();
				}
			}
			if (val == null)
			{
				HandleFlowEnd();
				return;
			}
			ShowTalk randomFlow = FlowConfig.Instance.GetRandomFlow(((IFlowIndex)val).FlowListName, ((IFlowIndex)val).FlowId, ((UnrealUObject)ActorComp.Owner).GetName(), value);
			if (randomFlow != null)
			{
				CurrentTalkItems = randomFlow.TalkItems;
				IsExecuteFlowEnd = false;
				PlayTalk(0);
				TryToSendLogReport(val);
			}
			else
			{
				HandleFlowEnd();
			}
		}
	}

	protected virtual void PlayTalk(int id)
	{
		CurrentTalkId = id;
		List<ITalkItem> currentTalkItems = CurrentTalkItems;
		if (id >= currentTalkItems.Count)
		{
			HandleFlowEnd();
			return;
		}
		object obj;
		if (DynamicFlowData == null)
		{
			IConditionBubbleData? currentFlowInfo = CurrentFlowInfo;
			obj = ((currentFlowInfo != null) ? currentFlowInfo.Flow.FlowIndex : null);
		}
		else
		{
			obj = DynamicFlowData.Flow;
		}
		IBubbleIndex val = (IBubbleIndex)obj;
		List<int> list = ((DynamicFlowData != null) ? DynamicFlowData.EntityIds : EntityList);
		ITalkItem val2 = currentTalkItems[id];
		Entity entity = ((EntityComponent)ActorComp).Entity;
		if (list != null && list.Count >= 2)
		{
			int flowActorIndex = SimpleNpcFlowConditionChecker.GetFlowActorIndex(val2.WhoId.Value);
			if (flowActorIndex == -1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer[1] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer[2] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer[3] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer[4] = ("TalkId", id);
				instance.Error((ELogModule)33, (ELogAuthor)51, "请配置演出目标", (ReadOnlySpan<(string, object)>)buffer);
				PlayTalk(id + 1);
				return;
			}
			if (flowActorIndex >= list.Count)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer2[1] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer2[2] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer2[3] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer2[4] = ("Index", flowActorIndex);
				instance2.Error((ELogModule)33, (ELogAuthor)51, "演出目标索引越界", (ReadOnlySpan<(string, object)>)buffer2);
				PlayTalk(id + 1);
				return;
			}
			int num = list[flowActorIndex];
			entity = GetEntity(num);
			if (entity == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
				buffer3[0] = ("MasterPbDataId", ActorComp.CreatureData.GetPbDataId());
				buffer3[1] = ("ActorPbDataId", num);
				buffer3[2] = ("FlowName", (val != null) ? ((IFlowIndex)val).FlowListName : null);
				buffer3[3] = ("FlowId", (val != null) ? new int?(((IFlowIndex)val).FlowId) : ((int?)null));
				buffer3[4] = ("StateId", (val != null) ? val.StateId : ((int?)null));
				buffer3[5] = ("Index", flowActorIndex);
				instance3.Warn((ELogModule)33, (ELogAuthor)51, "播放多人冒泡时找不到演员,停止冒泡", (ReadOnlySpan<(string, object)>)buffer3);
				HandleFlowEnd();
				return;
			}
		}
		if (HandleTalkAction(entity, val2))
		{
			IsExecuteFlowEnd = false;
			if (WaitSecondsRemain <= 0.0)
			{
				WaitSecondsRemain = GetWaitSeconds(val2);
			}
			ActorComp.CreatureData.GetPbDataId();
			GetFlowText(val2.TidTalk);
		}
		else
		{
			PlayTalk(id + 1);
		}
	}

	protected virtual bool HandleTalkAction(Entity entity, ITalkItem config)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			return false;
		}
		bool result = false;
		string flowText = GetFlowText(config.TidTalk);
		if (flowText != null)
		{
			result = true;
			WaitSecondsRemain = GetWaitSeconds(config);
			double num = WaitSecondsRemain + 0.05000000074505806;
			IsWaitForDialogueUi = true;
			PawnHeadInfoComponent component = entity.GetComponent<PawnHeadInfoComponent>();
			if (component != null)
			{
				UniTaskExtensions.ContinueWith<bool>(component.SetDialogueText(flowText, (float)num), (Func<bool>)(() => IsWaitForDialogueUi = false));
			}
		}
		return result;
	}

	protected void HandleFlowEnd()
	{
		IsExecuteFlowEnd = true;
		IsWaitForDialogueUi = false;
		if (DynamicFlowData != null)
		{
			WaitSecondsRemain = ((float?)DynamicFlowData.WaitTime) ?? 10f;
			DynamicFlowActorInfo dynamicFlowActorInfo = new DynamicFlowActorInfo();
			dynamicFlowActorInfo.PbDataId = ActorComp.CreatureData.GetPbDataId();
			dynamicFlowActorInfo.CreatureId = ActorComp.CreatureData.GetCreatureDataId();
			DynamicFlowController.Instance.GetDynamicFlowByMasterActorInfo(dynamicFlowActorInfo).Callback?.Invoke();
		}
		else if (CurrentFlowInfo != null)
		{
			IBubbleData flow = CurrentFlowInfo.Flow;
			float num = 10f;
			if (flow != null && flow.WaitTime != 0)
			{
				num = flow.WaitTime;
			}
			WaitSecondsRemain = num;
		}
		ResetFlowState();
	}

	protected virtual void ResetFlowState()
	{
		CurrentTalkItems = null;
		CurrentTalkId = 0;
		CurrentFlowInfo = null;
		DynamicFlowData = null;
	}

	protected void FindRandomFlow()
	{
		if (FindDynamicFlow())
		{
			return;
		}
		TempFlowInfoList.Clear();
		CurrentFlowInfo = null;
		foreach (IConditionBubbleData flowInfo in FlowInfoList)
		{
			if (LevelGeneralController.Instance.CheckConditionNew(flowInfo.Condition, ActorComp.Owner, EntityContext.Create(((ObjectBase)((EntityComponent)ActorComp).Entity).Id)))
			{
				TempFlowInfoList.Add(flowInfo);
			}
		}
		CurrentFlowInfo = ObjectUtils.GetRandomArrayItem<IConditionBubbleData>((IList<IConditionBubbleData>)TempFlowInfoList);
	}

	public void ResetWaitTime()
	{
		WaitSecondsRemain = 0.0;
	}

	public bool HasValidFlow()
	{
		return FlowInfoList.Count > 0;
	}

	protected Entity? GetEntity(int pbDataId)
	{
		return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(pbDataId)?.Entity;
	}

	protected float GetWaitSeconds(ITalkItem config, float offset = 0f)
	{
		return (config.WaitTime ?? 3f) + offset;
	}

	protected string? GetFlowText(string? textId)
	{
		if (!string.IsNullOrEmpty(textId))
		{
			return PublicUtil.Instance.GetFlowConfigLocalText(textId);
		}
		return null;
	}

	private void TryToSendLogReport(IBubbleIndex flowIndex)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		PlayFlowLogData playFlowLogData = new PlayFlowLogData();
		playFlowLogData.i_bubble_type = ((DynamicFlowData == null) ? 1 : 2);
		playFlowLogData.s_flow_file = ((IFlowIndex)flowIndex).FlowListName;
		playFlowLogData.i_flow_id = ((IFlowIndex)flowIndex).FlowId;
		playFlowLogData.i_flow_status_id = flowIndex.StateId.GetValueOrDefault();
		playFlowLogData.i_config_id = EntityConfigId;
		playFlowLogData.i_area_id = AreaModel.Instance.GetCurrentAreaId();
		Area value = AreaModel.Instance.AreaInfo.Value;
		playFlowLogData.i_father_area_id = value.Father;
		Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
		playFlowLogData.f_pos_x = (float)actorLocationProxy.X;
		playFlowLogData.f_pos_y = (float)actorLocationProxy.Y;
		playFlowLogData.f_pos_z = (float)actorLocationProxy.Z;
		LogReportController.Instance.LogReport(playFlowLogData);
	}

	public void HideDialogueText()
	{
		IsWaitForDialogueUi = false;
		HeadInfoComp?.HideDialogueText();
	}

	public bool HasDynamicFlow()
	{
		return DynamicFlowData != null;
	}

	protected bool FindDynamicFlow()
	{
		DynamicFlowActorInfo dynamicFlowActorInfo = new DynamicFlowActorInfo();
		dynamicFlowActorInfo.PbDataId = ActorComp.CreatureData.GetPbDataId();
		dynamicFlowActorInfo.CreatureId = ActorComp.CreatureData.GetCreatureDataId();
		CharacterDynamicFlowData dynamicFlowByMasterActorInfo = DynamicFlowController.Instance.GetDynamicFlowByMasterActorInfo(dynamicFlowActorInfo);
		DynamicFlowData = dynamicFlowByMasterActorInfo?.BubbleData;
		if (dynamicFlowByMasterActorInfo == null)
		{
			return false;
		}
		return true;
	}

	protected bool IsFlowActorsReady()
	{
		List<int> list = null;
		list = ((DynamicFlowData == null) ? EntityList : DynamicFlowData.EntityIds);
		if (list == null || list.Count == 0)
		{
			BaseActorComponent? actorComp = ActorComp;
			if (actorComp == null)
			{
				return false;
			}
			return ((EntityComponent)actorComp).Entity.IsInit;
		}
		foreach (int item in list)
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
			if (entityByPbDataId == null || !entityByPbDataId.IsInit)
			{
				return false;
			}
		}
		return true;
	}
}
