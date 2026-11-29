using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsItemGrid : GridProxyAbstract<SurvivorsItemGainData>
{
	private static class EChildType
	{
		public const int QualitySprite = 0;

		public const int ItemTexture = 1;

		public const int BottomText = 2;

		public const int BgSprite = 3;

		public const int TopAdditionItem = 4;

		public const int BottomAdditionItem = 5;

		public const int ExtendToggle = 6;

		public const int UnderTextAdditionItem = 7;

		public const int SkinQualitySprite = 8;
	}

	private int CachedItemId = -1;

	private Action<int, int>? OnClick;

	private Func<int, bool>? CanExecuteChange;

	private UUIExtendToggle? Toggle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnExtendToggleStateChanged)) };
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(6);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChange == null || CanExecuteChange(GridIndex)));
		}
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		OnClick = callback;
	}

	public void SetCanExecuteChange(Func<int, bool> callback)
	{
		CanExecuteChange = callback;
	}

	public void SetToggleStateForce(bool isSelected, bool bFire = false, bool bJumpToLastFrame = false)
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), bFire, false, bJumpToLastFrame);
		}
	}

	private void OnExtendToggleStateChanged(EToggleState state)
	{
		if (OnClick != null)
		{
			OnClick(GridIndex, CachedItemId);
		}
	}

	public override void Refresh(SurvivorsItemGainData data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		CachedItemId = data.ConfigId;
		Nullable survivorsItem = SurvivorsRogueConfig.Instance.GetSurvivorsItem(CachedItemId);
		SurvivorsItem value = survivorsItem.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		UUIText? text = GetText(2);
		if (text != null)
		{
			value = survivorsItem.Value;
			text.ShowTextNew(value.Name);
		}
		UUISprite? sprite = GetSprite(0);
		value = survivorsItem.Value;
		SetQualityIconById(sprite, value.Quality);
		SetToggleStateForce(isSelected, bFire: false, bJumpToLastFrame: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleStateForce(isSelected: false);
	}
}
