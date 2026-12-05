using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhotographEntityPanel : UiPanelBase
{
	private enum EChildType
	{
		Panel,
		PanelInfoLayout,
		ItemInfo,
		PanelArea,
		PanelAreaGreen,
		TargetIcon
	}

	private GenericLayoutNew<EntityInfoItem>? InfoLayout;

	private UUIItem? FatherIcon;

	private readonly Dictionary<string, int> MissionsInfoMap = new Dictionary<string, int>();

	private readonly Dictionary<EntityPhotoBehaviorNode, List<EntityIconItem>> NodeIconMap = new Dictionary<EntityPhotoBehaviorNode, List<EntityIconItem>>();

	private readonly Dictionary<string, EntityIconItem> InfoIconMap = new Dictionary<string, EntityIconItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		InfoLayout = new GenericLayoutNew<EntityInfoItem>((UUILayoutBase)(object)GetVerticalLayout(1), CreateInfoItem);
		FatherIcon = GetItem(5);
		UniTaskExtensions.Forget(PhotographController.Instance.CloseBlackScreen());
	}

	protected override void OnBeforeDestroy()
	{
		if (InfoLayout != null)
		{
			InfoLayout.ClearChildren();
			InfoLayout = null;
		}
		NodeIconMap.Clear();
		MissionsInfoMap.Clear();
		InfoIconMap.Clear();
		FatherIcon = null;
	}

	public void Refresh(List<IInfoData> infoList)
	{
		MissionsInfoMap.Clear();
		int count = infoList.Count;
		for (int i = 0; i < count; i++)
		{
			MissionsInfoMap.Add(infoList[i].Text, i);
		}
		InfoLayout.RebuildLayoutByDataNew(infoList);
	}

	public void SetInfoPanelVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void UpdateIcons(List<IPositionData> positionList, EntityPhotoBehaviorNode? node)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>();
		foreach (IPositionData position in positionList)
		{
			hashSet.Add(position.Id);
		}
		foreach (IPositionData position2 in positionList)
		{
			if (!InfoIconMap.ContainsKey(position2.Id))
			{
				EntityIconItem entityIconItem = new EntityIconItem(LguiUtil.Instance.CopyItem(FatherIcon, (USceneComponent?)(object)GetItem(0)));
				UniTaskExtensions.Forget(entityIconItem.CreateByActorAsync(((UActorComponent)entityIconItem.GetItsItem()).GetOwner()));
				if (entityIconItem == null)
				{
					Log.Instance.Info((ELogModule)227, (ELogAuthor)46, "tempUiItem为空", new ReadOnlySpan<(string, object)>(("名称：", (object)position2.Id)));
					continue;
				}
				entityIconItem.SetUiActive(visibility: true);
				entityIconItem.InitSpr();
				InfoIconMap.Add(position2.Id, entityIconItem);
				if (NodeIconMap.ContainsKey(node))
				{
					List<EntityIconItem> list = NodeIconMap[node];
					if (list != null && !list.Contains(entityIconItem))
					{
						list.Add(entityIconItem);
						NodeIconMap[node] = list;
					}
				}
				else
				{
					List<EntityIconItem> list2 = new List<EntityIconItem>();
					list2.Add(entityIconItem);
					NodeIconMap.Add(node, list2);
				}
				Move(entityIconItem, position2.Vector, bNotShow: true, position2.IsOptional, position2.IsOptionalFinished, node);
			}
			else
			{
				EntityIconItem entityIcon = InfoIconMap[position2.Id];
				Move(entityIcon, position2.Vector, position2.NotShow, position2.IsOptional, position2.IsOptionalFinished, node);
			}
		}
		if (node == null || !NodeIconMap.TryGetValue(node, out List<EntityIconItem> value))
		{
			return;
		}
		foreach (KeyValuePair<string, EntityIconItem> item in InfoIconMap)
		{
			if (value.Contains(item.Value) && !hashSet.Contains(item.Key))
			{
				Move(item.Value, null, bNotShow: true, bIsOptional: false, bIsOptionalFinished: false, node);
			}
		}
	}

	public void Move(EntityIconItem entityIcon, Nullable vector2D, bool bNotShow, bool bIsOptional, bool bIsOptionalFinished, EntityPhotoBehaviorNode node)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itsItem = entityIcon.GetItsItem();
		itsItem.SetUIActive(true);
		if (vector2D.HasValue)
		{
			itsItem.SetAnchorOffset(vector2D.Value);
		}
		if (bIsOptionalFinished | bNotShow)
		{
			entityIcon.UpdateNowIcon(ESprColor.None);
			return;
		}
		if (bIsOptional)
		{
			entityIcon.UpdateNowIcon(ESprColor.Green);
			return;
		}
		bool value = false;
		if (node.RangeEntity != 0 && PhotographController.Instance.PhotoMissionFinishMap.TryGetValue(node.RangeEntity, out value))
		{
			entityIcon.UpdateNowIcon((!value) ? ESprColor.Yellow : ESprColor.Green);
		}
		else
		{
			entityIcon.UpdateNowIcon(ESprColor.Yellow);
		}
	}

	public EntityInfoItem? GetInfoItemByDesc(string id)
	{
		if (MissionsInfoMap.TryGetValue(id, out var value))
		{
			return InfoLayout.GetLayoutItemByIndex(value);
		}
		return null;
	}

	private ILayoutItem<EntityInfoItem> CreateInfoItem(object data, UUIItem uiItem, int index)
	{
		EntityInfoItem entityInfoItem = new EntityInfoItem();
		entityInfoItem.SetRootActor(((UActorComponent)uiItem).GetOwner());
		entityInfoItem.InitSpr();
		entityInfoItem.Refresh((IInfoData)data);
		return new LayoutItem<EntityInfoItem>
		{
			Key = index,
			Value = entityInfoItem
		};
	}
}
