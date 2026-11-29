using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RacingBetsSpecialTip : UiViewBase
{
	private class EComponent
	{
		public const int SpecialIcon = 0;

		public const int SpecialText = 1;
	}

	public RacingBetsSpecialTip(UiViewInfo viewInfo)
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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is object[] array && array.Length >= 3)
		{
			int id = (int)array[0];
			DangoData dangoData = DangoManager.Instance.GetDangoData(id);
			SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(0));
			int id2 = (int)array[1];
			Nullable dangoSkillById = DangoConfig.Instance.GetDangoSkillById(id2);
			TextConfig instance = TextConfig.Instance;
			DangoSkill value = dangoSkillById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			TextConfig instance2 = TextConfig.Instance;
			value = dangoSkillById.Value;
			string multiTextByKey2 = instance2.GetMultiTextByKey(value.ActivateDesc);
			string multiText = TextConfig.Instance.GetMultiText("Dango_InGame_SkillActivated", multiTextByKey, multiTextByKey2);
			GetText(1).SetText(multiText, true);
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (OpenParam is object[] array && array.Length >= 3)
		{
			CloseMe();
			(array[2] as UniTaskCompletionSource<bool>)?.TrySetResult(true);
		}
	}
}
