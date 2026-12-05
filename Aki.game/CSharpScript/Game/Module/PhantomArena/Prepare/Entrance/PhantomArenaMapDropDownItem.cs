using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaMapDropDownItem : DropDownItemBase<int>
{
	private class EPhantomArenaMapDropDownItemComp
	{
		public const int Toggle = 0;

		public const int Content = 1;

		public const int RedDot = 2;
	}

	public PhantomArenaMapDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(int mapId)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleMapParamById(mapId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)88, "对应mapId的MapParam为空", new ReadOnlySpan<(string, object)>(("mapId", (object)mapId)));
			return;
		}
		PhantomBattleMapParam value = val.Value;
		string mapName = value.MapName;
		int? num = PhantomArenaModel.Instance?.GetPermanentFinishedChallengeCount(mapId);
		int? num2 = PhantomArenaModel.Instance?.GetPermanentAllChallengeCount(mapId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), mapName, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
