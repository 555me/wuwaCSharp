using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using UnrealEngine;

public class PhotoSaveViewParam
{
	public bool ScreenShot;

	public bool PrepareFullScreenShot;

	public bool IsHiddenBattleView;

	public HandBookPhotoData? HandBookPhotoData;

	public IReadOnlyList<GachaResult>? GachaData;

	public FragmentMemoryCollectData? FragmentMemory;

	public RoleSkinData? RoleSkinData;

	public VersionPreheatShareData? VersionPreheat;

	public Spring25ShareData? Spring25Data;

	public IBabelTowerSettlementViewData? BabelTowerSettlementViewData;

	public IWheelTowerSettlementViewData? WheelTowerSettlementViewData;

	public ShipTowerRecordShareData? ShipTowerRecordShareData;

	public UTexture2D? ExternalTexture;

	public Action? OnRetake;

	public string? DateText;

	public required int ShareId;

	public string? LogoConfigName;

	public bool? LogoLeft;

	public bool? CaptureFullScene;

	public EShareReportExtraType? ReportExtraType;
}
