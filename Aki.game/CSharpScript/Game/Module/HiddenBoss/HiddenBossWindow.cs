using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.HiddenBoss;

public class HiddenBossWindow : UiViewBase
{
	private enum EComponents
	{
		PanelTips,
		TxtName,
		TexHeadIcon
	}

	public HiddenBossWindow(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnPanelTipsBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IHiddenBossUiParams hiddenBossUiParams = OpenParam as IHiddenBossUiParams;
		HiddenBossWindow value = LevelPlayReportConfig.Instance.GetHiddenBossWindowConfig(hiddenBossUiParams.UiId).Value;
		SetTexNameByTextId(value.BossName);
		UUITexture texture = GetTexture(2);
		SetTextureByPath(value.IconRefPath, texture);
	}

	private void OnPanelTipsBtnClick()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		IHiddenBossUiParams hiddenBossUiParams = OpenParam as IHiddenBossUiParams;
		HiddenBossWindow value = LevelPlayReportConfig.Instance.GetHiddenBossWindowConfig(hiddenBossUiParams.UiId).Value;
		int markId = value.MarkId;
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("弹窗Id", hiddenBossUiParams.UiId);
			buffer[1] = ("标记Id", value.MarkId);
			instance.Error((ELogModule)256, (ELogAuthor)64, "[讨伐报告]隐藏boss解锁弹窗找不到对应的标记配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CloseMe();
		int markType = 0;
		if (val.Value.IsT1)
		{
			MapMark asT = val.Value.AsT1;
			markType = asT.ObjectType;
		}
		else if (val.Value.IsT2)
		{
			DynamicMapMark asT2 = val.Value.AsT2;
			markType = asT2.ObjectType;
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = markId,
			MarkType = (EMarkType)markType
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void SetTexNameByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	protected override void OnAfterShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			CloseMe();
		}), (Stat)null, (string)null);
	}
}
