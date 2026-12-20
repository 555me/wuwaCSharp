using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

public class BaseMontageComponent : EntityComponent, IStaticVariableResetter
{
	protected readonly Dictionary<string, UAnimMontage> MontageMapByName = new Dictionary<string, UAnimMontage>();

	protected readonly Dictionary<string, string> MontagePathMapByName = new Dictionary<string, string>();

	private readonly Dictionary<string, bool> MontageNeedPush2ServerMapByName = new Dictionary<string, bool>();

	private readonly HashSet<string> TaskForcePushMontageSet = new HashSet<string>();

	private readonly List<UAsyncTaskPlayMontageAndWait> CachedTask = new List<UAsyncTaskPlayMontageAndWait>();

	private static TSet<string>? AnimNotifyClass2Server;

	public static bool RemainedTriggerOn;

	private int IncHandleId;

	public long? MontageTaskMessageId;

	private readonly Dictionary<int, MontageTask> MontageTaskMap = new Dictionary<int, MontageTask>();

	private readonly Queue<MontageInfo> MontageInfoQueue = new Queue<MontageInfo>(4);

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static BaseMontageComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		if (AnimNotifyClass2Server == null)
		{
			TSet<string> val = new TSet<string>();
			val.Add("TsAnimNotifyAddBuff_C");
			val.Add("TsAnimNotifyAddTag_C");
			val.Add("TsAnimNotifySkillBehavior_C");
			val.Add("TsAnimNotifyReSkillEvent_C");
			val.Add("TsAnimNotifyChangeRoleQte_C");
			val.Add("TsAnimNotifyPanelQte_C");
			val.Add("TsAnimNotifyJoinTeamQte_C");
			val.Add("TsAnimNotifyDetach_C");
			val.Add("TsAnimNotifyAddHookBuff_C");
			val.Add("TsAnimNotifyStateAddBuff_C");
			val.Add("TsAnimNotifyStateAddTag_C");
			val.Add("TsAnimNotifyStateCounterAttack_C");
			val.Add("TsAnimNotifyStateVisionCounterAttack_C");
			val.Add("TsAnimNotifyStateBulletDuration_C");
			val.Add("TsAnimNotifyStateCaughtBinding_C");
			val.Add("TsAnimNotifyStateCaughtTrigger_C");
			val.Add("TsAnimNotifyStateMontageSpeedChange_C");
			val.Add("TsAnimNotifyStateAttach_C");
			AnimNotifyClass2Server = val;
		}
		return true;
	}

	protected override bool OnEnd()
	{
		MontageMapByName.Clear();
		MontagePathMapByName.Clear();
		MontageNeedPush2ServerMapByName.Clear();
		TaskForcePushMontageSet.Clear();
		foreach (UAsyncTaskPlayMontageAndWait item in CachedTask)
		{
			item.EndTask();
		}
		CachedTask.Clear();
		foreach (MontageTask value in MontageTaskMap.Values)
		{
			value.EndTask();
		}
		MontageTaskMap.Clear();
		return true;
	}

	public virtual UAnimInstance? GetMainAnimInstance()
	{
		return null;
	}

	public int? CreateTaskWithName(string montageName, Action? playCallback = null, Action<bool>? endCallback = null, float blendInTime = -1f)
	{
		int num = ++IncHandleId;
		MontageTask montageTask = new MontageTask(this, num, playCallback, endCallback);
		montageTask.InitWithPath(montageName, blendInTime);
		if (montageTask.Invalid)
		{
			return null;
		}
		MontageTaskMap.Add(num, montageTask);
		return num;
	}

	public int? CreateTaskWithMontage(UAnimMontage montage, Action? playCallback = null, Action<bool>? endCallback = null, float blendInTime = -1f)
	{
		int num = ++IncHandleId;
		MontageTask montageTask = new MontageTask(this, num, playCallback, endCallback);
		montageTask.InitWithMontage(montage, blendInTime);
		if (montageTask.Invalid)
		{
			return null;
		}
		MontageTaskMap.Add(num, montageTask);
		return num;
	}

	public void PlayMontageTaskWhenReady(int taskHandle, float startPos, long? contextId = null, float remainedTrigger = -1f)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(taskHandle);
		if (valueOrDefault == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "请求播Montage失败，找不到对应task", ("handle", (object)taskHandle));
			return;
		}
		if (valueOrDefault.MontageNeedPush2Server)
		{
			if (!contextId.HasValue)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "请求播Montage时找不到对应contextId", ("handle", (object)taskHandle));
			}
			else
			{
				PlayEntityMontagePush val = PlayEntityMontagePush.Create();
				val.MontageName = valueOrDefault.MontageName;
				val.MontageHashCode = valueOrDefault.MontagePathHash;
				val.SpeedRatio = 1f;
				val.StartSection = "";
				val.StartTimeSeconds = startPos;
				MontageTaskMessageId = CombatNet.Instance.Send((EPushMessageId)16935, ((EntityComponent)this).Entity, (IMessage)(object)val, contextId.Value);
			}
		}
		valueOrDefault.Play(startPos, remainedTrigger);
	}

	public void EndMontageTask(int handle)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (valueOrDefault != null)
		{
			valueOrDefault.EndTask();
			MontageTaskMap.Remove(handle);
		}
	}

	public float GetMontageTimeRemaining(int handle)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (valueOrDefault?.Montage != null)
		{
			float sequenceLength = ((UAnimSequenceBase)valueOrDefault.Montage).SequenceLength;
			float num = valueOrDefault.MontageComponent.GetMainAnimInstance().Montage_GetPosition(valueOrDefault.Montage);
			return sequenceLength - num;
		}
		return -1f;
	}

	public float GetMontageTimeElapsing(int handle)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (valueOrDefault?.Montage != null)
		{
			return valueOrDefault.MontageComponent.GetMainAnimInstance().Montage_GetPosition(valueOrDefault.Montage);
		}
		return -1f;
	}

	public float GetMontageTimeLength(int handle)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (valueOrDefault?.Montage != null)
		{
			return ((UAnimSequenceBase)valueOrDefault.Montage).SequenceLength;
		}
		return -1f;
	}

	public string? GetMontageTaskNameByHandle(int handle)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (!string.IsNullOrEmpty(valueOrDefault?.MontageName))
		{
			return valueOrDefault.MontageName;
		}
		return null;
	}

	public void SetMontageTaskRemainCb(int handle, Action<float>? cb = null)
	{
		MontageTask valueOrDefault = MontageTaskMap.GetValueOrDefault(handle);
		if (valueOrDefault != null && cb != null)
		{
			valueOrDefault.RemainCallback = cb;
			return;
		}
		Log instance = Log.Instance;
		(string, object) reference = ("task", valueOrDefault?.MontageName);
		instance.Warn((ELogModule)35, (ELogAuthor)85, "MontageRemain回调绑定失败", new ReadOnlySpan<(string, object)>(in reference));
	}

	public void PushMontageInfo(MontageInfo montageInfo, UAnimMontage montage)
	{
		if (MontageInfoQueue.Size == 4)
		{
			MontageInfoQueue.Pop();
		}
		montageInfo.MontageNames.Add(((UnrealUObject)montage).GetName());
		TArray<FSlotAnimationTrack> slotAnimTracks = montage.SlotAnimTracks;
		for (int i = 0; i < slotAnimTracks.Num(); i++)
		{
			TArray<FAnimSegment> animSegments = slotAnimTracks.Get(i).AnimTrack.AnimSegments;
			for (int j = 0; j < animSegments.Num(); j++)
			{
				FAnimSegment val = animSegments.Get(j);
				List<string> montageNames = montageInfo.MontageNames;
				UAnimSequenceBase animReference = val.AnimReference;
				montageNames.Add(((animReference != null) ? ((UnrealUObject)animReference).GetName() : null) ?? "");
			}
		}
		MontageInfoQueue.Push(montageInfo);
	}

	public MontageInfo? GetMontageInfo(string montageName)
	{
		for (int num = MontageInfoQueue.Size - 1; num >= 0; num--)
		{
			MontageInfo montageInfo = MontageInfoQueue.Get(num);
			if (montageInfo.MontageNames.Contains(montageName))
			{
				return montageInfo;
			}
		}
		return null;
	}

	public virtual void AddMontage(string name, UAnimMontage montage, string path)
	{
		if (montage == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "添加的动画不存在", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
			return;
		}
		UKuroStaticLibrary.SetMontageANIndex(montage);
		MontageMapByName[name] = montage;
		MontagePathMapByName[name] = path;
	}

	public virtual UAnimMontage? GetMontageByName(string name, bool includeMorphMontage = true, bool replaceMorphMontage = false)
	{
		if (string.IsNullOrEmpty(name))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "传入的Name为空", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
			return null;
		}
		return MontageMapByName.GetValueOrDefault(name);
	}

	public virtual string? GetMontagePathByName(string name, bool includeMorphMontage = true, bool replaceMorphMontage = false)
	{
		if (string.IsNullOrEmpty(name))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "传入的Name为空", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
			return null;
		}
		return MontagePathMapByName.GetValueOrDefault(name);
	}

	public virtual bool IsMontageNeedPush2Server(string name)
	{
		UAnimMontage montageByName = GetMontageByName(name);
		if (montageByName == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "montage找不到", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
			return false;
		}
		if (!MontageNeedPush2ServerMapByName.TryGetValue(name, out var value))
		{
			if (TaskForcePushMontageSet.Contains(name))
			{
				MontageNeedPush2ServerMapByName.TryAdd(name, value: true);
				return true;
			}
			bool flag = UKuroStaticLibrary.IsMontageContainGivenAnimNotify(montageByName, ref AnimNotifyClass2Server);
			MontageNeedPush2ServerMapByName.TryAdd(name, flag);
			return flag;
		}
		return value;
	}

	public void AddForcePushMontage(string montageName)
	{
		if (GetMontageByName(montageName) == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Animation, ((EntityComponent)this).Entity, "添加强制同步蒙太奇失败，该实体缺少对应蒙太奇资源", ("MontageName", (object)montageName));
		}
		else
		{
			TaskForcePushMontageSet.Add(montageName);
		}
	}

	public bool RemoveForcePushMontage(string montageName)
	{
		if (GetMontageByName(montageName) == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "移除强制同步蒙太奇失败，montage找不到", new ReadOnlySpan<(string, object)>(("Name", (object)montageName)));
			return false;
		}
		bool flag = TaskForcePushMontageSet.Remove(montageName);
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "移除强制同步蒙太奇失败，不在强制同步列表中", new ReadOnlySpan<(string, object)>(("Name", (object)montageName)));
		}
		return flag;
	}

	public static void CreateStaticDefaultValue()
	{
		AnimNotifyClass2Server = null;
		RemainedTriggerOn = true;
	}

	public static void ResetStaticDefaultValue()
	{
		AnimNotifyClass2Server = null;
		RemainedTriggerOn = true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseMontageComponent baseMontageComponent = (BaseMontageComponent)(object)componentTemplate;
		if (baseMontageComponent.MontageMapByName != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageMapByName), "MontageMapByName"))
		{
			return false;
		}
		if (baseMontageComponent.MontagePathMapByName != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontagePathMapByName), "MontagePathMapByName"))
		{
			return false;
		}
		if (baseMontageComponent.MontageNeedPush2ServerMapByName != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageNeedPush2ServerMapByName), "MontageNeedPush2ServerMapByName"))
		{
			return false;
		}
		if (baseMontageComponent.TaskForcePushMontageSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(TaskForcePushMontageSet), "TaskForcePushMontageSet"))
		{
			return false;
		}
		if (baseMontageComponent.CachedTask != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedTask), "CachedTask"))
		{
			return false;
		}
		IncHandleId = baseMontageComponent.IncHandleId;
		MontageTaskMessageId = baseMontageComponent.MontageTaskMessageId;
		if (baseMontageComponent.MontageTaskMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageTaskMap), "MontageTaskMap"))
		{
			return false;
		}
		if (baseMontageComponent.MontageInfoQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageInfoQueue), "MontageInfoQueue"))
		{
			return false;
		}
		return true;
	}
}
