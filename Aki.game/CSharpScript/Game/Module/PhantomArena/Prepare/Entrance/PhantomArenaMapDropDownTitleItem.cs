using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaMapDropDownTitleItem : TitleItemBase<int>
{
	private class EPhantomArenaMapDropDownTitleItemComp
	{
		public const int Title = 0;
	}

	public PhantomArenaMapDropDownTitleItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void ShowTemp(int mapId, DropDownItemBase<int> selectedItemObj)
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
		LguiUtil.Instance.SetLocalTextNew(GetText(0), mapName, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}
}
