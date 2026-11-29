using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelEggItem : SyncGridProxyAbstract<ChronicleFunFactLevelEggItemData>
{
	private enum EEggComponent
	{
		SprActive,
		SprLock,
		SprFinish,
		TxtContent,
		PnlTag,
		SprTagBg,
		TxtTagName,
		SprBg,
		BtnEgg
	}

	private const string FinishedContentColor = "#849094";

	private const float FinishedBgAlpha = 0.3f;

	private Nullable DefaultContentColor;

	private ChronicleFunFactLevelEggItemData? EggData;

	public Action<ChronicleFunFactLevelEggItemData>? OnEggItemClick;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickBtnEggItem));
		BtnBindInfo = list2;
	}

	public override void Refresh(ChronicleFunFactLevelEggItemData data)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		EggData = data;
		ChronicleFunFactState chronicleFunFactState = data.FunFactData?.State ?? ChronicleFunFactState.Lock;
		bool flag = chronicleFunFactState == ChronicleFunFactState.Finished;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(chronicleFunFactState == ChronicleFunFactState.UnLock);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(chronicleFunFactState == ChronicleFunFactState.Lock);
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(flag);
		}
		UUIText text = GetText(3);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.Name);
			FColor valueOrDefault = DefaultContentColor.GetValueOrDefault();
			if (!DefaultContentColor.HasValue)
			{
				valueOrDefault = ((UUIItem)text).GetColor();
				DefaultContentColor = valueOrDefault;
			}
			((UUIItem)text).SetColor(flag ? FColor.FromHex("#849094") : DefaultContentColor.Value);
		}
		UUIText text2 = GetText(6);
		if (text2 != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag2, ref val);
		}
		UUISprite? sprite4 = GetSprite(7);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetAlpha(flag ? 0.3f : 1f);
		}
	}

	private void OnClickBtnEggItem()
	{
		if (EggData != null)
		{
			OnEggItemClick?.Invoke(EggData);
		}
	}
}
