using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KurotatoAttrChangePanel : UiPanelBase
{
	private static class EComp
	{
		public const int TextLevelUp = 0;

		public const int PanelAttrList = 1;

		public const int ItemAttr = 2;
	}

	private const int MAX_ATTR_COUNT = 3;

	private const float HIDE_DELAY = 3000f;

	private GenericLayout<KurotatoAttrChangeItem, IKurotatoAttrChangeData>? AttrLayout;

	private readonly List<IKurotatoAttrChangeData> AttrQueue = new List<IKurotatoAttrChangeData>();

	private float LevelHideTimer;

	private float AttrHideTimer;

	private LevelSequencePlayer SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		AttrLayout = new GenericLayout<KurotatoAttrChangeItem, IKurotatoAttrChangeData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new KurotatoAttrChangeItem());
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(false);
	}

	public void ShowLevelUp()
	{
		SetUiActive(visibility: true);
		((UUIItem)GetText(0)).SetUIActive(true);
		LevelHideTimer = 3000f;
		SeqPlayer.PlayOrReplaySequenceByName("Start");
	}

	public void ShowAttrChange(IDictionary<int, int> propertyValues)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, int> propertyValue in propertyValues)
		{
			int key = propertyValue.Key;
			int systemPropertyValue = KurotatoModel.Instance.GetSystemPropertyValue(key);
			int num = propertyValue.Value - systemPropertyValue;
			if (num == 0)
			{
				continue;
			}
			Nullable propertyById = KurotatoConfig.Instance.GetPropertyById(key);
			if (!propertyById.HasValue)
			{
				continue;
			}
			KurotatoProperty value = propertyById.Value;
			if (!value.IsBlockFloat)
			{
				string text = ((num >= 0) ? "+" : "-");
				string propertyShowValue = KurotatoUtil.GetPropertyShowValue(key, Math.Abs(num));
				value = propertyById.Value;
				string text2 = ConfigMultiTextLang.GetLocalTextNew(value.ShowName, (string)null);
				if (text2 == null)
				{
					value = propertyById.Value;
					text2 = value.ShowName;
				}
				string text3 = text2;
				string valueStr = text + propertyShowValue;
				float currentValue = num;
				value = propertyById.Value;
				string text4 = KurotatoUtil.WrapAttrValueColor(valueStr, currentValue, value.BasicValue);
				List<IKurotatoAttrChangeData> attrQueue = AttrQueue;
				KurotatoAttrChangeData kurotatoAttrChangeData = new KurotatoAttrChangeData
				{
					Text = text3 + " " + text4
				};
				value = propertyById.Value;
				kurotatoAttrChangeData.IconPath = value.Icon;
				attrQueue.Add(kurotatoAttrChangeData);
			}
		}
		if (AttrQueue.Count != 0)
		{
			if (AttrQueue.Count > 3)
			{
				AttrQueue.RemoveRange(0, AttrQueue.Count - 3);
			}
			AttrLayout.RefreshByData(AttrQueue);
			AttrHideTimer = 3000f;
		}
	}

	public void OnTick(float dt)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (LevelHideTimer > 0f)
		{
			LevelHideTimer -= dt;
			if (LevelHideTimer <= 0f)
			{
				((UUIItem)GetText(0)).SetUIActive(false);
			}
		}
		if (AttrHideTimer > 0f)
		{
			AttrHideTimer -= dt;
			if (AttrHideTimer <= 0f)
			{
				AttrQueue.Clear();
				((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(false);
			}
		}
		if (LevelHideTimer <= 0f && AttrHideTimer <= 0f)
		{
			SetUiActive(visibility: false);
		}
	}
}
