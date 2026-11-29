using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightItemTypeItem : SyncGridProxyAbstract<MotorFightItemType>
{
	private class EComponents
	{
		public const int TextTypeName = 0;

		public const int SpriteIcon = 1;

		public const int TextUnlockNum = 2;
	}

	public Func<int, Tuple<int, int>> GetUnlockNum = (int type) => new Tuple<int, int>(0, 0);

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MotorFightItemType data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		SetSpriteByPath(data.Icon, GetSprite(1), setSize: false);
		Tuple<int, int> tuple = GetUnlockNum(data.Id);
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "PrefabTextItem_3218283778_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { item, item2 }));
	}
}
