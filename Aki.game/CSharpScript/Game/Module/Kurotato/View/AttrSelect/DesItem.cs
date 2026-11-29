using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class DesItem : SyncGridProxyAbstract<string>
{
	private class EDesItemComp
	{
		public const int TextDes = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(0),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Kurotato
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	public override void Refresh(string data)
	{
		GetText(0).SetText(data, true);
	}
}
