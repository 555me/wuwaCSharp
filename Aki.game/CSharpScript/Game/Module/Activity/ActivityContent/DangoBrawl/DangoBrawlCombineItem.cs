using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineItem : UiPanelBase
{
	private enum EComponents
	{
		BtnCombine,
		TexIcon,
		SprQuality
	}

	private DangoBrawlCombineRowData? Data;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCombine));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearSequencePlayer();
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void Refresh(DangoBrawlCombineRowData data)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(data.ResultItemId);
		if (itemConfigById.HasValue)
		{
			DangoBrawlItem value = itemConfigById.Value;
			SetTextureByPath(value.IconHandBook, GetTexture(1));
			DangoBrawlConfig instance = DangoBrawlConfig.Instance;
			value = itemConfigById.Value;
			Nullable itemQualityConfigById = instance.GetItemQualityConfigById(value.Quality);
			if (itemQualityConfigById.HasValue)
			{
				DangoBrawlItemQuality value2 = itemQualityConfigById.Value;
				SetSpriteByPath(value2.CombineBgIcon, GetSprite(2), setSize: false);
			}
			SequencePlayer?.PlaySequencePurely("Start");
		}
	}

	private void OnClickCombine()
	{
		if (Data.HasValue && !DangoBrawlViewManager.TryBlockIfThreeChoose() && !DangoBrawlViewManager.TryBlockIfCombineUniqueWeapon(Data.Value))
		{
			DangoBrawlCombineRowData value = Data.Value;
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
			{
				FocusConfigId = value.ResultItemId,
				AllowCombine = true,
				UseActData = true,
				ShowIntoSelf = true,
				ShowSelfIntoOther = true,
				UseIntoSelfTitleQuick = true
			});
		}
	}
}
