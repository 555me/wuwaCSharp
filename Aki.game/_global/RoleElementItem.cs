using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleElementItem : UiPanelBase
{
	private enum ERoleElementItemDefine
	{
		ElementBgTexture,
		ElementHighlightTexture,
		ElementIconTexture,
		Toggle,
		ElementIconBgTexture
	}

	private RoleViewAgent? RoleViewAgent;

	private Nullable MainRoleConfig;

	private int Index = -1;

	private UiSequencePlayer? SequencePlayer;

	public Action<int>? OnClickAttach;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
			extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnToggleClick);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.OnPointUpCallBack).Unbind();
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		OnClickAttach?.Invoke(Index);
	}

	public void SetRoleViewAgent(RoleViewAgent roleViewAgent)
	{
		RoleViewAgent = roleViewAgent;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public int GetIndex()
	{
		return Index;
	}

	public Nullable GetData()
	{
		return MainRoleConfig;
	}

	public void Update(MainRoleConfig mainRoleConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		MainRoleConfig = mainRoleConfig;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(mainRoleConfig.Id);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		int elementId = value.ElementId;
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(elementId);
		if (elementInfo.HasValue)
		{
			ElementInfo value2 = elementInfo.Value;
			SetTextureByPath(value2.Icon, GetTexture(2));
			value2 = elementInfo.Value;
			SetTextureByPath(value2.ElementChangeTexture, GetTexture(0));
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				value2 = elementInfo.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value2.ElementChangeColor));
			}
			UUITexture? texture2 = GetTexture(4);
			if (texture2 != null)
			{
				value2 = elementInfo.Value;
				((UUIItem)texture2).SetColor(FColor.FromHex(value2.ElementChangeIconBgColor));
			}
			SetHighlight(isHighlight: false);
		}
	}

	public void SetIconBgAlpha(float alpha)
	{
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(Math.Clamp(alpha, 0f, 1f));
		}
	}

	public void SetHighlight(bool isHighlight)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isHighlight ? 1 : 0), true, false, false);
		}
	}

	public void PlayShow()
	{
		SequencePlayer?.PlaySequencePurely("Start");
	}

	public void PlayClose()
	{
		SequencePlayer?.PlaySequencePurely("Close");
	}

	public void PlayActivate()
	{
		SequencePlayer?.StopSequenceByKey("ActivateOut");
		SequencePlayer?.PlaySequencePurely("Activate");
	}

	public void PlayActivateOut()
	{
		SequencePlayer?.StopSequenceByKey("Activate");
		SequencePlayer?.PlaySequencePurely("ActivateOut");
	}
}
