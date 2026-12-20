using System;
using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class EntryJson
{
	public List<ICdnUrlData>? CdnUrl;

	public float? SpeedRatio;

	public float? PriceRatio;

	public string? NoticeUrl;

	public List<ILoginServersData>? LoginServers;

	public IPrivateServersData? PrivateServers;

	public bool? GmOpen;

	public bool? RptOpen;

	public bool? EnablePatchRecovery;

	public bool? AsyncCheck;

	public bool? EnableShaderEarlyCompile;

	public bool? NewHttpTimer;

	public bool? NewHttpApi;

	public string? GARUrl;

	public string[]? GARUrls;

	public ITDConfig? TDCfg;

	public ITDConfig? KDCfg;

	public string[] ServerTimeUrl;

	public ILogReport? LogReport;

	public IUpdateUrl? PackageUpdateUrl;

	public IUpdateUrl? PackageUpdateDescUrl;

	public IUpdateUrl? ParallelPackageDescUrl;

	public bool? IosAuditFirstDownloadTip;

	public string? MixUri;

	public string? ResUri;

	public IGachaUrl? GachaUrl;

	public IGrayBoxConfig? GrayBox;

	public Dictionary<string, VulkanSettingConfig>? VulkanSettings;

	public Dictionary<string, IUdpRegion>? UdpDelay;

	public IEvalConfig? CdnEvalCfg;

	public ICdnScoreCfg? CdnScoreCfg;

	public Dictionary<string, string>? SDKEnvironment;

	public EntryJson()
	{
	}

	public EntryJson(EntryJson defaultObject, EntryJson? overrideObj)
	{
		CdnUrl = ((overrideObj != null && overrideObj.CdnUrl != null) ? overrideObj.CdnUrl : defaultObject?.CdnUrl);
		SpeedRatio = ((overrideObj != null && overrideObj.SpeedRatio.HasValue) ? overrideObj.SpeedRatio : new float?((defaultObject?.SpeedRatio).GetValueOrDefault()));
		PriceRatio = ((overrideObj != null && overrideObj.PriceRatio.HasValue) ? overrideObj.PriceRatio : new float?((defaultObject?.PriceRatio).GetValueOrDefault()));
		NoticeUrl = ((overrideObj != null && overrideObj.NoticeUrl != null) ? overrideObj.NoticeUrl : defaultObject?.NoticeUrl);
		LoginServers = ((overrideObj != null && overrideObj.LoginServers != null) ? overrideObj.LoginServers : defaultObject?.LoginServers);
		PrivateServers = ((overrideObj != null && overrideObj.PrivateServers != null) ? overrideObj.PrivateServers : defaultObject?.PrivateServers);
		GmOpen = ((overrideObj != null && overrideObj.GmOpen.HasValue) ? overrideObj.GmOpen : new bool?(defaultObject?.GmOpen == true));
		RptOpen = ((overrideObj != null && overrideObj.RptOpen.HasValue) ? overrideObj.RptOpen : new bool?(defaultObject?.RptOpen ?? true));
		EnablePatchRecovery = ((overrideObj != null && overrideObj.EnablePatchRecovery.HasValue) ? overrideObj.EnablePatchRecovery : new bool?(defaultObject?.EnablePatchRecovery == true));
		AsyncCheck = ((overrideObj != null && overrideObj.AsyncCheck.HasValue) ? overrideObj.AsyncCheck : new bool?(defaultObject?.AsyncCheck == true));
		EnableShaderEarlyCompile = ((overrideObj != null && overrideObj.EnableShaderEarlyCompile.HasValue) ? overrideObj.EnableShaderEarlyCompile : new bool?(defaultObject?.EnableShaderEarlyCompile == true));
		NewHttpTimer = ((overrideObj != null && overrideObj.NewHttpTimer.HasValue) ? overrideObj.NewHttpTimer : new bool?(defaultObject?.NewHttpTimer ?? true));
		NewHttpApi = ((overrideObj != null && overrideObj.NewHttpApi.HasValue) ? overrideObj.NewHttpApi : new bool?(defaultObject?.NewHttpApi ?? true));
		GARUrl = ((overrideObj != null && overrideObj.GARUrl != null) ? overrideObj.GARUrl : (defaultObject?.GARUrl ?? ""));
		GARUrls = ((overrideObj != null && overrideObj.GARUrls != null) ? overrideObj.GARUrls : (defaultObject?.GARUrls ?? Array.Empty<string>()));
		TDCfg = ((overrideObj != null && overrideObj.TDCfg != null) ? overrideObj.TDCfg : defaultObject?.TDCfg);
		KDCfg = ((overrideObj != null && overrideObj.KDCfg != null) ? overrideObj.KDCfg : defaultObject?.KDCfg);
		ServerTimeUrl = ((overrideObj != null && overrideObj.ServerTimeUrl != null) ? overrideObj.ServerTimeUrl : (defaultObject?.ServerTimeUrl ?? Array.Empty<string>()));
		LogReport = ((overrideObj != null && overrideObj.LogReport != null) ? overrideObj.LogReport : defaultObject?.LogReport);
		IosAuditFirstDownloadTip = ((overrideObj != null && overrideObj.IosAuditFirstDownloadTip.HasValue) ? overrideObj.IosAuditFirstDownloadTip : new bool?(defaultObject?.IosAuditFirstDownloadTip == true));
		MixUri = ((overrideObj != null && overrideObj.MixUri != null) ? overrideObj.MixUri : (defaultObject?.MixUri ?? ""));
		ResUri = ((overrideObj != null && overrideObj.ResUri != null) ? overrideObj.ResUri : (defaultObject?.ResUri ?? ""));
		GachaUrl = ((overrideObj != null && overrideObj.GachaUrl != null) ? overrideObj.GachaUrl : defaultObject?.GachaUrl);
		PackageUpdateUrl = ((overrideObj != null && overrideObj.PackageUpdateUrl != null) ? overrideObj.PackageUpdateUrl : defaultObject?.PackageUpdateUrl);
		PackageUpdateDescUrl = ((overrideObj != null && overrideObj.PackageUpdateDescUrl != null) ? overrideObj.PackageUpdateDescUrl : defaultObject?.PackageUpdateDescUrl);
		ParallelPackageDescUrl = ((overrideObj != null && overrideObj.ParallelPackageDescUrl != null) ? overrideObj.ParallelPackageDescUrl : defaultObject?.ParallelPackageDescUrl);
		GrayBox = ((overrideObj != null && overrideObj.GrayBox != null) ? overrideObj.GrayBox : defaultObject?.GrayBox);
		VulkanSettings = ((overrideObj != null && overrideObj.VulkanSettings != null) ? overrideObj.VulkanSettings : defaultObject?.VulkanSettings);
		SDKEnvironment = ((overrideObj != null && overrideObj.SDKEnvironment != null) ? overrideObj.SDKEnvironment : defaultObject?.SDKEnvironment);
		UdpDelay = ((overrideObj != null && overrideObj.UdpDelay != null) ? overrideObj.UdpDelay : defaultObject?.UdpDelay);
		CdnEvalCfg = ((overrideObj != null && overrideObj.CdnEvalCfg != null) ? overrideObj.CdnEvalCfg : defaultObject?.CdnEvalCfg);
		CdnScoreCfg = ((overrideObj != null && overrideObj.CdnScoreCfg != null) ? overrideObj.CdnScoreCfg : defaultObject?.CdnScoreCfg);
	}
}
