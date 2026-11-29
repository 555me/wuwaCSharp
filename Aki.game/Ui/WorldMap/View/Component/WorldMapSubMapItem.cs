using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Ui.WorldMap.View.Component;

public class WorldMapSubMapItem : GridProxyAbstract<MultiMap>
{
	private enum EWorldMapSubMapItemDefine
	{
		SpriteIcon,
		SpriteAnimIcon,
		TextName,
		ExtendToggle
	}

	public int MultiMapConfigId;

	public override void Refresh(MultiMap data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		MultiMapConfigId = data.Id;
		GridIndex = gridIndex;
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.FloorName);
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		Nullable subMapConfigByAreaId = MapConfig.Instance.GetSubMapConfigByAreaId(currentAreaId);
		bool flag = data.GetAreaBytes().Contains(currentAreaId);
		if (flag || (!flag && data.Floor == 0 && !subMapConfigByAreaId.HasValue))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_MultiMapCurrentAreaIcon");
			if (!StringUtils.IsEmpty(resourcePath))
			{
				UUISprite? sprite = GetSprite(0);
				object obj;
				if (sprite == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)sprite).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass())) : null);
				}
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = (UUIExtendToggleSpriteTransition)((obj is UUIExtendToggleSpriteTransition) ? obj : null);
				UniTaskExtensions.Forget(SetExtendToggleSpriteTransitionByPath(resourcePath, uiExtendToggleSpriteTransition));
				SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			}
		}
		else
		{
			if (StringUtils.IsEmpty(data.FloorIcon))
			{
				return;
			}
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(data.FloorIcon);
			if (!StringUtils.IsEmpty(resourcePath2))
			{
				UUISprite? sprite2 = GetSprite(0);
				object obj2;
				if (sprite2 == null)
				{
					obj2 = null;
				}
				else
				{
					AActor owner2 = ((UActorComponent)sprite2).GetOwner();
					obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass())) : null);
				}
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition2 = (UUIExtendToggleSpriteTransition)((obj2 is UUIExtendToggleSpriteTransition) ? obj2 : null);
				UniTaskExtensions.Forget(SetExtendToggleSpriteTransitionByPath(resourcePath2, uiExtendToggleSpriteTransition2));
				SetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			WorldMapModel.Instance.WorldMapCurrentMultiMapId = MultiMapConfigId;
			EventSystem.Instance.Emit(EEventName.WorldMapSelectMultiMap, MultiMapConfigId);
			EventSystem.Instance.Emit(EEventName.WorldMapSubMapChanged, GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}
}
