using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopSelectTargetHintItem : UiPanelBase, IGridProxy<RoleDevelopSelectTargetHintItemData>
{
	private enum EComponentType
	{
		IconTexture,
		DescText
	}

	public IScrollViewDelegate<IGridProxy<RoleDevelopSelectTargetHintItemData>, RoleDevelopSelectTargetHintItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(RoleDevelopSelectTargetHintItemData data, bool isSelected, int gridIndex)
	{
		UUITexture texture = GetTexture(0);
		UUIText text = GetText(1);
		SetTextureShowUntilLoaded(UiResourceConfig.Instance.GetResourcePath(data.IconKey), texture);
		LguiUtil.Instance.SetLocalTextNew(text, data.DescKey);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(RoleDevelopSelectTargetHintItemData data, int gridIndex)
	{
		return gridIndex;
	}
}
