using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MediumItemGridTagsComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int LayoutIcon = 0;

		public const int SpriteIconTemplate = 1;
	}

	private readonly List<UUISprite> SpriteList = new List<UUISprite>();

	private string[] Tags = new string[0];

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override string GetResourceId()
	{
		return "UiItem_EnemyItemState";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is string[] array)
		{
			bool flag = array != null && array.Length != 0;
			SetActive(flag);
			if (flag)
			{
				Tags = array;
				UpdateTagList();
			}
		}
	}

	private void UpdateTagList()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		for (int i = Tags.Length; i < SpriteList.Count; i++)
		{
			((UUIItem)SpriteList[i]).SetUIActive(false);
		}
		for (int j = 0; j < Tags.Length; j++)
		{
			string path = Tags[j];
			UUISprite uiSprite = GetSpriteItem(j);
			((UUIItem)uiSprite).SetUIActive(true);
			((UUIItem)uiSprite).SetAlpha(0f);
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SetSpriteAsync(path, uiSprite, setSize: false), (Action)(() =>
			{
				((UUIItem)uiSprite).SetAlpha(1f);
			})));
		}
	}

	private UUISprite GetSpriteItem(int index)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (index < SpriteList.Count)
		{
			return SpriteList[index];
		}
		UUISprite sprite = GetSprite(1);
		UUILayoutBase? layoutBase = GetLayoutBase(0);
		Nullable val = ((layoutBase != null) ? new Nullable(((ULGUIBehaviour)layoutBase).RootUIComp) : ((Nullable)null));
		LguiUtil instance = LguiUtil.Instance;
		Nullable val2 = val;
		UUIItem val3 = instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)(val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null));
		UUISprite val4 = (UUISprite)(object)((val3 is UUISprite) ? val3 : null);
		SpriteList.Add(val4);
		return val4;
	}
}
