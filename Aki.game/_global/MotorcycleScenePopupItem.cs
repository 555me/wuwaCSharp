using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleScenePopupItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int SceneToggle = 0;

		public const int SceneTexture = 1;

		public const int SceneNameText = 2;

		public const int CurrentMarkItem = 3;

		public const int LockItem = 4;

		public const int RedDotItem = 5;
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
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public override void Refresh(int sceneId, bool isSelected, int gridIndex)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		SceneId = sceneId;
		GridIndex = gridIndex;
		DisplayIndex = gridIndex;
		Nullable motorSceneConfig = MotorDiyConfig.Instance.GetMotorSceneConfig(sceneId);
		if (motorSceneConfig.HasValue)
		{
			int currentSceneId = MotorcycleDiyModel.Instance.GetCurrentSceneId();
			bool uIActive = sceneId == currentSceneId;
			bool flag = MotorcycleDiyModel.Instance.HasScene(sceneId);
			MotorScene value = motorSceneConfig.Value;
			SetTextureByPath(value.SceneIcon, GetTexture(1));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = motorSceneConfig.Value;
			instance.SetLocalTextNew(text, value.SceneName);
			GetItem(3).SetUIActive(uIActive);
			GetItem(4).SetUIActive(!flag);
			RefreshRedDot();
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

	public void RefreshRedDot()
	{
		if (SceneId.HasValue)
		{
			UUIItem item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(MotorcycleDiyModel.Instance.RedDotHasNewScene(SceneId.Value));
			}
		}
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
		int num = GetCurrentSceneId?.Invoke() ?? 0;
		return SceneId.Value != num;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (SceneId.HasValue)
		{
			OnClickToggleBack?.Invoke(SceneId.Value);
		}
	}
}
