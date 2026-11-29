using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class LevelTagComponent : BaseTagComponent
{
	[StaticVariableRuleIgnore]
	public static readonly int[] shouldNotifyTagType = new int[2]
	{
		GameplayTagDefine.EGameplayTagId["物体"],
		GameplayTagDefine.EGameplayTagId["关卡"]
	};

	private CreatureDataComponent? CreatureDataComponent;

	private readonly Dictionary<int, int> OldCountMap = new Dictionary<int, int>();

	private long NotifyLockInternal;

	public long NotifyLock
	{
		get
		{
			return NotifyLockInternal;
		}
		set
		{
			if (value != NotifyLockInternal)
			{
				NotifyLockInternal = value;
				if (NotifyLockInternal == 0L)
				{
					NotifyTagChanged();
				}
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		((EntityComponent)this).OnInitData(args);
		OldCountMap.Clear();
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CreatureDataComponent != null)
		{
			CreatureDataComponent.GetPbDataId();
			CreatureDataComponent.GetCreatureDataId();
			foreach (int entityCommonTag in CreatureDataComponent.GetEntityCommonTags())
			{
				AddServerTagInternal(entityCommonTag);
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		base.OnStart();
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null && component.IsConcealed)
		{
			AddTag(GameplayTagDefine.EGameplayTagId["物体.表现.隐匿"]);
		}
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			ModelComponent? modelComponent = component.GetModelComponent();
			obj = ((modelComponent != null) ? modelComponent.PerformanceTags : null);
		}
		List<int> list = (List<int>)obj;
		if (list != null)
		{
			foreach (int item in list)
			{
				if (!GameplayTagUtils.IsChildTag(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现"]))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("pbDataId", CreatureDataComponent?.GetPbDataId());
					buffer[1] = ("creatureDataId", CreatureDataComponent?.GetCreatureDataId());
					buffer[2] = ("tagId", item);
					buffer[3] = ("tagName", GameplayTagUtils.GetNameByTagId(item));
					instance.Warn((ELogModule)9, (ELogAuthor)40, "实体配置了非【关卡.Common.表现】子Tag的客户端模型表现Tag，请检查配置", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					AddTag(item);
				}
			}
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (NotifyLock != 0L)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", CreatureDataComponent?.GetPbDataId());
			buffer[1] = ("LockCount", NotifyLock);
			instance.Error((ELogModule)9, (ELogAuthor)7, "Notifylock在Tick结束时不为0", (ReadOnlySpan<(string, object)>)buffer);
			NotifyLock = 0L;
		}
	}

	public string[]? GetTagNames()
	{
		if (!GlobalData.IsPlayInEditor)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (int tagId in GetTagIds())
		{
			string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId);
			if (nameByTagId != null && !list.Contains(nameByTagId))
			{
				list.Add(nameByTagId);
			}
		}
		return list.ToArray();
	}

	public bool ContainsTag(FGameplayTag tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GameplayTagExtensions.TagId(tag);
		if (num != 0)
		{
			return HasTag(num);
		}
		return false;
	}

	public bool ContainsTagByName(string tagName)
	{
		int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
		if (tagIdByName != 0)
		{
			return HasTag(tagIdByName);
		}
		return false;
	}

	public override void AddTag(int? tagId)
	{
		NotifyLock++;
		base.AddTag(tagId);
		NotifyLock--;
	}

	public override bool RemoveTag(int? tagId)
	{
		NotifyLock++;
		bool result = base.RemoveTag(tagId);
		NotifyLock--;
		return result;
	}

	public void ChangeLocalLevelTag(int tagAdd, int tagRemove)
	{
		NotifyLock++;
		RemoveTag(tagRemove);
		AddTag(tagAdd);
		NotifyLock--;
	}

	private void AddServerTagInternal(int tagId)
	{
		if (!HasTag(tagId))
		{
			if (GameplayTagUtils.GetNameByTagId(tagId) == null)
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)17, "要添加的tagId找不到对应的gameplayTag", new ReadOnlySpan<(string, object)>(("tagId", (object)tagId)));
				return;
			}
			NotifyLock++;
			TagContainer.AddExactTag(ETagChannel.LevelServer, tagId);
			NotifyLock--;
		}
	}

	private void RemoveServerTagInternal(int tagId)
	{
		if (TagContainer.GetRawTagCount(ETagChannel.LevelServer, tagId) > 0)
		{
			NotifyLock++;
			TagContainer.RemoveExactTag(ETagChannel.LevelServer, tagId);
			NotifyLock--;
		}
	}

	public void SyncTagsFromServer(IList<CommonTagData> tags)
	{
		foreach (CommonTagData tag in tags)
		{
			int tagId = tag.TagId;
			if (!tag.IsAdd)
			{
				RemoveServerTagInternal(tagId);
			}
			else
			{
				AddServerTagInternal(tagId);
			}
		}
	}

	public void AddServerTagByIdLocal(int tagId, string reason)
	{
		AddServerTagInternal(tagId);
	}

	public void RemoveServerTagByIdLocal(int tagId, string reason)
	{
		RemoveServerTagInternal(tagId);
	}

	public void NotifyTagChanged()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (int key in OldCountMap.Keys)
		{
			int num = OldCountMap[key];
			int tagCount = GetTagCount(key);
			if (num > 0 && tagCount <= 0)
			{
				list2.Add(key);
			}
			else if (num <= 0 && tagCount > 0)
			{
				list.Add(key);
			}
		}
		OldCountMap.Clear();
		bool flag = false;
		if (list.Count > 0)
		{
			foreach (int item in list)
			{
				if (IsTagShouldNotify(item))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag && list2.Count > 0)
		{
			foreach (int item2 in list2)
			{
				if (IsTagShouldNotify(item2))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			EventSystem.Instance.EmitWithTarget((object)((EntityComponent)this).Entity, EEventName.OnLevelTagChanged, (IReadOnlyList<int>)list, (IReadOnlyList<int>)list2);
		}
	}

	public IEnumerable<int> GetTagIds()
	{
		foreach (int allExactTag in TagContainer.GetAllExactTags())
		{
			yield return allExactTag;
		}
	}

	protected override void OnAnyTagChanged(int tagId, int newCount, int oldCount, int exactTagId)
	{
		if (tagId != 0 && oldCount != newCount)
		{
			base.OnAnyTagChanged(tagId, newCount, oldCount, exactTagId);
			if (!OldCountMap.ContainsKey(tagId))
			{
				OldCountMap[tagId] = oldCount;
			}
		}
	}

	private bool IsTagShouldNotify(int tagId)
	{
		int[] array = shouldNotifyTagType;
		foreach (int num in array)
		{
			if (GameplayTagUtils.IsChildTag(tagId, num))
			{
				return true;
			}
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		LevelTagComponent levelTagComponent = (LevelTagComponent)(object)componentTemplate;
		if (levelTagComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (levelTagComponent.OldCountMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OldCountMap), "OldCountMap"))
		{
			return false;
		}
		NotifyLockInternal = levelTagComponent.NotifyLockInternal;
		return true;
	}
}
