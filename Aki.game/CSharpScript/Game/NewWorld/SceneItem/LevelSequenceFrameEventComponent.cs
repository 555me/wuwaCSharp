using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class LevelSequenceFrameEventComponent : EntityComponent
{
	private LevelSequenceFrameEventComponent? Config;

	private long CreatureDataId;

	private long PbDataId;

	private readonly Dictionary<string, ILevelSequenceSectionInfo> FrameMap = new Dictionary<string, ILevelSequenceSectionInfo>();

	private string? CurrentMark;

	private readonly Dictionary<string, int> MarkIndexMapFront = new Dictionary<string, int>();

	private readonly Dictionary<string, int> MarkIndexMapBack = new Dictionary<string, int>();

	private List<ILevelSequenceSectionInfo> EventPendingList = new List<ILevelSequenceSectionInfo>();

	private string? CurrentSequencePath;

	public override bool NeedClearInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Invalid comparison between Unknown and I4
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		CreateEntityData p = args.GetP1<CreateEntityData>();
		object? param = p.GetParam<LevelSequenceFrameEventComponent>();
		LevelSequenceFrameEventComponent config = (LevelSequenceFrameEventComponent)((param is LevelSequenceFrameEventComponent) ? param : null);
		Config = config;
		CreatureDataId = p.CreatureDataId;
		PbDataId = p.PbDataId;
		List<ILevelSequenceSectionInfo> list = new List<ILevelSequenceSectionInfo>(Config.ForwardSections);
		list.Sort((ILevelSequenceSectionInfo a, ILevelSequenceSectionInfo b) => a.FrameId - b.FrameId);
		List<ILevelSequenceSectionInfo> list2 = new List<ILevelSequenceSectionInfo>(Config.BackWardSections);
		list2.Sort((ILevelSequenceSectionInfo a, ILevelSequenceSectionInfo b) => b.FrameId - a.FrameId);
		foreach (var (list3, dictionary) in new List<(List<ILevelSequenceSectionInfo>, Dictionary<string, int>)>
		{
			(list, MarkIndexMapFront),
			(list2, MarkIndexMapBack)
		})
		{
			foreach (ILevelSequenceSectionInfo item in list3)
			{
				if ((int)item.Type == 1)
				{
					if (FrameMap.ContainsKey(item.Key))
					{
						Log.Instance.Error((ELogModule)9, (ELogAuthor)27, "[SceneItemReference][EventComp] 场景引用实体帧事件组件key重复", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						FrameMap[item.Key] = item;
					}
				}
				else if ((int)item.Type == 0)
				{
					if (dictionary.ContainsKey(item.Key))
					{
						Log.Instance.Error((ELogModule)9, (ELogAuthor)27, "[SceneItemReference][EventComp] 场景引用实体帧事件组件key重复", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						dictionary[item.Key] = list3.IndexOf(item);
					}
				}
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		Config = null;
		FrameMap.Clear();
		return true;
	}

	public void ExecuteEvent(string key)
	{
		FrameMap.TryGetValue(key, out ILevelSequenceSectionInfo value);
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("id", PbDataId);
			instance.Error((ELogModule)109, (ELogAuthor)27, "[SceneItemReference][EventComp] 找不到key", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		object obj;
		if (EventPendingList.Count <= 0)
		{
			obj = null;
		}
		else
		{
			List<ILevelSequenceSectionInfo> eventPendingList = EventPendingList;
			obj = eventPendingList[eventPendingList.Count - 1];
		}
		ILevelSequenceSectionInfo val = (ILevelSequenceSectionInfo)obj;
		if (EventPendingList.Count > 0)
		{
			EventPendingList.RemoveAt(EventPendingList.Count - 1);
		}
		if (val == null || val.Key != key)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("key", key);
			buffer2[1] = ("id", PbDataId);
			instance2.Error((ELogModule)109, (ELogAuthor)27, "[SceneItemReference][EventComp] 帧事件执行顺序有错误", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (value.ActionList != null)
		{
			EntityContext entityContext = EntityContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id);
			entityContext.ClientExecuteActions = true;
			entityContext.SequencePath = CurrentSequencePath;
			LevelGeneralController.Instance.ExecuteActionsNew(value.ActionList, entityContext);
			RequestAction(key);
		}
	}

	public void OnSequencePlayToMark(string mark, int frame, bool isInit, string sequencePath)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		CurrentSequencePath = sequencePath;
		string currentMark = CurrentMark;
		CurrentMark = mark;
		if (isInit || currentMark == null || currentMark == CurrentMark)
		{
			return;
		}
		bool flag = MarkIndexMapFront[currentMark] < MarkIndexMapFront[CurrentMark];
		Dictionary<string, int> dictionary = (flag ? MarkIndexMapFront : MarkIndexMapBack);
		List<ILevelSequenceSectionInfo> list = (flag ? Config.ForwardSections : NoLinq.ToList<ILevelSequenceSectionInfo>((IEnumerable<ILevelSequenceSectionInfo>)Config.BackWardSections));
		if (!flag)
		{
			list.Reverse();
		}
		ILevelSequenceSectionInfo val = null;
		EventPendingList = new List<ILevelSequenceSectionInfo>();
		if (dictionary.TryGetValue(CurrentMark, out var value) && dictionary.TryGetValue(currentMark, out var value2))
		{
			for (int num = value - 1; num > value2; num--)
			{
				if ((int)list[num].Type != 0)
				{
					if (flag ? (frame > list[num].FrameId) : (frame < list[num].FrameId))
					{
						val = list[num];
						break;
					}
					EventPendingList.Add(list[num]);
				}
			}
		}
		if (val != null)
		{
			RequestAction(val.Key);
		}
	}

	public void OnSequencePaused()
	{
		while (EventPendingList.Count > 0)
		{
			List<ILevelSequenceSectionInfo> eventPendingList = EventPendingList;
			ILevelSequenceSectionInfo val = eventPendingList[eventPendingList.Count - 1];
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", val.Key);
			buffer[1] = ("id", PbDataId);
			instance.Info((ELogModule)109, (ELogAuthor)27, "[SceneItemReference][EventComp] 补做遗漏的帧事件", (ReadOnlySpan<(string, object)>)buffer);
			if (FrameMap.ContainsKey(val.Key))
			{
				ExecuteEvent(val.Key);
			}
			else
			{
				EventPendingList.RemoveAt(EventPendingList.Count - 1);
			}
		}
		EventPendingList = new List<ILevelSequenceSectionInfo>();
	}

	private void RequestAction(string key)
	{
		LevelSequenceFrameEventActionRequest val = LevelSequenceFrameEventActionRequest.Create();
		val.HostPlayerId = CreatureModel.Instance.GetWorldOwner();
		val.EntityId = CreatureDataId;
		val.Key = key;
		Net.Instance.Call((ERequestMessageId)19395, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		LevelSequenceFrameEventComponent levelSequenceFrameEventComponent = (LevelSequenceFrameEventComponent)(object)componentTemplate;
		if (levelSequenceFrameEventComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		CreatureDataId = levelSequenceFrameEventComponent.CreatureDataId;
		PbDataId = levelSequenceFrameEventComponent.PbDataId;
		if (levelSequenceFrameEventComponent.FrameMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrameMap), "FrameMap"))
		{
			return false;
		}
		CurrentMark = levelSequenceFrameEventComponent.CurrentMark;
		if (levelSequenceFrameEventComponent.MarkIndexMapFront != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MarkIndexMapFront), "MarkIndexMapFront"))
		{
			return false;
		}
		if (levelSequenceFrameEventComponent.MarkIndexMapBack != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MarkIndexMapBack), "MarkIndexMapBack"))
		{
			return false;
		}
		if (levelSequenceFrameEventComponent.EventPendingList == null)
		{
			EventPendingList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EventPendingList), "EventPendingList"))
		{
			return false;
		}
		CurrentSequencePath = levelSequenceFrameEventComponent.CurrentSequencePath;
		return true;
	}
}
