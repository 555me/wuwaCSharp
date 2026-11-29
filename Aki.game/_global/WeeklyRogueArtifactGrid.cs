using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueArtifactGrid : GridProxyAbstract<int>
{
	private enum EComponents
	{
		ToggleSelf,
		TexIcon,
		TxtName
	}

	public Action<int, bool>? OnSelectedChange;

	protected int TokenId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool arg = (int)GetExtendToggle(0).GetToggleState() == 1;
		OnSelectedChange?.Invoke(TokenId, arg);
	}

	public override void Refresh(int tokenId, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		TokenId = tokenId;
		if (tokenId != 0)
		{
			Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(tokenId);
			if (rogueWeeklyBuffPool.HasValue)
			{
				RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
				SetTextureShowUntilLoaded(value.BuffIcon, GetTexture(1));
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(2);
				value = rogueWeeklyBuffPool.Value;
				instance.SetLocalTextNew(text, value.BuffName);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return TokenId;
	}
}
