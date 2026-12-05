using System;
using CSharpScript.Launcher.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

namespace CSharpScript.Game.Module.Launcher.Action;

public class HotFixSubPackageDownLoadVersionTipsView : LaunchComponentsAction
{
	private static class EComponentDefine
	{
		public const int MaskBtn = 0;

		public const int BgItem = 1;

		public const int TitleText = 2;

		public const int ContentText = 3;
	}

	private const int BG_ITEM_OFFSETX = 45;

	private const int BG_ITEM_OFFSETZ = 20;

	private FVector TipsVector = new FVector();

	protected override void OnStart()
	{
		GetButton(0).OnClickCallBack.Bind((System.Action)(() =>
		{
			LauncherLog.Instance.Info("HotFixSubPackageDownLoadVersionTipsView MaskBtn", default(ReadOnlySpan<(string, object)>));
			SetActive(visibility: false);
		}));
	}

	public void RefreshItemByClearType(int clearType, FVector vector)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		HotFixManager.SetLocalText(GetText(2), "HotFixSubPackageClearTipsTitle_TipsTitle_" + HotFixDownSubPackageDownLoadMobileClearPopViewDefine.ClearTypeToTipsNumber[clearType]);
		HotFixManager.SetLocalText(GetText(3), "HotFixSubPackageClearTipsTitle_TipsDes_" + HotFixDownSubPackageDownLoadMobileClearPopViewDefine.ClearTypeToTipsNumber[clearType]);
		TipsVector.X = vector.X + 45f;
		TipsVector.Z = vector.Z + 20f;
		FHitResult val = new FHitResult();
		((USceneComponent)GetItem(1)).D_K2_SetWorldLocation(FVectorDouble.op_Implicit(ref TipsVector), false, ref val, false);
	}

	public HotFixSubPackageDownLoadVersionTipsView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
