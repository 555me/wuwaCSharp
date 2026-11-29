using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CSharpScript.Game.Module.BattleUi.Views;

public static class AlertMarkPresentationFactory
{
	public static List<IAlertMarkPresentation> CreateAll(IAlertMarkPresentationContext context)
	{
		int num = 4;
		List<IAlertMarkPresentation> list = new List<IAlertMarkPresentation>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IAlertMarkPresentation> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = new SneakAlertMarkPresentation(context);
		num2++;
		span[num2] = new StalkAlertMarkPresentation(context);
		num2++;
		span[num2] = new EavesdropAlertMarkPresentation(context);
		num2++;
		span[num2] = new LawlessZoneAlertMarkPresentation(context);
		return list;
	}
}
