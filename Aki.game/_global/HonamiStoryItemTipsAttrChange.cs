using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemTipsAttrChange : UiPanelBase
{
	private enum EDefine
	{
		PnlAttrList,
		PnlAttrItem,
		PnlKeyDown,
		PnlKeyUp,
		PnlLocalOffsetX
	}

	private GenericLayout<HonamiStoryAttrItem, IHonamiStoryAttrData>? AttrLayout;

	private readonly Dictionary<int, IHonamiStoryAttrData> PropertyMap = new Dictionary<int, IHonamiStoryAttrData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<HonamiStoryAttrItem> gridProxyCreateFunction = InitAttrItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AttrLayout = new GenericLayout<HonamiStoryAttrItem, IHonamiStoryAttrData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private HonamiStoryAttrItem InitAttrItem()
	{
		return new HonamiStoryAttrItem();
	}

	public List<IHonamiStoryAttrData> CombineDataList(HonamiStoryEquipItemData oldData, HonamiStoryEquipItemData newData)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		int[] mainPropList = oldData.GetMainPropList();
		int[] mainPropList2 = newData.GetMainPropList();
		PropertyMap.Clear();
		List<IHonamiStoryAttrData> list = new List<IHonamiStoryAttrData>();
		Nullable val = null;
		int[] array = mainPropList;
		HonamiStoryProp value;
		foreach (int id in array)
		{
			val = HonamiStoryConfig.Instance.GetHonamiStoryProp(id);
			if (val.HasValue)
			{
				PropertyIndexConfig instance = PropertyIndexConfig.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					value = val.Value;
					obj = instance.GetPropertyIndexName(value.PropId);
				}
				string text = (string)obj;
				PropertyIndexConfig instance2 = PropertyIndexConfig.Instance;
				object obj2;
				if (instance2 == null)
				{
					obj2 = null;
				}
				else
				{
					value = val.Value;
					obj2 = instance2.GetPropertyIndexIcon(value.PropId);
				}
				string text2 = (string)obj2;
				HonamiStoryAttrData honamiStoryAttrData = new HonamiStoryAttrData
				{
					Name = (text ?? string.Empty),
					IconPath = (text2 ?? string.Empty)
				};
				value = val.Value;
				honamiStoryAttrData.OldValue = value.StandardProperty;
				honamiStoryAttrData.NewValue = 0;
				value = val.Value;
				honamiStoryAttrData.IsPercent = value.ShowPercent;
				HonamiStoryAttrData value2 = honamiStoryAttrData;
				Dictionary<int, IHonamiStoryAttrData> propertyMap = PropertyMap;
				value = val.Value;
				propertyMap[value.PropId] = value2;
			}
		}
		array = mainPropList2;
		foreach (int num in array)
		{
			val = HonamiStoryConfig.Instance.GetHonamiStoryProp(num);
			if (!val.HasValue)
			{
				continue;
			}
			value = val.Value;
			int standardProperty = value.StandardProperty;
			Dictionary<int, IHonamiStoryAttrData> propertyMap2 = PropertyMap;
			value = val.Value;
			if (propertyMap2.TryGetValue(value.PropId, out IHonamiStoryAttrData value3))
			{
				value3.NewValue = standardProperty;
				continue;
			}
			PropertyIndexConfig instance3 = PropertyIndexConfig.Instance;
			object obj3;
			if (instance3 == null)
			{
				obj3 = null;
			}
			else
			{
				value = val.Value;
				obj3 = instance3.GetPropertyIndexName(value.PropId);
			}
			string text3 = (string)obj3;
			PropertyIndexConfig instance4 = PropertyIndexConfig.Instance;
			object obj4;
			if (instance4 == null)
			{
				obj4 = null;
			}
			else
			{
				value = val.Value;
				obj4 = instance4.GetPropertyIndexIcon(value.PropId);
			}
			string text4 = (string)obj4;
			HonamiStoryAttrData honamiStoryAttrData2 = new HonamiStoryAttrData
			{
				Name = (text3 ?? string.Empty),
				IconPath = (text4 ?? string.Empty),
				OldValue = 0,
				NewValue = standardProperty
			};
			value = val.Value;
			honamiStoryAttrData2.IsPercent = value.ShowPercent;
			HonamiStoryAttrData value4 = honamiStoryAttrData2;
			PropertyMap[num] = value4;
		}
		foreach (IHonamiStoryAttrData value5 in PropertyMap.Values)
		{
			list.Add(value5);
		}
		return list;
	}

	public void Refresh(HonamiStoryEquipItemData oldData, HonamiStoryEquipItemData newData, Action callBack)
	{
		List<IHonamiStoryAttrData> data = CombineDataList(oldData, newData);
		AttrLayout.RefreshByData(data, () =>
		{
			callBack?.Invoke();
		});
	}

	public void AddHotKey(UUIItem hotKeyItem)
	{
		hotKeyItem.SetUIActive(true);
		hotKeyItem.SetUIParent(GetItem(2), false);
	}

	public void SetAutoLocation(UUIItem gridItem)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Vector adaptiveTipsPosition = LguiUtil.Instance.GetAdaptiveTipsPosition(gridItem, RootItem);
		float width = GetItem(4).Width;
		adaptiveTipsPosition.X += (double)width;
		adaptiveTipsPosition.Z += (double)(gridItem.Height / 2f);
		UUIItem? rootItem = RootItem;
		FVector val = adaptiveTipsPosition.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
	}
}
