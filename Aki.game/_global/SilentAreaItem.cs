using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SilentAreaItem : GridProxyAbstract<ISilentAreaDetectionDynamicData>
{
	private enum EDetectItemNodeDefine
	{
		MonsterToggle,
		NameText,
		NormalIcon
	}

	private SilentAreaDetectionRecord? Data;

	private UUIExtendToggle? ExtendToggle;

	private Action<int, UUIExtendToggle>? OnSelectedCallback;

	public void BindCallback(Action<int, UUIExtendToggle> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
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

	public override void Refresh(ISilentAreaDetectionDynamicData data, bool isSelected, int gridIndex)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Data = data.SilentAreaDetectionData;
		SilentAreaDetection conf;
		if (Data.IsLock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_UnDiscovered_Text");
		}
		else
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			conf = Data.Conf;
			instance.SetLocalTextNew(text, conf.Name);
		}
		UUISprite sprite = GetSprite(2);
		((UUIItem)sprite).SetUIActive(true);
		conf = Data.Conf;
		int dangerType = conf.DangerType;
		SecondaryGuideData value = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf(dangerType).Value;
		SetSpriteByPath(value.Icon, sprite, setSize: false);
		RootItem.SetUIActive(true);
		int currentSilentId = AdventureGuideModel.Instance.CurrentSilentId;
		conf = Data.Conf;
		bool flag = currentSilentId == conf.Id;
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (OnSelectedCallback != null && Data != null)
		{
			Action<int, UUIExtendToggle>? onSelectedCallback = OnSelectedCallback;
			SilentAreaDetection conf = Data.Conf;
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
}
