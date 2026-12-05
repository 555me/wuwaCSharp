using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class CollectionTypeItem : SyncGridProxyAbstract<MotorFightItemType>
{
	private static class EComponents
	{
		public const int TextTypeName = 0;

		public const int SpriteIcon = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(MotorFightItemType data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		SetSpriteByPath(data.Icon, GetSprite(1), setSize: false);
	}
}
