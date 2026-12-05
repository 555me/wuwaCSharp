using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleDescribeComponent : UiPanelBase
{
	private class EComponent
	{
		public const int RoleNameText = 0;

		public const int UpItem = 1;

		public const int StarLayout = 2;

		public const int AttrTexture = 3;

		public const int AttrBgSprite = 4;

		public const int AttrSprite = 5;

		public const int BtnLook = 6;

		public const int JumpBtnRoot = 7;
	}

	private int GachaTextureInfoId;

	private LevelSequencePlayer? LevelSequencePlayer;

	private SimpleGenericLayout? StarLayout;

	public Action? OnClickLookCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnBtnLookClick));
		BtnBindInfo = list2;
	}

	private void OnBtnLookClick()
	{
		OnClickLookCallback?.Invoke();
	}

	public void SetLookBtnActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(2));
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public void Update(int gachaTextureInfoId, bool isUp = false)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		GachaTextureInfoId = gachaTextureInfoId;
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(GachaTextureInfoId);
		if (roleInfoById.HasValue)
		{
			UUIText? text = GetText(0);
			RoleInfo value = roleInfoById.Value;
			text.ShowTextNew(value.Name);
			CommonConfig instance = CommonConfig.Instance;
			value = roleInfoById.Value;
			Nullable elementConfig = instance.GetElementConfig(value.ElementId);
			UUITexture texture = GetTexture(3);
			UUISprite sprite = GetSprite(4);
			ElementInfo value2 = elementConfig.Value;
			SetTextureByPath(value2.Icon, texture);
			value2 = elementConfig.Value;
			SetSpriteByPath(value2.GachaElementBgSpritePath, sprite, setSize: false);
			value = roleInfoById.Value;
			UpdateQuality(value.QualityId);
			GetItem(1).SetUIActive(isUp);
		}
	}

	private void UpdateQuality(int quality)
	{
		StarLayout.RebuildLayout(quality);
	}

	public void OpenRolePreview()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(GachaTextureInfoId);
		UiManager instance = UiManager.Instance;
		EUiViewName roleHandBookRootView = EUiViewName.RoleHandBookRootView;
		GachaTextureInfo value = gachaTextureInfo.Value;
		instance.OpenView(roleHandBookRootView, value.TrialId);
	}

	public UUIItem? GetJumpBtnRoot()
	{
		return GetItem(7);
	}
}
