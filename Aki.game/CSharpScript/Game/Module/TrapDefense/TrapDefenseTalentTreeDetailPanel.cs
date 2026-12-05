using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeDetailPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextName = 0;

		public const int TextType = 1;

		public const int SpriteIcon = 2;

		public const int Layout = 3;

		public const int ItemDesc = 4;

		public const int TextDesc = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh()
	{
		TrapDefenseTalentTreeNodeData selectedNode = TrapDefenseModel.Instance.ViewModelTalentTree.SelectedNode;
		if (selectedNode != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), selectedNode.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), TrapDefenseDefine.trapDefenseTalentTreeTypeNames[selectedNode.Type]);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), selectedNode.Desc);
			SetSpriteByPath(selectedNode.IconBig, GetSprite(2), setSize: false);
		}
	}
}
