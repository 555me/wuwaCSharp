using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class MoonSignInPhase : UiPanelBase
{
	private class EMoonSignInPhaseDefine
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int DisableTexture = 2;
	}

	private int PhaseId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnClickUndeterminedToggle);
	}

	public void RefreshItem(int phaseId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(phaseId);
		if (phaseOfMoonById.HasValue)
		{
			PhaseId = phaseId;
			PhaseOfMoon value = phaseOfMoonById.Value;
			SetTextureShowUntilLoaded(value.Texture, GetTexture(1));
			value = phaseOfMoonById.Value;
			SetTextureShowUntilLoaded(value.Texture, GetTexture(2));
			MoonSignInData data = MoonSignInController.Instance.GetData();
			if (data != null)
			{
				bool flag = data.CheckPhaseLock(PhaseId);
				GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 2 : 0), false, false, false);
			}
		}
	}

	public void RefreshItemLockState()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (PhaseId != 0)
		{
			MoonSignInData data = MoonSignInController.Instance.GetData();
			if (data != null)
			{
				bool flag = data.CheckPhaseLock(PhaseId);
				GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 2 : 0), false, false, false);
			}
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickUndeterminedToggle();
	}

	private void OnClickUndeterminedToggle()
	{
		MoonSignInDetailViewOpenData param = new MoonSignInDetailViewOpenData
		{
			MoonId = PhaseId
		};
		UiManager.Instance.OpenView(EUiViewName.MoonSignInDetailView, param);
	}
}
