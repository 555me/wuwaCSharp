using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MonsterDetectItem : GridProxyAbstract<MonsterDetectionRecord>
{
	private enum EDetectItemNodeDefine
	{
		MonsterToggle,
		NameText,
		UnknownItem,
		MonsterTexture
	}

	private MonsterDetectionRecord? Data;

	private UUIExtendToggle? ExtendToggle;

	private Action<int, UUIExtendToggle>? OnSelectedCallback;

	public void BindCallback(Action<int, UUIExtendToggle> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			OnCallback();
		}));
		ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		ExtendToggle.OnPostAudioEvent.Bind((Action<string>)((string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
		ExtendToggle.OnPostAudioStateEvent.Bind((Action<EToggleAudioTransitionState, string>)((EToggleAudioTransitionState state, string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		((FMulticastScriptDelegate)ExtendToggle.OnStateChange).Clear();
		((FScriptDelegate)ExtendToggle.OnPostAudioEvent).Unbind();
		((FScriptDelegate)ExtendToggle.OnPostAudioStateEvent).Unbind();
	}

	public override void Refresh(MonsterDetectionRecord data, bool isSelected, int gridIndex)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIItem item = GetItem(2);
		UUITexture texture = GetTexture(3);
		MonsterDetection conf;
		if (data.IsLock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_UnDiscovered_Text");
			item.SetUIActive(true);
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			MonsterInfoConfig instance = MonsterInfoConfig.Instance;
			conf = data.Conf;
			MonsterInfo value = instance.GetMonsterInfoConfig(conf.MonsterInfoId).Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
			item.SetUIActive(false);
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(value.Icon, texture);
		}
		RootItem.SetUIActive(true);
		int? currentMonsterId = AdventureGuideModel.Instance.CurrentMonsterId;
		conf = data.Conf;
		bool flag = currentMonsterId == conf.Id;
		Selected(flag, fire: false);
		if (flag)
		{
			OnCallback();
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected(bSelected: false);
	}

	private void OnCallback()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (OnSelectedCallback != null)
		{
			Action<int, UUIExtendToggle>? onSelectedCallback = OnSelectedCallback;
			MonsterDetection conf = Data.Conf;
			onSelectedCallback(conf.Id, ExtendToggle);
		}
	}

	private void Selected(bool bSelected, bool fire = true)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected)
		{
			ExtendToggle.SetToggleState((EToggleState)1, fire, false, false);
		}
		else
		{
			ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public UUIItem GetToggleItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get();
	}
}
