using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchHelpView : UiViewBase, IExtraUiPopFrameType
{
	private enum EComponents
	{
		TextTitle,
		ItemContent,
		ItemText
	}

	private GenericLayout<FloroRanchHelpItem, HelpText>? Layout;

	public FloroRanchHelpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Layout = new GenericLayout<FloroRanchHelpItem, HelpText>((UUILayoutBase)(object)GetVerticalLayout(1), () => new FloroRanchHelpItem());
		int groupId = (int)OpenParam;
		IReadOnlyList<HelpText> helpContentInfoByGroupId = HelpConfig.Instance.GetHelpContentInfoByGroupId(groupId);
		if (helpContentInfoByGroupId != null)
		{
			Layout.RefreshByData(helpContentInfoByGroupId);
			if (helpContentInfoByGroupId.Count > 0)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(0);
				HelpText val = helpContentInfoByGroupId[0];
				instance.SetLocalTextNew(text, val.Title);
			}
		}
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param)
	{
		return EUiBehaviourPopType.FloroRanchHelp;
	}
}
