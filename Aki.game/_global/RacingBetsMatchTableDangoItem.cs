using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsMatchTableDangoItem : GridProxyAbstract<IRacingBetsMatchTableDangoItemData>
{
	private class EComponent
	{
		public const int TextureIcon = 0;

		public const int ItemEmptyPanel = 1;

		public const int ItemCheerPanel = 2;
	}

	private bool IsNeedPlayLevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShow()
	{
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
	}

	public override void Refresh(IRacingBetsMatchTableDangoItemData data, bool isSelected, int gridIndex)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.DangoId == 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		if (!flag)
		{
			IsNeedPlayLevelSequence = data.IsNeedPlayLevelSequence;
			Nullable dangoById = DangoConfig.Instance.GetDangoById(data.DangoId);
			string path = string.Empty;
			UUITexture texture2 = GetTexture(0);
			Dango value;
			if (data.IsMatchFinished && data.IsPromote)
			{
				value = dangoById.Value;
				path = value.IconAttack;
			}
			if (data.IsMatchFinished && !data.IsPromote)
			{
				value = dangoById.Value;
				path = value.IconDamage;
				if (texture2 != null)
				{
					Nullable val = ((UUIItem)texture2).changeColor;
					((UUIItem)texture2).SetChangeColor(true, ref val);
				}
			}
			if (!data.IsMatchFinished)
			{
				string text;
				if (!data.IsCurMatch)
				{
					value = dangoById.Value;
					text = value.Icon;
				}
				else
				{
					value = dangoById.Value;
					text = value.IconAttack;
				}
				path = text;
			}
			SetTextureByPath(path, texture2);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsNeedCheer && !flag);
		}
	}

	protected override void OnBeforeHide()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnSequencePlayEvent(string seqName, string eventName)
	{
		if (IsNeedPlayLevelSequence && eventName == "Loop")
		{
			RootActor.PlayLevelSequenceByKey("Loop");
		}
	}
}
