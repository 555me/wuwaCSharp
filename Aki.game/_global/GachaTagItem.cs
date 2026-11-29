using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GachaTagItem : GridProxyAbstract<GachaPoolData>
{
	private enum EGachaTagCom
	{
		ContentNotSelectedSprite,
		ContentSelectedSprite,
		RedDotItem,
		TagToggle,
		TipItem,
		TipBgSprite,
		TipText
	}

	public GachaPoolData? Data;

	public Action<int>? SelectCallback;

	public Func<int, bool>? CanExecuteChange;

	public int GachaId => Data.GachaInfo.Id;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(TagToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(3).CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChange == null || CanExecuteChange(GridIndex)));
	}

	private void TagToggle(EToggleState toggleState)
	{
		SelectCallback?.Invoke(GridIndex);
	}

	public void SetSelected(bool selected)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (selected)
		{
			GetExtendToggle(3).SetToggleState((EToggleState)1, false, false, false);
			OnClickGachaScrollLogEvent onClickGachaScrollLogEvent = new OnClickGachaScrollLogEvent();
			onClickGachaScrollLogEvent.i_gacha_id = GachaId;
			LogReportController.Instance.LogReport(onClickGachaScrollLogEvent);
		}
		else
		{
			GetExtendToggle(3).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void RefreshRedDot()
	{
		bool flag = GachaModel.Instance.CheckNewGachaPoolById(GachaId);
		if (!flag)
		{
			ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(GachaId);
			ProtoGachaPoolInfo? protoGachaPoolInfo = gachaInfo?.GetFirstValidPool();
			if (protoGachaPoolInfo != null && protoGachaPoolInfo.UiType == 5)
			{
				bool num = gachaInfo != null && gachaInfo.UsePoolId == 0;
				bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.FirstOpenCommonWeaponSelect, defaultValue: false);
				flag = num && !player;
			}
			int accumulateId = gachaInfo?.GachaAccumulateId ?? 0;
			GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(accumulateId);
			if (accumulateData != null && accumulateData.HasClaimable)
			{
				flag = accumulateData.HasClaimable;
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	public void InitData()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		int id = Data.PoolInfo.Id;
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(id);
		if (!gachaViewInfo.HasValue)
		{
			Log.Instance.Warn((ELogModule)160, (ELogAuthor)35, $"获取抽卡界面信息失败，请检查GachaViewInfo表，GachaId:{GachaId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		SetSpriteByPath(value.TagNotSelectedSpritePath, GetSprite(0), setSize: false);
		value = gachaViewInfo.Value;
		SetSpriteByPath(value.TagSelectedSpritePath, GetSprite(1), setSize: false);
		GetItem(4).SetUIActive(true);
		value = gachaViewInfo.Value;
		int type = value.Type;
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig(type);
		GachaViewTypeInfo value2 = gachaViewTypeConfig.Value;
		string tagText = value2.TagText;
		if (tagText != null && !StringUtils.IsBlank(tagText))
		{
			GetItem(4).SetUIActive(true);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			value2 = gachaViewTypeConfig.Value;
			instance.SetLocalTextNew(text, value2.TagText);
			value2 = gachaViewTypeConfig.Value;
			FColor color = FColor.FromHex(value2.TagColor);
			((UUIItem)GetSprite(5)).SetColor(color);
		}
		else
		{
			GetItem(4).SetUIActive(false);
		}
	}

	public override void Refresh(GachaPoolData data, bool isSelected, int gridIndex)
	{
		Data = data;
		InitData();
		RefreshRedDot();
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}

	public override object GetKey(GachaPoolData data, int displayIndex)
	{
		return GachaId;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(selected: false);
	}
}
