using System;
using System.Collections.Generic;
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
		AddRenderMesh(decorationItem);
		int num = ++DecorationUid;
		AllDecoration[num] = decorationItem;
		return (num, decorationItem);
	}

	protected virtual void AddRenderMesh(DecorationItem item)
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
			Log.Instance.Error((ELogModule)329, (ELogAuthor)6, "[Decoration] No Mesh to Equip SpecialDecoration.", default(ReadOnlySpan<(string, object)>));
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
		instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration] Equip Decorations", (ReadOnlySpan<(string, object)>)buffer);
		if (SkelMeshComp == null)
		{
			Log.Instance.Error((ELogModule)329, (ELogAuthor)6, "[Decoration] No Mesh to Equip.", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			DecorationItem value = null;
			if (!CurrentDecoration.ContainsKey(i))
			{
				(int, DecorationItem) tuple = CreateDecorationPair(SkelMeshComp, i);
				CurrentDecoration[i] = tuple.Item1;
				value = tuple.Item2;
			}
			else
			{
				int key = CurrentDecoration[i];
				AllDecoration.TryGetValue(key, out value);
			}
			if (value == null)
			{
				continue;
			}
			int num = list[i];
			if (num == 0)
			{
				value.SetDecorationId(0);
				continue;
			}
			int? decorationModelId = GetDecorationModelId(num);
			if (!decorationModelId.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("Id", num);
				instance2.Error((ELogModule)329, (ELogAuthor)6, "[Decoration] Equip Decoration Error. 缺失Excel配置", (ReadOnlySpan<(string, object)>)buffer2);
				value.SetDecorationId(0);
			}
			else
			{
				value.SetDecorationId(decorationModelId.Value);
			}
		}
		int count = CurrentDecoration.Count;
		for (int j = list.Count; j < count; j++)
		{
			if (CurrentDecoration.TryGetValue(j, out var value2))
			{
				if (AllDecoration.TryGetValue(value2, out DecorationItem value3))
				{
					value3?.Clear();
				}
				AllDecoration.Remove(value2);
			}
			CurrentDecoration.Remove(j);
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
