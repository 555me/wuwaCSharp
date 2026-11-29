using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaSceneItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		Toggle,
		SceneTexture,
		TagPnl,
		LockPnl,
		NameText
	}

	private int? SceneId;

	public Action<int>? OnClickToggleBack { get; set; }

	public Func<int>? GetCurrentSceneId { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public override void Refresh(int sceneId, bool isSelected, int gridIndex)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SceneId = sceneId;
		GridIndex = gridIndex;
		DisplayIndex = gridIndex;
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(sceneId);
		if (mechaSceneConfig.HasValue)
		{
			MechaScene value = mechaSceneConfig.Value;
			SetTextureByPath(value.SceneIcon, GetTexture(1));
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(sceneId == MechaSystemModel.Instance.GetCurrentSceneId());
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(!MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(sceneId));
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value = mechaSceneConfig.Value;
			instance.SetLocalTextNew(text, value.SceneName);
		}
	}

	public override void Clear()
	{
		SceneId = null;
	}

	public void SetToggleState(bool isSelected, bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private bool CanExecuteChange()
	{
		if (!SceneId.HasValue)
		{
			return false;
		}
		return SceneId.Value != (GetCurrentSceneId?.Invoke() ?? 0);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (SceneId.HasValue)
		{
			OnClickToggleBack?.Invoke(SceneId.Value);
		}
	}
}
