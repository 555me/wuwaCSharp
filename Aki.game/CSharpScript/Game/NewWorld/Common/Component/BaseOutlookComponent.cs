using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class BaseOutlookComponent : EntityComponent
{
	private const int SPECIAL_DECORATION_INDEX = 1000;

	private int DecorationUid;

	protected USkeletalMeshComponent? SkelMeshComp;

	protected Dictionary<int, DecorationItem> AllDecoration = new Dictionary<int, DecorationItem>();

	protected Dictionary<int, int> CurrentDecoration = new Dictionary<int, int>();

	private DecorationItem? SpecialDecoration;

	public override bool NeedClearInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnClear()
	{
		foreach (KeyValuePair<int, DecorationItem> item in AllDecoration)
		{
			item.Value?.Clear();
		}
		AllDecoration.Clear();
		CurrentDecoration.Clear();
		SpecialDecoration = null;
		return true;
	}

	protected override void OnEnable()
	{
		RefreshDecorationVisibility("BaseOutlookComponent.OnEnable");
	}

	protected override void OnDisable(string reason)
	{
		RefreshDecorationVisibility("BaseOutlookComponent.OnDisable");
	}

	public void RefreshDecorationVisibility(string reason)
	{
		foreach (DecorationItem value in AllDecoration.Values)
		{
			value?.RefreshVisibility(reason, force: true);
		}
	}

	protected DecorationItem CreateDecorationItem(USkeletalMeshComponent parentMesh, int index, bool alwaysUpdate = false, bool needDelayShow = false)
	{
		return CreateDecorationPair(parentMesh, index, alwaysUpdate, needDelayShow).Item2;
	}

	protected (int, DecorationItem) CreateDecorationPair(USkeletalMeshComponent parentMesh, int index, bool alwaysUpdate = false, bool needDelayShow = false)
	{
		DecorationItem decorationItem = new DecorationItem(this, parentMesh, index, alwaysUpdate, needDelayShow);
		int num = ++DecorationUid;
		AllDecoration[num] = decorationItem;
		return (num, decorationItem);
	}

	internal bool CanUseDecorationMesh(DecorationItem item, USkeletalMeshComponent mesh)
	{
		foreach (DecorationItem value in AllDecoration.Values)
		{
			if (value != item && value.MeshComp == mesh)
			{
				return false;
			}
		}
		return true;
	}

	public virtual SDecorationConfig? ResolveDecorationConfig(int configId)
	{
		return DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, configId.ToString());
	}

	internal virtual bool ShouldUseLogicHiddenForEffects()
	{
		return false;
	}

	internal virtual bool ShouldUnhideSubMeshOnEquip()
	{
		return true;
	}

	public virtual void OnDecorationMeshSelected(DecorationItem item)
	{
	}

	public virtual void OnDecorationMeshRemoved(DecorationItem item)
	{
	}

	public virtual void OnDecorationAnimationReady(DecorationItem item)
	{
	}

	protected bool ReleaseDecorationItem(int uid)
	{
		if (!AllDecoration.TryGetValue(uid, out DecorationItem value))
		{
			return false;
		}
		value.Destroy();
		AllDecoration.Remove(uid);
		return true;
	}

	public virtual void AddRenderMesh(DecorationItem item)
	{
	}

	protected virtual int? GetDecorationModelId(int decorationId)
	{
		return null;
	}

	public virtual int GetSkinId()
	{
		return 0;
	}

	public bool SetSpecialDecoration(int decorationConfigId)
	{
		if (SkelMeshComp == null)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)6, "[Decoration] No Mesh to Equip SpecialDecoration.", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (SpecialDecoration == null)
		{
			SpecialDecoration = CreateDecorationItem(SkelMeshComp, 1000);
		}
		return SpecialDecoration.SetDecorationId(decorationConfigId);
	}

	public int GetSpecialDecorationConfigId()
	{
		return SpecialDecoration?.GetDecorationConfigId() ?? 0;
	}

	public void EquipDecoration(List<int>? decorationIds)
	{
		List<int> list = decorationIds ?? new List<int>();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("length", list.Count);
		instance.Info((ELogModule)332, (ELogAuthor)6, "[Decoration] Equip Decorations", (ReadOnlySpan<(string, object)>)buffer);
		if (SkelMeshComp == null)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)6, "[Decoration] No Mesh to Equip.", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<int> list2 = new List<int>(list.Count);
		foreach (int item in list)
		{
			int? num = ((item == 0) ? new int?(0) : GetDecorationModelId(item));
			if (!num.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("Id", item);
				instance2.Error((ELogModule)332, (ELogAuthor)6, "[Decoration] Equip Decoration Error. 缺失Excel配置", (ReadOnlySpan<(string, object)>)buffer2);
			}
			list2.Add(num.GetValueOrDefault());
		}
		int count = CurrentDecoration.Count;
		for (int i = list.Count; i < count; i++)
		{
			if (CurrentDecoration.TryGetValue(i, out var value))
			{
				if (AllDecoration.TryGetValue(value, out DecorationItem value2))
				{
					value2?.Clear();
				}
				AllDecoration.Remove(value);
			}
			CurrentDecoration.Remove(i);
		}
		foreach (var (index, key) in CurrentDecoration)
		{
			if (AllDecoration.TryGetValue(key, out DecorationItem value3) && value3.UsesSubMesh() && value3.GetDecorationConfigId() != list2[index])
			{
				value3.SetDecorationId(0);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			DecorationItem value4 = null;
			if (!CurrentDecoration.ContainsKey(j))
			{
				(int, DecorationItem) tuple = CreateDecorationPair(SkelMeshComp, j);
				CurrentDecoration[j] = tuple.Item1;
				value4 = tuple.Item2;
			}
			else
			{
				int key2 = CurrentDecoration[j];
				AllDecoration.TryGetValue(key2, out value4);
			}
			value4?.SetDecorationId(list2[j]);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseOutlookComponent baseOutlookComponent = (BaseOutlookComponent)(object)componentTemplate;
		DecorationUid = baseOutlookComponent.DecorationUid;
		if (baseOutlookComponent.SkelMeshComp == null)
		{
			SkelMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkelMeshComp), "SkelMeshComp"))
		{
			return false;
		}
		if (baseOutlookComponent.AllDecoration == null)
		{
			AllDecoration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AllDecoration), "AllDecoration"))
		{
			return false;
		}
		if (baseOutlookComponent.CurrentDecoration == null)
		{
			CurrentDecoration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentDecoration), "CurrentDecoration"))
		{
			return false;
		}
		if (baseOutlookComponent.SpecialDecoration == null)
		{
			SpecialDecoration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpecialDecoration), "SpecialDecoration"))
		{
			return false;
		}
		return true;
	}
}
