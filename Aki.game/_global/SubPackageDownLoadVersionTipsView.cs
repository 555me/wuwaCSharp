using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SubPackageDownLoadVersionTipsView : UiPanelBase
{
	private class EComponentDefine
	{
		public const int MaskBtn = 0;

		public const int BgItem = 1;

		public const int TitleText = 2;

		public const int ContentText = 3;
	}

	private const int BG_ITEM_OFFSETX = 45;

	private const int BG_ITEM_OFFSETZ = 20;

	private FVectorDouble TipsVector = new FVectorDouble();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickMaskBtn)) };
	}

	public void RefreshItem(int versionId, FVectorDouble vector)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Nullable downLoadVersionByVersion = SubPackageConfig.Instance.GetDownLoadVersionByVersion(versionId);
		if (downLoadVersionByVersion.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			DownLoadVersion value = downLoadVersionByVersion.Value;
			instance.SetLocalTextNew(text, value.HelpTitle);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = downLoadVersionByVersion.Value;
			instance2.SetLocalTextNew(text2, value.HelpDesc);
			TipsVector.X = vector.X + 45.0;
			TipsVector.Z = vector.Z + 20.0;
			FHitResult val = new FHitResult();
			((USceneComponent)GetItem(1)).D_K2_SetWorldLocation(TipsVector, false, ref val, false);
		}
	}

	public void RefreshItemByClearType(ESubPackageDownLoadPackageType clearType, FVectorDouble vector)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "SubPackageClearTipsTitle_TipsTitle_" + SubPackageDefineClearTypeToTipsNumber.clearTypeToTipsNumber[clearType]);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "SubPackageClearTipsTitle_TipsDes_" + SubPackageDefineClearTypeToTipsNumber.clearTypeToTipsNumber[clearType]);
		TipsVector.X = vector.X + 45.0;
		TipsVector.Z = vector.Z + 20.0;
		FHitResult val = new FHitResult();
		((USceneComponent)GetItem(1)).D_K2_SetWorldLocation(TipsVector, false, ref val, false);
	}

	private void OnClickMaskBtn()
	{
		SetUiActive(visibility: false);
	}

	public SubPackageDownLoadVersionTipsView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
