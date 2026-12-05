using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RacingBetsDangoSkillTip : UiViewBase
{
	private enum EComponent
	{
		SkillIcon,
		SkillText
	}

	public RacingBetsDangoSkillTip(UiViewInfo viewInfo)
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
		if (OpenParam is object[] array && array.Length >= 2)
		{
			int id = (int)array[0];
			DangoData dangoData = DangoManager.Instance.GetDangoData(id);
			SetTextureShowUntilLoaded(dangoData.IconAttack, GetTexture(0));
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(dangoData.GetDangoActiveSkillDesc(), true);
			}
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (OpenParam is object[] array && array.Length >= 2)
			{
				object obj = array[1];
				object obj2 = ((obj is UniTaskCompletionSource) ? obj : null);
				CloseMe();
				if (obj2 != null)
				{
					((UniTaskCompletionSource)obj2).TrySetResult();
				}
			}
		}), (Stat)null, (string)null);
	}
}
