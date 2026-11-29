using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RacingBetsTerrainTip : UiViewBase
{
	private class EComponent
	{
		public const int TerrainIcon = 0;

		public const int TerrainText = 1;
	}

	public RacingBetsTerrainTip(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnBeforeShow()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is object[] array) || array.Length < 3)
		{
			return;
		}
		int organId = (int)array[0];
		int id = (int)array[1];
		Nullable organConfig = RacingBetsConfig.Instance.GetOrganConfig(organId);
		DangoData dangoData = DangoManager.Instance.GetDangoData(id);
		SetTextureShowUntilLoaded(dangoData.IconAttack, GetTexture(0), (bool _) =>
		{
			UUITexture? texture = GetTexture(0);
			if (texture != null)
			{
				((UUITextureBase)texture).SetSizeFromTexture();
			}
		});
		TextConfig instance = TextConfig.Instance;
		RacingBetsOrgan value = organConfig.Value;
		string multiTextByKey = instance.GetMultiTextByKey(value.Name);
		TextConfig instance2 = TextConfig.Instance;
		value = organConfig.Value;
		string multiTextByKey2 = instance2.GetMultiTextByKey(value.ActivateDesc);
		string multiText = TextConfig.Instance.GetMultiText("Dango_InGame_SkillActivated", multiTextByKey, multiTextByKey2);
		GetText(1).SetText(multiText, true);
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (OpenParam is object[] array && array.Length >= 3)
			{
				CloseMe();
				(array[2] as CustomPromise<UniTaskVoid>)?.SetResult(default(UniTaskVoid));
			}
		}), (Stat)null, (string)null);
	}
}
