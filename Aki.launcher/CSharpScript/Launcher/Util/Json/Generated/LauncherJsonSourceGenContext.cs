using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CSharpScript.Core.Net;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.PreDownload;
using CSharpScript.Launcher.Server;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;

namespace CSharpScript.Launcher.Util.Json.Generated;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata, IncludeFields = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(ClientFightConfigData))]
[JsonSerializable(typeof(EntryJson))]
[JsonSerializable(typeof(PatchManifestJson))]
[JsonSerializable(typeof(RemoteVideoConfig))]
[JsonSerializable(typeof(RemoteVideoConfigUpdateTime))]
[JsonSerializable(typeof(GameWindowStateData))]
[JsonSerializable(typeof(UserInfo))]
[JsonSerializable(typeof(ILocalSendedSave))]
[JsonSerializable(typeof(INetworkDetectionConfig))]
[JsonSerializable(typeof(IBlockResponseData))]
[JsonSerializable(typeof(ICheckoutProductResponse))]
[JsonSerializable(typeof(IConfigJson))]
[JsonSerializable(typeof(IConnectResponse))]
[JsonSerializable(typeof(IGetAccessTokenResponse))]
[JsonSerializable(typeof(IIdTokenData))]
[JsonSerializable(typeof(ILoginResponse))]
[JsonSerializable(typeof(IQueryGoodsResponse))]
[JsonSerializable(typeof(IRenewAccessTokenResponse))]
[JsonSerializable(typeof(IReportResponse))]
[JsonSerializable(typeof(ISdkRequestEmailCodeResponse))]
[JsonSerializable(typeof(SdkPlatformConfig))]
[JsonSerializable(typeof(PreDownloadConfig))]
[JsonSerializable(typeof(RemoteConfig))]
[JsonSerializable(typeof(RemoteVersionConfig))]
[JsonSerializable(typeof(LoginPlayerInfo))]
[JsonSerializable(typeof(HttpSubPackageResult))]
[JsonSerializable(typeof(PakListConfig))]
[JsonSerializable(typeof(HttpResult))]
[JsonSerializable(typeof(LoginNoticeEx))]
[JsonSerializable(typeof(Result))]
[JsonSerializable(typeof(Dictionary<int, double>))]
[JsonSerializable(typeof(Dictionary<string, double>))]
[JsonSerializable(typeof(Dictionary<string, PatchManifestJson>))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(HotPatchLog))]
[JsonSerializable(typeof(HotPatchLogResult))]
[JsonSerializable(typeof(LoginLogEvent))]
[JsonSerializable(typeof(AppLinksLog))]
[JsonSerializable(typeof(HotPatchLogData))]
[JsonSerializable(typeof(StorageAlertLog))]
[JsonSerializable(typeof(InitialResDownloadStateLog))]
[JsonSerializable(typeof(ResDownloadDeviceStorageState))]
[JsonSerializable(typeof(InitialMobileResCleanUpViewStateLog))]
[JsonSerializable(typeof(MobileResCleanUpStateLogContentData))]
[JsonSerializable(typeof(MobileResCleanUpStateLog))]
[JsonSerializable(typeof(MobileResCleanUpFinishStateLog))]
[JsonSerializable(typeof(LauncherNetworkDetectionBaseLog))]
[JsonSerializable(typeof(LauncherNetworkDetectionProgressLog))]
[JsonSerializable(typeof(LauncherNetworkDetectionResultLog))]
[JsonSerializable(typeof(LauncherVersionFirstDownloadTypeLog))]
[JsonSerializable(typeof(LoginLogEventDefine))]
[JsonSerializable(typeof(LoginProcessLink))]
[JsonSerializable(typeof(HotPatchLoginReport))]
[JsonSerializable(typeof(SdkGameLoadComplete))]
[JsonSerializable(typeof(SdkReportData))]
[JsonSerializable(typeof(SdkLogoReportData))]
[JsonSerializable(typeof(SdkCheckVersionStart))]
[JsonSerializable(typeof(SdkCheckVersionEnd))]
[JsonSerializable(typeof(SdkCheckVersionFail))]
[JsonSerializable(typeof(SdkResourceDownloadStart))]
[JsonSerializable(typeof(SdkResourceDownloadEnd))]
[JsonSerializable(typeof(SdkResourceDownloadFail))]
[GeneratedCode("System.Text.Json.SourceGeneration", "9.0.12.26613")]
internal class LauncherJsonSourceGenContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<float?>? _NullableSingle;

	private JsonTypeInfo<GatewayLatencyConfigVo>? _GatewayLatencyConfigVo;

	private JsonTypeInfo<NetHostInfo>? _NetHostInfo;

	private JsonTypeInfo<AppLinksLog>? _AppLinksLog;

	private JsonTypeInfo<ClientFightConfigData>? _ClientFightConfigData;

	private JsonTypeInfo<EntryJson>? _EntryJson;

	private JsonTypeInfo<ICdnScoreCfg>? _ICdnScoreCfg;

	private JsonTypeInfo<ICdnScoreFormula>? _ICdnScoreFormula;

	private JsonTypeInfo<ICdnScoreStep>? _ICdnScoreStep;

	private JsonTypeInfo<ICdnUrlData>? _ICdnUrlData;

	private JsonTypeInfo<IEvalConfig>? _IEvalConfig;

	private JsonTypeInfo<IEvalNetworkConfig>? _IEvalNetworkConfig;

	private JsonTypeInfo<IGachaUrl>? _IGachaUrl;

	private JsonTypeInfo<IGrayBoxConfig>? _IGrayBoxConfig;

	private JsonTypeInfo<IGrayBoxItemConfig>? _IGrayBoxItemConfig;

	private JsonTypeInfo<ILoginServersData>? _ILoginServersData;

	private JsonTypeInfo<ILogReport>? _ILogReport;

	private JsonTypeInfo<IPrivateServersData>? _IPrivateServersData;

	private JsonTypeInfo<ITDConfig>? _ITDConfig;

	private JsonTypeInfo<IUdpProbe>? _IUdpProbe;

	private JsonTypeInfo<IUdpRegion>? _IUdpRegion;

	private JsonTypeInfo<IUpdateUrl>? _IUpdateUrl;

	private JsonTypeInfo<VulkanSettingConfig>? _VulkanSettingConfig;

	private JsonTypeInfo<PatchManifest>? _PatchManifest;

	private JsonTypeInfo<PatchManifestJson>? _PatchManifestJson;

	private JsonTypeInfo<RemotePakMapConfig>? _RemotePakMapConfig;

	private JsonTypeInfo<RemoteVideoConfig>? _RemoteVideoConfig;

	private JsonTypeInfo<RemoteVideoConfigUpdateTime>? _RemoteVideoConfigUpdateTime;

	private JsonTypeInfo<VideoItem>? _VideoItem;

	private JsonTypeInfo<GameWindowStateData>? _GameWindowStateData;

	private JsonTypeInfo<SdkCheckVersionEnd>? _SdkCheckVersionEnd;

	private JsonTypeInfo<SdkCheckVersionFail>? _SdkCheckVersionFail;

	private JsonTypeInfo<SdkCheckVersionStart>? _SdkCheckVersionStart;

	private JsonTypeInfo<SdkLogoReportData>? _SdkLogoReportData;

	private JsonTypeInfo<SdkReportData>? _SdkReportData;

	private JsonTypeInfo<SdkResourceDownloadEnd>? _SdkResourceDownloadEnd;

	private JsonTypeInfo<SdkResourceDownloadFail>? _SdkResourceDownloadFail;

	private JsonTypeInfo<SdkResourceDownloadStart>? _SdkResourceDownloadStart;

	private JsonTypeInfo<UserInfo>? _UserInfo;

	private JsonTypeInfo<HotPatchLog>? _HotPatchLog;

	private JsonTypeInfo<HotPatchLogData>? _HotPatchLogData;

	private JsonTypeInfo<HotPatchLoginReport>? _HotPatchLoginReport;

	private JsonTypeInfo<HotPatchLogResult>? _HotPatchLogResult;

	private JsonTypeInfo<InitialMobileResCleanUpViewStateLog>? _InitialMobileResCleanUpViewStateLog;

	private JsonTypeInfo<InitialResDownloadStateLog>? _InitialResDownloadStateLog;

	private JsonTypeInfo<LauncherNetworkDetectionBaseLog>? _LauncherNetworkDetectionBaseLog;

	private JsonTypeInfo<LauncherNetworkDetectionProgressLog>? _LauncherNetworkDetectionProgressLog;

	private JsonTypeInfo<LauncherNetworkDetectionResultLog>? _LauncherNetworkDetectionResultLog;

	private JsonTypeInfo<LauncherVersionFirstDownloadTypeLog>? _LauncherVersionFirstDownloadTypeLog;

	private JsonTypeInfo<LoginLogEvent>? _LoginLogEvent;

	private JsonTypeInfo<LoginLogEventDefine>? _LoginLogEventDefine;

	private JsonTypeInfo<LoginProcessLink>? _LoginProcessLink;

	private JsonTypeInfo<ILocalSendedSave>? _ILocalSendedSave;

	private JsonTypeInfo<MobileResCleanUpFinishStateLog>? _MobileResCleanUpFinishStateLog;

	private JsonTypeInfo<MobileResCleanUpStateLog>? _MobileResCleanUpStateLog;

	private JsonTypeInfo<MobileResCleanUpStateLogContentData>? _MobileResCleanUpStateLogContentData;

	private JsonTypeInfo<INetworkDetectionConfig>? _INetworkDetectionConfig;

	private JsonTypeInfo<BilibiliParam>? _BilibiliParam;

	private JsonTypeInfo<ClientSwitch>? _ClientSwitch;

	private JsonTypeInfo<ClientUrl>? _ClientUrl;

	private JsonTypeInfo<CsLinkEntry>? _CsLinkEntry;

	private JsonTypeInfo<DouyinParam>? _DouyinParam;

	private JsonTypeInfo<IBlockData>? _IBlockData;

	private JsonTypeInfo<IBlockDataContent>? _IBlockDataContent;

	private JsonTypeInfo<IBlockResponseData>? _IBlockResponseData;

	private JsonTypeInfo<ICheckoutProductResponse>? _ICheckoutProductResponse;

	private JsonTypeInfo<IConfigJson>? _IConfigJson;

	private JsonTypeInfo<IConnectResponse>? _IConnectResponse;

	private JsonTypeInfo<IConnectResponseData>? _IConnectResponseData;

	private JsonTypeInfo<IGetAccessTokenResponse>? _IGetAccessTokenResponse;

	private JsonTypeInfo<IGetAccessTokenResponseData>? _IGetAccessTokenResponseData;

	private JsonTypeInfo<IIdTokenData>? _IIdTokenData;

	private JsonTypeInfo<ILoginResponse>? _ILoginResponse;

	private JsonTypeInfo<ILoginResponseData>? _ILoginResponseData;

	private JsonTypeInfo<IPlatformData>? _IPlatformData;

	private JsonTypeInfo<IPlatformReleaseData>? _IPlatformReleaseData;

	private JsonTypeInfo<IQueryGoodsResponse>? _IQueryGoodsResponse;

	private JsonTypeInfo<IQueryGoodsResponseData>? _IQueryGoodsResponseData;

	private JsonTypeInfo<IRenewAccessTokenResponse>? _IRenewAccessTokenResponse;

	private JsonTypeInfo<IRenewAccessTokenResponseData>? _IRenewAccessTokenResponseData;

	private JsonTypeInfo<IReportResponse>? _IReportResponse;

	private JsonTypeInfo<ISdkRequestEmailCodeResponse>? _ISdkRequestEmailCodeResponse;

	private JsonTypeInfo<KujiequParam>? _KujiequParam;

	private JsonTypeInfo<LoginElement>? _LoginElement;

	private JsonTypeInfo<QQParam>? _QQParam;

	private JsonTypeInfo<SdkPlatformConfig>? _SdkPlatformConfig;

	private JsonTypeInfo<ShareSDKParam>? _ShareSDKParam;

	private JsonTypeInfo<ThirdLogin>? _ThirdLogin;

	private JsonTypeInfo<ThirdShareParams>? _ThirdShareParams;

	private JsonTypeInfo<WeChatParam>? _WeChatParam;

	private JsonTypeInfo<WeiboParam>? _WeiboParam;

	private JsonTypeInfo<PreDownloadConfig>? _PreDownloadConfig;

	private JsonTypeInfo<RemoteConfig>? _RemoteConfig;

	private JsonTypeInfo<RemoteVersionConfig>? _RemoteVersionConfig;

	private JsonTypeInfo<ResDownloadDeviceStorageState>? _ResDownloadDeviceStorageState;

	private JsonTypeInfo<SdkGameLoadComplete>? _SdkGameLoadComplete;

	private JsonTypeInfo<LoginPlayerInfo>? _LoginPlayerInfo;

	private JsonTypeInfo<UserRegionInfo>? _UserRegionInfo;

	private JsonTypeInfo<StorageAlertLog>? _StorageAlertLog;

	private JsonTypeInfo<HttpSubPackageResult>? _HttpSubPackageResult;

	private JsonTypeInfo<ResourcePackagePositionData>? _ResourcePackagePositionData;

	private JsonTypeInfo<PakListConfig>? _PakListConfig;

	private JsonTypeInfo<VersionItem>? _VersionItem;

	private JsonTypeInfo<HttpResult>? _HttpResult;

	private JsonTypeInfo<LoginNoticeEx>? _LoginNoticeEx;

	private JsonTypeInfo<Result>? _Result;

	private JsonTypeInfo<ResultData>? _ResultData;

	private JsonTypeInfo<Dictionary<int, double>>? _DictionaryInt32Double;

	private JsonTypeInfo<Dictionary<string, double>>? _DictionaryStringDouble;

	private JsonTypeInfo<Dictionary<string, IUdpRegion>>? _DictionaryStringIUdpRegion;

	private JsonTypeInfo<Dictionary<string, VulkanSettingConfig>>? _DictionaryStringVulkanSettingConfig;

	private JsonTypeInfo<Dictionary<string, PatchManifestJson>>? _DictionaryStringPatchManifestJson;

	private JsonTypeInfo<Dictionary<string, VideoItem>>? _DictionaryStringVideoItem;

	private JsonTypeInfo<Dictionary<string, CsLinkEntry>>? _DictionaryStringCsLinkEntry;

	private JsonTypeInfo<Dictionary<string, VersionItem>>? _DictionaryStringVersionItem;

	private JsonTypeInfo<Dictionary<string, object>>? _DictionaryStringObject;

	private JsonTypeInfo<Dictionary<string, string>>? _DictionaryStringString;

	private JsonTypeInfo<List<NetHostInfo>>? _ListNetHostInfo;

	private JsonTypeInfo<List<ICdnScoreFormula>>? _ListICdnScoreFormula;

	private JsonTypeInfo<List<ICdnScoreStep>>? _ListICdnScoreStep;

	private JsonTypeInfo<List<ICdnUrlData>>? _ListICdnUrlData;

	private JsonTypeInfo<List<IGrayBoxItemConfig>>? _ListIGrayBoxItemConfig;

	private JsonTypeInfo<List<ILoginServersData>>? _ListILoginServersData;

	private JsonTypeInfo<List<IUdpProbe>>? _ListIUdpProbe;

	private JsonTypeInfo<List<MobileResCleanUpStateLogContentData>>? _ListMobileResCleanUpStateLogContentData;

	private JsonTypeInfo<List<IBlockDataContent>>? _ListIBlockDataContent;

	private JsonTypeInfo<List<IQueryGoodsResponseData>>? _ListIQueryGoodsResponseData;

	private JsonTypeInfo<List<UserRegionInfo>>? _ListUserRegionInfo;

	private JsonTypeInfo<List<ResourcePackagePositionData>>? _ListResourcePackagePositionData;

	private JsonTypeInfo<List<VersionItem>>? _ListVersionItem;

	private JsonTypeInfo<List<int>>? _ListInt32;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<List<uint>>? _ListUInt32;

	private JsonTypeInfo<JsonElement>? _JsonElement;

	private JsonTypeInfo<JsonElement?>? _NullableJsonElement;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<int[]>? _Int32Array;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<long?>? _NullableInt64;

	private JsonTypeInfo<object>? _Object;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<string[]>? _StringArray;

	private JsonTypeInfo<uint>? _UInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		IncludeFields = true
	};

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<float?> NullableSingle => _NullableSingle ?? (_NullableSingle = (JsonTypeInfo<float?>)Options.GetTypeInfo(typeof(float?)));

	public JsonTypeInfo<GatewayLatencyConfigVo> GatewayLatencyConfigVo => _GatewayLatencyConfigVo ?? (_GatewayLatencyConfigVo = (JsonTypeInfo<GatewayLatencyConfigVo>)Options.GetTypeInfo(typeof(GatewayLatencyConfigVo)));

	public JsonTypeInfo<NetHostInfo> NetHostInfo => _NetHostInfo ?? (_NetHostInfo = (JsonTypeInfo<NetHostInfo>)Options.GetTypeInfo(typeof(NetHostInfo)));

	public JsonTypeInfo<AppLinksLog> AppLinksLog => _AppLinksLog ?? (_AppLinksLog = (JsonTypeInfo<AppLinksLog>)Options.GetTypeInfo(typeof(AppLinksLog)));

	public JsonTypeInfo<ClientFightConfigData> ClientFightConfigData => _ClientFightConfigData ?? (_ClientFightConfigData = (JsonTypeInfo<ClientFightConfigData>)Options.GetTypeInfo(typeof(ClientFightConfigData)));

	public JsonTypeInfo<EntryJson> EntryJson => _EntryJson ?? (_EntryJson = (JsonTypeInfo<EntryJson>)Options.GetTypeInfo(typeof(EntryJson)));

	public JsonTypeInfo<ICdnScoreCfg> ICdnScoreCfg => _ICdnScoreCfg ?? (_ICdnScoreCfg = (JsonTypeInfo<ICdnScoreCfg>)Options.GetTypeInfo(typeof(ICdnScoreCfg)));

	public JsonTypeInfo<ICdnScoreFormula> ICdnScoreFormula => _ICdnScoreFormula ?? (_ICdnScoreFormula = (JsonTypeInfo<ICdnScoreFormula>)Options.GetTypeInfo(typeof(ICdnScoreFormula)));

	public JsonTypeInfo<ICdnScoreStep> ICdnScoreStep => _ICdnScoreStep ?? (_ICdnScoreStep = (JsonTypeInfo<ICdnScoreStep>)Options.GetTypeInfo(typeof(ICdnScoreStep)));

	public JsonTypeInfo<ICdnUrlData> ICdnUrlData => _ICdnUrlData ?? (_ICdnUrlData = (JsonTypeInfo<ICdnUrlData>)Options.GetTypeInfo(typeof(ICdnUrlData)));

	public JsonTypeInfo<IEvalConfig> IEvalConfig => _IEvalConfig ?? (_IEvalConfig = (JsonTypeInfo<IEvalConfig>)Options.GetTypeInfo(typeof(IEvalConfig)));

	public JsonTypeInfo<IEvalNetworkConfig> IEvalNetworkConfig => _IEvalNetworkConfig ?? (_IEvalNetworkConfig = (JsonTypeInfo<IEvalNetworkConfig>)Options.GetTypeInfo(typeof(IEvalNetworkConfig)));

	public JsonTypeInfo<IGachaUrl> IGachaUrl => _IGachaUrl ?? (_IGachaUrl = (JsonTypeInfo<IGachaUrl>)Options.GetTypeInfo(typeof(IGachaUrl)));

	public JsonTypeInfo<IGrayBoxConfig> IGrayBoxConfig => _IGrayBoxConfig ?? (_IGrayBoxConfig = (JsonTypeInfo<IGrayBoxConfig>)Options.GetTypeInfo(typeof(IGrayBoxConfig)));

	public JsonTypeInfo<IGrayBoxItemConfig> IGrayBoxItemConfig => _IGrayBoxItemConfig ?? (_IGrayBoxItemConfig = (JsonTypeInfo<IGrayBoxItemConfig>)Options.GetTypeInfo(typeof(IGrayBoxItemConfig)));

	public JsonTypeInfo<ILoginServersData> ILoginServersData => _ILoginServersData ?? (_ILoginServersData = (JsonTypeInfo<ILoginServersData>)Options.GetTypeInfo(typeof(ILoginServersData)));

	public JsonTypeInfo<ILogReport> ILogReport => _ILogReport ?? (_ILogReport = (JsonTypeInfo<ILogReport>)Options.GetTypeInfo(typeof(ILogReport)));

	public JsonTypeInfo<IPrivateServersData> IPrivateServersData => _IPrivateServersData ?? (_IPrivateServersData = (JsonTypeInfo<IPrivateServersData>)Options.GetTypeInfo(typeof(IPrivateServersData)));

	public JsonTypeInfo<ITDConfig> ITDConfig => _ITDConfig ?? (_ITDConfig = (JsonTypeInfo<ITDConfig>)Options.GetTypeInfo(typeof(ITDConfig)));

	public JsonTypeInfo<IUdpProbe> IUdpProbe => _IUdpProbe ?? (_IUdpProbe = (JsonTypeInfo<IUdpProbe>)Options.GetTypeInfo(typeof(IUdpProbe)));

	public JsonTypeInfo<IUdpRegion> IUdpRegion => _IUdpRegion ?? (_IUdpRegion = (JsonTypeInfo<IUdpRegion>)Options.GetTypeInfo(typeof(IUdpRegion)));

	public JsonTypeInfo<IUpdateUrl> IUpdateUrl => _IUpdateUrl ?? (_IUpdateUrl = (JsonTypeInfo<IUpdateUrl>)Options.GetTypeInfo(typeof(IUpdateUrl)));

	public JsonTypeInfo<VulkanSettingConfig> VulkanSettingConfig => _VulkanSettingConfig ?? (_VulkanSettingConfig = (JsonTypeInfo<VulkanSettingConfig>)Options.GetTypeInfo(typeof(VulkanSettingConfig)));

	public JsonTypeInfo<PatchManifest> PatchManifest => _PatchManifest ?? (_PatchManifest = (JsonTypeInfo<PatchManifest>)Options.GetTypeInfo(typeof(PatchManifest)));

	public JsonTypeInfo<PatchManifestJson> PatchManifestJson => _PatchManifestJson ?? (_PatchManifestJson = (JsonTypeInfo<PatchManifestJson>)Options.GetTypeInfo(typeof(PatchManifestJson)));

	public JsonTypeInfo<RemotePakMapConfig> RemotePakMapConfig => _RemotePakMapConfig ?? (_RemotePakMapConfig = (JsonTypeInfo<RemotePakMapConfig>)Options.GetTypeInfo(typeof(RemotePakMapConfig)));

	public JsonTypeInfo<RemoteVideoConfig> RemoteVideoConfig => _RemoteVideoConfig ?? (_RemoteVideoConfig = (JsonTypeInfo<RemoteVideoConfig>)Options.GetTypeInfo(typeof(RemoteVideoConfig)));

	public JsonTypeInfo<RemoteVideoConfigUpdateTime> RemoteVideoConfigUpdateTime => _RemoteVideoConfigUpdateTime ?? (_RemoteVideoConfigUpdateTime = (JsonTypeInfo<RemoteVideoConfigUpdateTime>)Options.GetTypeInfo(typeof(RemoteVideoConfigUpdateTime)));

	public JsonTypeInfo<VideoItem> VideoItem => _VideoItem ?? (_VideoItem = (JsonTypeInfo<VideoItem>)Options.GetTypeInfo(typeof(VideoItem)));

	public JsonTypeInfo<GameWindowStateData> GameWindowStateData => _GameWindowStateData ?? (_GameWindowStateData = (JsonTypeInfo<GameWindowStateData>)Options.GetTypeInfo(typeof(GameWindowStateData)));

	public JsonTypeInfo<SdkCheckVersionEnd> SdkCheckVersionEnd => _SdkCheckVersionEnd ?? (_SdkCheckVersionEnd = (JsonTypeInfo<SdkCheckVersionEnd>)Options.GetTypeInfo(typeof(SdkCheckVersionEnd)));

	public JsonTypeInfo<SdkCheckVersionFail> SdkCheckVersionFail => _SdkCheckVersionFail ?? (_SdkCheckVersionFail = (JsonTypeInfo<SdkCheckVersionFail>)Options.GetTypeInfo(typeof(SdkCheckVersionFail)));

	public JsonTypeInfo<SdkCheckVersionStart> SdkCheckVersionStart => _SdkCheckVersionStart ?? (_SdkCheckVersionStart = (JsonTypeInfo<SdkCheckVersionStart>)Options.GetTypeInfo(typeof(SdkCheckVersionStart)));

	public JsonTypeInfo<SdkLogoReportData> SdkLogoReportData => _SdkLogoReportData ?? (_SdkLogoReportData = (JsonTypeInfo<SdkLogoReportData>)Options.GetTypeInfo(typeof(SdkLogoReportData)));

	public JsonTypeInfo<SdkReportData> SdkReportData => _SdkReportData ?? (_SdkReportData = (JsonTypeInfo<SdkReportData>)Options.GetTypeInfo(typeof(SdkReportData)));

	public JsonTypeInfo<SdkResourceDownloadEnd> SdkResourceDownloadEnd => _SdkResourceDownloadEnd ?? (_SdkResourceDownloadEnd = (JsonTypeInfo<SdkResourceDownloadEnd>)Options.GetTypeInfo(typeof(SdkResourceDownloadEnd)));

	public JsonTypeInfo<SdkResourceDownloadFail> SdkResourceDownloadFail => _SdkResourceDownloadFail ?? (_SdkResourceDownloadFail = (JsonTypeInfo<SdkResourceDownloadFail>)Options.GetTypeInfo(typeof(SdkResourceDownloadFail)));

	public JsonTypeInfo<SdkResourceDownloadStart> SdkResourceDownloadStart => _SdkResourceDownloadStart ?? (_SdkResourceDownloadStart = (JsonTypeInfo<SdkResourceDownloadStart>)Options.GetTypeInfo(typeof(SdkResourceDownloadStart)));

	public JsonTypeInfo<UserInfo> UserInfo => _UserInfo ?? (_UserInfo = (JsonTypeInfo<UserInfo>)Options.GetTypeInfo(typeof(UserInfo)));

	public JsonTypeInfo<HotPatchLog> HotPatchLog => _HotPatchLog ?? (_HotPatchLog = (JsonTypeInfo<HotPatchLog>)Options.GetTypeInfo(typeof(HotPatchLog)));

	public JsonTypeInfo<HotPatchLogData> HotPatchLogData => _HotPatchLogData ?? (_HotPatchLogData = (JsonTypeInfo<HotPatchLogData>)Options.GetTypeInfo(typeof(HotPatchLogData)));

	public JsonTypeInfo<HotPatchLoginReport> HotPatchLoginReport => _HotPatchLoginReport ?? (_HotPatchLoginReport = (JsonTypeInfo<HotPatchLoginReport>)Options.GetTypeInfo(typeof(HotPatchLoginReport)));

	public JsonTypeInfo<HotPatchLogResult> HotPatchLogResult => _HotPatchLogResult ?? (_HotPatchLogResult = (JsonTypeInfo<HotPatchLogResult>)Options.GetTypeInfo(typeof(HotPatchLogResult)));

	public JsonTypeInfo<InitialMobileResCleanUpViewStateLog> InitialMobileResCleanUpViewStateLog => _InitialMobileResCleanUpViewStateLog ?? (_InitialMobileResCleanUpViewStateLog = (JsonTypeInfo<InitialMobileResCleanUpViewStateLog>)Options.GetTypeInfo(typeof(InitialMobileResCleanUpViewStateLog)));

	public JsonTypeInfo<InitialResDownloadStateLog> InitialResDownloadStateLog => _InitialResDownloadStateLog ?? (_InitialResDownloadStateLog = (JsonTypeInfo<InitialResDownloadStateLog>)Options.GetTypeInfo(typeof(InitialResDownloadStateLog)));

	public JsonTypeInfo<LauncherNetworkDetectionBaseLog> LauncherNetworkDetectionBaseLog => _LauncherNetworkDetectionBaseLog ?? (_LauncherNetworkDetectionBaseLog = (JsonTypeInfo<LauncherNetworkDetectionBaseLog>)Options.GetTypeInfo(typeof(LauncherNetworkDetectionBaseLog)));

	public JsonTypeInfo<LauncherNetworkDetectionProgressLog> LauncherNetworkDetectionProgressLog => _LauncherNetworkDetectionProgressLog ?? (_LauncherNetworkDetectionProgressLog = (JsonTypeInfo<LauncherNetworkDetectionProgressLog>)Options.GetTypeInfo(typeof(LauncherNetworkDetectionProgressLog)));

	public JsonTypeInfo<LauncherNetworkDetectionResultLog> LauncherNetworkDetectionResultLog => _LauncherNetworkDetectionResultLog ?? (_LauncherNetworkDetectionResultLog = (JsonTypeInfo<LauncherNetworkDetectionResultLog>)Options.GetTypeInfo(typeof(LauncherNetworkDetectionResultLog)));

	public JsonTypeInfo<LauncherVersionFirstDownloadTypeLog> LauncherVersionFirstDownloadTypeLog => _LauncherVersionFirstDownloadTypeLog ?? (_LauncherVersionFirstDownloadTypeLog = (JsonTypeInfo<LauncherVersionFirstDownloadTypeLog>)Options.GetTypeInfo(typeof(LauncherVersionFirstDownloadTypeLog)));

	public JsonTypeInfo<LoginLogEvent> LoginLogEvent => _LoginLogEvent ?? (_LoginLogEvent = (JsonTypeInfo<LoginLogEvent>)Options.GetTypeInfo(typeof(LoginLogEvent)));

	public JsonTypeInfo<LoginLogEventDefine> LoginLogEventDefine => _LoginLogEventDefine ?? (_LoginLogEventDefine = (JsonTypeInfo<LoginLogEventDefine>)Options.GetTypeInfo(typeof(LoginLogEventDefine)));

	public JsonTypeInfo<LoginProcessLink> LoginProcessLink => _LoginProcessLink ?? (_LoginProcessLink = (JsonTypeInfo<LoginProcessLink>)Options.GetTypeInfo(typeof(LoginProcessLink)));

	public JsonTypeInfo<ILocalSendedSave> ILocalSendedSave => _ILocalSendedSave ?? (_ILocalSendedSave = (JsonTypeInfo<ILocalSendedSave>)Options.GetTypeInfo(typeof(ILocalSendedSave)));

	public JsonTypeInfo<MobileResCleanUpFinishStateLog> MobileResCleanUpFinishStateLog => _MobileResCleanUpFinishStateLog ?? (_MobileResCleanUpFinishStateLog = (JsonTypeInfo<MobileResCleanUpFinishStateLog>)Options.GetTypeInfo(typeof(MobileResCleanUpFinishStateLog)));

	public JsonTypeInfo<MobileResCleanUpStateLog> MobileResCleanUpStateLog => _MobileResCleanUpStateLog ?? (_MobileResCleanUpStateLog = (JsonTypeInfo<MobileResCleanUpStateLog>)Options.GetTypeInfo(typeof(MobileResCleanUpStateLog)));

	public JsonTypeInfo<MobileResCleanUpStateLogContentData> MobileResCleanUpStateLogContentData => _MobileResCleanUpStateLogContentData ?? (_MobileResCleanUpStateLogContentData = (JsonTypeInfo<MobileResCleanUpStateLogContentData>)Options.GetTypeInfo(typeof(MobileResCleanUpStateLogContentData)));

	public JsonTypeInfo<INetworkDetectionConfig> INetworkDetectionConfig => _INetworkDetectionConfig ?? (_INetworkDetectionConfig = (JsonTypeInfo<INetworkDetectionConfig>)Options.GetTypeInfo(typeof(INetworkDetectionConfig)));

	public JsonTypeInfo<BilibiliParam> BilibiliParam => _BilibiliParam ?? (_BilibiliParam = (JsonTypeInfo<BilibiliParam>)Options.GetTypeInfo(typeof(BilibiliParam)));

	public JsonTypeInfo<ClientSwitch> ClientSwitch => _ClientSwitch ?? (_ClientSwitch = (JsonTypeInfo<ClientSwitch>)Options.GetTypeInfo(typeof(ClientSwitch)));

	public JsonTypeInfo<ClientUrl> ClientUrl => _ClientUrl ?? (_ClientUrl = (JsonTypeInfo<ClientUrl>)Options.GetTypeInfo(typeof(ClientUrl)));

	public JsonTypeInfo<CsLinkEntry> CsLinkEntry => _CsLinkEntry ?? (_CsLinkEntry = (JsonTypeInfo<CsLinkEntry>)Options.GetTypeInfo(typeof(CsLinkEntry)));

	public JsonTypeInfo<DouyinParam> DouyinParam => _DouyinParam ?? (_DouyinParam = (JsonTypeInfo<DouyinParam>)Options.GetTypeInfo(typeof(DouyinParam)));

	public JsonTypeInfo<IBlockData> IBlockData => _IBlockData ?? (_IBlockData = (JsonTypeInfo<IBlockData>)Options.GetTypeInfo(typeof(IBlockData)));

	public JsonTypeInfo<IBlockDataContent> IBlockDataContent => _IBlockDataContent ?? (_IBlockDataContent = (JsonTypeInfo<IBlockDataContent>)Options.GetTypeInfo(typeof(IBlockDataContent)));

	public JsonTypeInfo<IBlockResponseData> IBlockResponseData => _IBlockResponseData ?? (_IBlockResponseData = (JsonTypeInfo<IBlockResponseData>)Options.GetTypeInfo(typeof(IBlockResponseData)));

	public JsonTypeInfo<ICheckoutProductResponse> ICheckoutProductResponse => _ICheckoutProductResponse ?? (_ICheckoutProductResponse = (JsonTypeInfo<ICheckoutProductResponse>)Options.GetTypeInfo(typeof(ICheckoutProductResponse)));

	public JsonTypeInfo<IConfigJson> IConfigJson => _IConfigJson ?? (_IConfigJson = (JsonTypeInfo<IConfigJson>)Options.GetTypeInfo(typeof(IConfigJson)));

	public JsonTypeInfo<IConnectResponse> IConnectResponse => _IConnectResponse ?? (_IConnectResponse = (JsonTypeInfo<IConnectResponse>)Options.GetTypeInfo(typeof(IConnectResponse)));

	public JsonTypeInfo<IConnectResponseData> IConnectResponseData => _IConnectResponseData ?? (_IConnectResponseData = (JsonTypeInfo<IConnectResponseData>)Options.GetTypeInfo(typeof(IConnectResponseData)));

	public JsonTypeInfo<IGetAccessTokenResponse> IGetAccessTokenResponse => _IGetAccessTokenResponse ?? (_IGetAccessTokenResponse = (JsonTypeInfo<IGetAccessTokenResponse>)Options.GetTypeInfo(typeof(IGetAccessTokenResponse)));

	public JsonTypeInfo<IGetAccessTokenResponseData> IGetAccessTokenResponseData => _IGetAccessTokenResponseData ?? (_IGetAccessTokenResponseData = (JsonTypeInfo<IGetAccessTokenResponseData>)Options.GetTypeInfo(typeof(IGetAccessTokenResponseData)));

	public JsonTypeInfo<IIdTokenData> IIdTokenData => _IIdTokenData ?? (_IIdTokenData = (JsonTypeInfo<IIdTokenData>)Options.GetTypeInfo(typeof(IIdTokenData)));

	public JsonTypeInfo<ILoginResponse> ILoginResponse => _ILoginResponse ?? (_ILoginResponse = (JsonTypeInfo<ILoginResponse>)Options.GetTypeInfo(typeof(ILoginResponse)));

	public JsonTypeInfo<ILoginResponseData> ILoginResponseData => _ILoginResponseData ?? (_ILoginResponseData = (JsonTypeInfo<ILoginResponseData>)Options.GetTypeInfo(typeof(ILoginResponseData)));

	public JsonTypeInfo<IPlatformData> IPlatformData => _IPlatformData ?? (_IPlatformData = (JsonTypeInfo<IPlatformData>)Options.GetTypeInfo(typeof(IPlatformData)));

	public JsonTypeInfo<IPlatformReleaseData> IPlatformReleaseData => _IPlatformReleaseData ?? (_IPlatformReleaseData = (JsonTypeInfo<IPlatformReleaseData>)Options.GetTypeInfo(typeof(IPlatformReleaseData)));

	public JsonTypeInfo<IQueryGoodsResponse> IQueryGoodsResponse => _IQueryGoodsResponse ?? (_IQueryGoodsResponse = (JsonTypeInfo<IQueryGoodsResponse>)Options.GetTypeInfo(typeof(IQueryGoodsResponse)));

	public JsonTypeInfo<IQueryGoodsResponseData> IQueryGoodsResponseData => _IQueryGoodsResponseData ?? (_IQueryGoodsResponseData = (JsonTypeInfo<IQueryGoodsResponseData>)Options.GetTypeInfo(typeof(IQueryGoodsResponseData)));

	public JsonTypeInfo<IRenewAccessTokenResponse> IRenewAccessTokenResponse => _IRenewAccessTokenResponse ?? (_IRenewAccessTokenResponse = (JsonTypeInfo<IRenewAccessTokenResponse>)Options.GetTypeInfo(typeof(IRenewAccessTokenResponse)));

	public JsonTypeInfo<IRenewAccessTokenResponseData> IRenewAccessTokenResponseData => _IRenewAccessTokenResponseData ?? (_IRenewAccessTokenResponseData = (JsonTypeInfo<IRenewAccessTokenResponseData>)Options.GetTypeInfo(typeof(IRenewAccessTokenResponseData)));

	public JsonTypeInfo<IReportResponse> IReportResponse => _IReportResponse ?? (_IReportResponse = (JsonTypeInfo<IReportResponse>)Options.GetTypeInfo(typeof(IReportResponse)));

	public JsonTypeInfo<ISdkRequestEmailCodeResponse> ISdkRequestEmailCodeResponse => _ISdkRequestEmailCodeResponse ?? (_ISdkRequestEmailCodeResponse = (JsonTypeInfo<ISdkRequestEmailCodeResponse>)Options.GetTypeInfo(typeof(ISdkRequestEmailCodeResponse)));

	public JsonTypeInfo<KujiequParam> KujiequParam => _KujiequParam ?? (_KujiequParam = (JsonTypeInfo<KujiequParam>)Options.GetTypeInfo(typeof(KujiequParam)));

	public JsonTypeInfo<LoginElement> LoginElement => _LoginElement ?? (_LoginElement = (JsonTypeInfo<LoginElement>)Options.GetTypeInfo(typeof(LoginElement)));

	public JsonTypeInfo<QQParam> QQParam => _QQParam ?? (_QQParam = (JsonTypeInfo<QQParam>)Options.GetTypeInfo(typeof(QQParam)));

	public JsonTypeInfo<SdkPlatformConfig> SdkPlatformConfig => _SdkPlatformConfig ?? (_SdkPlatformConfig = (JsonTypeInfo<SdkPlatformConfig>)Options.GetTypeInfo(typeof(SdkPlatformConfig)));

	public JsonTypeInfo<ShareSDKParam> ShareSDKParam => _ShareSDKParam ?? (_ShareSDKParam = (JsonTypeInfo<ShareSDKParam>)Options.GetTypeInfo(typeof(ShareSDKParam)));

	public JsonTypeInfo<ThirdLogin> ThirdLogin => _ThirdLogin ?? (_ThirdLogin = (JsonTypeInfo<ThirdLogin>)Options.GetTypeInfo(typeof(ThirdLogin)));

	public JsonTypeInfo<ThirdShareParams> ThirdShareParams => _ThirdShareParams ?? (_ThirdShareParams = (JsonTypeInfo<ThirdShareParams>)Options.GetTypeInfo(typeof(ThirdShareParams)));

	public JsonTypeInfo<WeChatParam> WeChatParam => _WeChatParam ?? (_WeChatParam = (JsonTypeInfo<WeChatParam>)Options.GetTypeInfo(typeof(WeChatParam)));

	public JsonTypeInfo<WeiboParam> WeiboParam => _WeiboParam ?? (_WeiboParam = (JsonTypeInfo<WeiboParam>)Options.GetTypeInfo(typeof(WeiboParam)));

	public JsonTypeInfo<PreDownloadConfig> PreDownloadConfig => _PreDownloadConfig ?? (_PreDownloadConfig = (JsonTypeInfo<PreDownloadConfig>)Options.GetTypeInfo(typeof(PreDownloadConfig)));

	public JsonTypeInfo<RemoteConfig> RemoteConfig => _RemoteConfig ?? (_RemoteConfig = (JsonTypeInfo<RemoteConfig>)Options.GetTypeInfo(typeof(RemoteConfig)));

	public JsonTypeInfo<RemoteVersionConfig> RemoteVersionConfig => _RemoteVersionConfig ?? (_RemoteVersionConfig = (JsonTypeInfo<RemoteVersionConfig>)Options.GetTypeInfo(typeof(RemoteVersionConfig)));

	public JsonTypeInfo<ResDownloadDeviceStorageState> ResDownloadDeviceStorageState => _ResDownloadDeviceStorageState ?? (_ResDownloadDeviceStorageState = (JsonTypeInfo<ResDownloadDeviceStorageState>)Options.GetTypeInfo(typeof(ResDownloadDeviceStorageState)));

	public JsonTypeInfo<SdkGameLoadComplete> SdkGameLoadComplete => _SdkGameLoadComplete ?? (_SdkGameLoadComplete = (JsonTypeInfo<SdkGameLoadComplete>)Options.GetTypeInfo(typeof(SdkGameLoadComplete)));

	public JsonTypeInfo<LoginPlayerInfo> LoginPlayerInfo => _LoginPlayerInfo ?? (_LoginPlayerInfo = (JsonTypeInfo<LoginPlayerInfo>)Options.GetTypeInfo(typeof(LoginPlayerInfo)));

	public JsonTypeInfo<UserRegionInfo> UserRegionInfo => _UserRegionInfo ?? (_UserRegionInfo = (JsonTypeInfo<UserRegionInfo>)Options.GetTypeInfo(typeof(UserRegionInfo)));

	public JsonTypeInfo<StorageAlertLog> StorageAlertLog => _StorageAlertLog ?? (_StorageAlertLog = (JsonTypeInfo<StorageAlertLog>)Options.GetTypeInfo(typeof(StorageAlertLog)));

	public JsonTypeInfo<HttpSubPackageResult> HttpSubPackageResult => _HttpSubPackageResult ?? (_HttpSubPackageResult = (JsonTypeInfo<HttpSubPackageResult>)Options.GetTypeInfo(typeof(HttpSubPackageResult)));

	public JsonTypeInfo<ResourcePackagePositionData> ResourcePackagePositionData => _ResourcePackagePositionData ?? (_ResourcePackagePositionData = (JsonTypeInfo<ResourcePackagePositionData>)Options.GetTypeInfo(typeof(ResourcePackagePositionData)));

	public JsonTypeInfo<PakListConfig> PakListConfig => _PakListConfig ?? (_PakListConfig = (JsonTypeInfo<PakListConfig>)Options.GetTypeInfo(typeof(PakListConfig)));

	public JsonTypeInfo<VersionItem> VersionItem => _VersionItem ?? (_VersionItem = (JsonTypeInfo<VersionItem>)Options.GetTypeInfo(typeof(VersionItem)));

	public JsonTypeInfo<HttpResult> HttpResult => _HttpResult ?? (_HttpResult = (JsonTypeInfo<HttpResult>)Options.GetTypeInfo(typeof(HttpResult)));

	public JsonTypeInfo<LoginNoticeEx> LoginNoticeEx => _LoginNoticeEx ?? (_LoginNoticeEx = (JsonTypeInfo<LoginNoticeEx>)Options.GetTypeInfo(typeof(LoginNoticeEx)));

	public JsonTypeInfo<Result> Result => _Result ?? (_Result = (JsonTypeInfo<Result>)Options.GetTypeInfo(typeof(Result)));

	public JsonTypeInfo<ResultData> ResultData => _ResultData ?? (_ResultData = (JsonTypeInfo<ResultData>)Options.GetTypeInfo(typeof(ResultData)));

	public JsonTypeInfo<Dictionary<int, double>> DictionaryInt32Double => _DictionaryInt32Double ?? (_DictionaryInt32Double = (JsonTypeInfo<Dictionary<int, double>>)Options.GetTypeInfo(typeof(Dictionary<int, double>)));

	public JsonTypeInfo<Dictionary<string, double>> DictionaryStringDouble => _DictionaryStringDouble ?? (_DictionaryStringDouble = (JsonTypeInfo<Dictionary<string, double>>)Options.GetTypeInfo(typeof(Dictionary<string, double>)));

	public JsonTypeInfo<Dictionary<string, IUdpRegion>> DictionaryStringIUdpRegion => _DictionaryStringIUdpRegion ?? (_DictionaryStringIUdpRegion = (JsonTypeInfo<Dictionary<string, IUdpRegion>>)Options.GetTypeInfo(typeof(Dictionary<string, IUdpRegion>)));

	public JsonTypeInfo<Dictionary<string, VulkanSettingConfig>> DictionaryStringVulkanSettingConfig => _DictionaryStringVulkanSettingConfig ?? (_DictionaryStringVulkanSettingConfig = (JsonTypeInfo<Dictionary<string, VulkanSettingConfig>>)Options.GetTypeInfo(typeof(Dictionary<string, VulkanSettingConfig>)));

	public JsonTypeInfo<Dictionary<string, PatchManifestJson>> DictionaryStringPatchManifestJson => _DictionaryStringPatchManifestJson ?? (_DictionaryStringPatchManifestJson = (JsonTypeInfo<Dictionary<string, PatchManifestJson>>)Options.GetTypeInfo(typeof(Dictionary<string, PatchManifestJson>)));

	public JsonTypeInfo<Dictionary<string, VideoItem>> DictionaryStringVideoItem => _DictionaryStringVideoItem ?? (_DictionaryStringVideoItem = (JsonTypeInfo<Dictionary<string, VideoItem>>)Options.GetTypeInfo(typeof(Dictionary<string, VideoItem>)));

	public JsonTypeInfo<Dictionary<string, CsLinkEntry>> DictionaryStringCsLinkEntry => _DictionaryStringCsLinkEntry ?? (_DictionaryStringCsLinkEntry = (JsonTypeInfo<Dictionary<string, CsLinkEntry>>)Options.GetTypeInfo(typeof(Dictionary<string, CsLinkEntry>)));

	public JsonTypeInfo<Dictionary<string, VersionItem>> DictionaryStringVersionItem => _DictionaryStringVersionItem ?? (_DictionaryStringVersionItem = (JsonTypeInfo<Dictionary<string, VersionItem>>)Options.GetTypeInfo(typeof(Dictionary<string, VersionItem>)));

	public JsonTypeInfo<Dictionary<string, object>> DictionaryStringObject => _DictionaryStringObject ?? (_DictionaryStringObject = (JsonTypeInfo<Dictionary<string, object>>)Options.GetTypeInfo(typeof(Dictionary<string, object>)));

	public JsonTypeInfo<Dictionary<string, string>> DictionaryStringString => _DictionaryStringString ?? (_DictionaryStringString = (JsonTypeInfo<Dictionary<string, string>>)Options.GetTypeInfo(typeof(Dictionary<string, string>)));

	public JsonTypeInfo<List<NetHostInfo>> ListNetHostInfo => _ListNetHostInfo ?? (_ListNetHostInfo = (JsonTypeInfo<List<NetHostInfo>>)Options.GetTypeInfo(typeof(List<NetHostInfo>)));

	public JsonTypeInfo<List<ICdnScoreFormula>> ListICdnScoreFormula => _ListICdnScoreFormula ?? (_ListICdnScoreFormula = (JsonTypeInfo<List<ICdnScoreFormula>>)Options.GetTypeInfo(typeof(List<ICdnScoreFormula>)));

	public JsonTypeInfo<List<ICdnScoreStep>> ListICdnScoreStep => _ListICdnScoreStep ?? (_ListICdnScoreStep = (JsonTypeInfo<List<ICdnScoreStep>>)Options.GetTypeInfo(typeof(List<ICdnScoreStep>)));

	public JsonTypeInfo<List<ICdnUrlData>> ListICdnUrlData => _ListICdnUrlData ?? (_ListICdnUrlData = (JsonTypeInfo<List<ICdnUrlData>>)Options.GetTypeInfo(typeof(List<ICdnUrlData>)));

	public JsonTypeInfo<List<IGrayBoxItemConfig>> ListIGrayBoxItemConfig => _ListIGrayBoxItemConfig ?? (_ListIGrayBoxItemConfig = (JsonTypeInfo<List<IGrayBoxItemConfig>>)Options.GetTypeInfo(typeof(List<IGrayBoxItemConfig>)));

	public JsonTypeInfo<List<ILoginServersData>> ListILoginServersData => _ListILoginServersData ?? (_ListILoginServersData = (JsonTypeInfo<List<ILoginServersData>>)Options.GetTypeInfo(typeof(List<ILoginServersData>)));

	public JsonTypeInfo<List<IUdpProbe>> ListIUdpProbe => _ListIUdpProbe ?? (_ListIUdpProbe = (JsonTypeInfo<List<IUdpProbe>>)Options.GetTypeInfo(typeof(List<IUdpProbe>)));

	public JsonTypeInfo<List<MobileResCleanUpStateLogContentData>> ListMobileResCleanUpStateLogContentData => _ListMobileResCleanUpStateLogContentData ?? (_ListMobileResCleanUpStateLogContentData = (JsonTypeInfo<List<MobileResCleanUpStateLogContentData>>)Options.GetTypeInfo(typeof(List<MobileResCleanUpStateLogContentData>)));

	public JsonTypeInfo<List<IBlockDataContent>> ListIBlockDataContent => _ListIBlockDataContent ?? (_ListIBlockDataContent = (JsonTypeInfo<List<IBlockDataContent>>)Options.GetTypeInfo(typeof(List<IBlockDataContent>)));

	public JsonTypeInfo<List<IQueryGoodsResponseData>> ListIQueryGoodsResponseData => _ListIQueryGoodsResponseData ?? (_ListIQueryGoodsResponseData = (JsonTypeInfo<List<IQueryGoodsResponseData>>)Options.GetTypeInfo(typeof(List<IQueryGoodsResponseData>)));

	public JsonTypeInfo<List<UserRegionInfo>> ListUserRegionInfo => _ListUserRegionInfo ?? (_ListUserRegionInfo = (JsonTypeInfo<List<UserRegionInfo>>)Options.GetTypeInfo(typeof(List<UserRegionInfo>)));

	public JsonTypeInfo<List<ResourcePackagePositionData>> ListResourcePackagePositionData => _ListResourcePackagePositionData ?? (_ListResourcePackagePositionData = (JsonTypeInfo<List<ResourcePackagePositionData>>)Options.GetTypeInfo(typeof(List<ResourcePackagePositionData>)));

	public JsonTypeInfo<List<VersionItem>> ListVersionItem => _ListVersionItem ?? (_ListVersionItem = (JsonTypeInfo<List<VersionItem>>)Options.GetTypeInfo(typeof(List<VersionItem>)));

	public JsonTypeInfo<List<int>> ListInt32 => _ListInt32 ?? (_ListInt32 = (JsonTypeInfo<List<int>>)Options.GetTypeInfo(typeof(List<int>)));

	public JsonTypeInfo<List<string>> ListString => _ListString ?? (_ListString = (JsonTypeInfo<List<string>>)Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<List<uint>> ListUInt32 => _ListUInt32 ?? (_ListUInt32 = (JsonTypeInfo<List<uint>>)Options.GetTypeInfo(typeof(List<uint>)));

	public JsonTypeInfo<JsonElement> JsonElement => _JsonElement ?? (_JsonElement = (JsonTypeInfo<JsonElement>)Options.GetTypeInfo(typeof(JsonElement)));

	public JsonTypeInfo<JsonElement?> NullableJsonElement => _NullableJsonElement ?? (_NullableJsonElement = (JsonTypeInfo<JsonElement?>)Options.GetTypeInfo(typeof(JsonElement?)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public JsonTypeInfo<int[]> Int32Array => _Int32Array ?? (_Int32Array = (JsonTypeInfo<int[]>)Options.GetTypeInfo(typeof(int[])));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<long?> NullableInt64 => _NullableInt64 ?? (_NullableInt64 = (JsonTypeInfo<long?>)Options.GetTypeInfo(typeof(long?)));

	public JsonTypeInfo<object> Object => _Object ?? (_Object = (JsonTypeInfo<object>)Options.GetTypeInfo(typeof(object)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<string[]> StringArray => _StringArray ?? (_StringArray = (JsonTypeInfo<string[]>)Options.GetTypeInfo(typeof(string[])));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)Options.GetTypeInfo(typeof(uint)));

	public static LauncherJsonSourceGenContext Default { get; } = new LauncherJsonSourceGenContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(options, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float?> Create_NullableSingle(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<float>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<GatewayLatencyConfigVo> Create_GatewayLatencyConfigVo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GatewayLatencyConfigVo> jsonTypeInfo))
		{
			JsonObjectInfoValues<GatewayLatencyConfigVo> objectInfo = new JsonObjectInfoValues<GatewayLatencyConfigVo>
			{
				ObjectCreator = () => new GatewayLatencyConfigVo(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GatewayLatencyConfigVoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GatewayLatencyConfigVo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GatewayLatencyConfigVoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GatewayLatencyConfigVo),
			Converter = null,
			Getter = (object obj) => ((GatewayLatencyConfigVo)obj).enabled,
			Setter = (object obj, bool value) =>
			{
				((GatewayLatencyConfigVo)obj).enabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "enabled",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GatewayLatencyConfigVo).GetField("enabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GatewayLatencyConfigVo),
			Converter = null,
			Getter = (object obj) => ((GatewayLatencyConfigVo)obj).count,
			Setter = (object obj, int value) =>
			{
				((GatewayLatencyConfigVo)obj).count = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GatewayLatencyConfigVo).GetField("count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GatewayLatencyConfigVo),
			Converter = null,
			Getter = (object obj) => ((GatewayLatencyConfigVo)obj).timeoutMs,
			Setter = (object obj, int value) =>
			{
				((GatewayLatencyConfigVo)obj).timeoutMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timeoutMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GatewayLatencyConfigVo).GetField("timeoutMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<NetHostInfo> Create_NetHostInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NetHostInfo> jsonTypeInfo))
		{
			JsonObjectInfoValues<NetHostInfo> objectInfo = new JsonObjectInfoValues<NetHostInfo>
			{
				ObjectCreator = () => new NetHostInfo(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => NetHostInfoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(NetHostInfo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NetHostInfoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetHostInfo),
			Converter = null,
			Getter = (object obj) => ((NetHostInfo)obj).host,
			Setter = (object obj, string? value) =>
			{
				((NetHostInfo)obj).host = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "host",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NetHostInfo).GetField("host", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetHostInfo),
			Converter = null,
			Getter = (object obj) => ((NetHostInfo)obj).port,
			Setter = (object obj, int value) =>
			{
				((NetHostInfo)obj).port = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "port",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(NetHostInfo).GetField("port", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<AppLinksLog> Create_AppLinksLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AppLinksLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<AppLinksLog> objectInfo = new JsonObjectInfoValues<AppLinksLog>
			{
				ObjectCreator = () => new AppLinksLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AppLinksLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(AppLinksLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AppLinksLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).s_step_id,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).s_step_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_step_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("s_step_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).s_deepvalue,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).s_deepvalue = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_deepvalue",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("s_deepvalue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).s_source,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).s_source = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_source",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("s_source", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).client_platform,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).client_platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("client_platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AppLinksLog),
			Converter = null,
			Getter = (object obj) => ((AppLinksLog)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((AppLinksLog)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AppLinksLog).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ClientFightConfigData> Create_ClientFightConfigData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ClientFightConfigData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ClientFightConfigData> objectInfo = new JsonObjectInfoValues<ClientFightConfigData>
			{
				ObjectCreator = () => new ClientFightConfigData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ClientFightConfigDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ClientFightConfigData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ClientFightConfigDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientFightConfigData),
			Converter = null,
			Getter = (object obj) => ((ClientFightConfigData)obj).clientMd5,
			Setter = (object obj, string? value) =>
			{
				((ClientFightConfigData)obj).clientMd5 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientMd5",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientFightConfigData).GetProperty("clientMd5", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<EntryJson> Create_EntryJson(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EntryJson> jsonTypeInfo))
		{
			JsonObjectInfoValues<EntryJson> objectInfo = new JsonObjectInfoValues<EntryJson>
			{
				ObjectCreator = () => new EntryJson(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => EntryJsonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(EntryJson).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] EntryJsonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[32];
		JsonPropertyInfoValues<List<ICdnUrlData>> propertyInfo = new JsonPropertyInfoValues<List<ICdnUrlData>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).CdnUrl,
			Setter = (object obj, List<ICdnUrlData>? value) =>
			{
				((EntryJson)obj).CdnUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CdnUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("CdnUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<float?> propertyInfo2 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).SpeedRatio,
			Setter = (object obj, float? value) =>
			{
				((EntryJson)obj).SpeedRatio = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SpeedRatio",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("SpeedRatio", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<float?> propertyInfo3 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).PriceRatio,
			Setter = (object obj, float? value) =>
			{
				((EntryJson)obj).PriceRatio = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PriceRatio",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("PriceRatio", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).NoticeUrl,
			Setter = (object obj, string? value) =>
			{
				((EntryJson)obj).NoticeUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NoticeUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("NoticeUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<List<ILoginServersData>> propertyInfo5 = new JsonPropertyInfoValues<List<ILoginServersData>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).LoginServers,
			Setter = (object obj, List<ILoginServersData>? value) =>
			{
				((EntryJson)obj).LoginServers = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LoginServers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("LoginServers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<IPrivateServersData> propertyInfo6 = new JsonPropertyInfoValues<IPrivateServersData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).PrivateServers,
			Setter = (object obj, IPrivateServersData? value) =>
			{
				((EntryJson)obj).PrivateServers = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PrivateServers",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("PrivateServers", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<bool?> propertyInfo7 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).GmOpen,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).GmOpen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GmOpen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("GmOpen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool?> propertyInfo8 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).RptOpen,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).RptOpen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RptOpen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("RptOpen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<bool?> propertyInfo9 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).EnablePatchRecovery,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).EnablePatchRecovery = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnablePatchRecovery",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("EnablePatchRecovery", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool?> propertyInfo10 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).AsyncCheck,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).AsyncCheck = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AsyncCheck",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("AsyncCheck", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<bool?> propertyInfo11 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).EnableShaderEarlyCompile,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).EnableShaderEarlyCompile = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EnableShaderEarlyCompile",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("EnableShaderEarlyCompile", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<bool?> propertyInfo12 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).NewHttpTimer,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).NewHttpTimer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NewHttpTimer",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("NewHttpTimer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<bool?> propertyInfo13 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).NewHttpApi,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).NewHttpApi = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NewHttpApi",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("NewHttpApi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).GARUrl,
			Setter = (object obj, string? value) =>
			{
				((EntryJson)obj).GARUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GARUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("GARUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<string[]> propertyInfo15 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).GARUrls,
			Setter = (object obj, string[]? value) =>
			{
				((EntryJson)obj).GARUrls = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GARUrls",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("GARUrls", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<ITDConfig> propertyInfo16 = new JsonPropertyInfoValues<ITDConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).TDCfg,
			Setter = (object obj, ITDConfig? value) =>
			{
				((EntryJson)obj).TDCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TDCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("TDCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<ITDConfig> propertyInfo17 = new JsonPropertyInfoValues<ITDConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).KDCfg,
			Setter = (object obj, ITDConfig? value) =>
			{
				((EntryJson)obj).KDCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KDCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("KDCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string[]> propertyInfo18 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).ServerTimeUrl,
			Setter = (object obj, string[]? value) =>
			{
				((EntryJson)obj).ServerTimeUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ServerTimeUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("ServerTimeUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		array[17].IsGetNullable = false;
		array[17].IsSetNullable = false;
		JsonPropertyInfoValues<ILogReport> propertyInfo19 = new JsonPropertyInfoValues<ILogReport>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).LogReport,
			Setter = (object obj, ILogReport? value) =>
			{
				((EntryJson)obj).LogReport = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LogReport",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("LogReport", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<IUpdateUrl> propertyInfo20 = new JsonPropertyInfoValues<IUpdateUrl>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).PackageUpdateUrl,
			Setter = (object obj, IUpdateUrl? value) =>
			{
				((EntryJson)obj).PackageUpdateUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PackageUpdateUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("PackageUpdateUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<IUpdateUrl> propertyInfo21 = new JsonPropertyInfoValues<IUpdateUrl>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).PackageUpdateDescUrl,
			Setter = (object obj, IUpdateUrl? value) =>
			{
				((EntryJson)obj).PackageUpdateDescUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PackageUpdateDescUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("PackageUpdateDescUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<IUpdateUrl> propertyInfo22 = new JsonPropertyInfoValues<IUpdateUrl>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).ParallelPackageDescUrl,
			Setter = (object obj, IUpdateUrl? value) =>
			{
				((EntryJson)obj).ParallelPackageDescUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ParallelPackageDescUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("ParallelPackageDescUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<bool?> propertyInfo23 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).IosAuditFirstDownloadTip,
			Setter = (object obj, bool? value) =>
			{
				((EntryJson)obj).IosAuditFirstDownloadTip = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IosAuditFirstDownloadTip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("IosAuditFirstDownloadTip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<string> propertyInfo24 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).MixUri,
			Setter = (object obj, string? value) =>
			{
				((EntryJson)obj).MixUri = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MixUri",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("MixUri", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<string> propertyInfo25 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).ResUri,
			Setter = (object obj, string? value) =>
			{
				((EntryJson)obj).ResUri = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResUri",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("ResUri", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<IGachaUrl> propertyInfo26 = new JsonPropertyInfoValues<IGachaUrl>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).GachaUrl,
			Setter = (object obj, IGachaUrl? value) =>
			{
				((EntryJson)obj).GachaUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GachaUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("GachaUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<IGrayBoxConfig> propertyInfo27 = new JsonPropertyInfoValues<IGrayBoxConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).GrayBox,
			Setter = (object obj, IGrayBoxConfig? value) =>
			{
				((EntryJson)obj).GrayBox = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GrayBox",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("GrayBox", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<Dictionary<string, VulkanSettingConfig>> propertyInfo28 = new JsonPropertyInfoValues<Dictionary<string, VulkanSettingConfig>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).VulkanSettings,
			Setter = (object obj, Dictionary<string, VulkanSettingConfig>? value) =>
			{
				((EntryJson)obj).VulkanSettings = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VulkanSettings",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("VulkanSettings", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<Dictionary<string, IUdpRegion>> propertyInfo29 = new JsonPropertyInfoValues<Dictionary<string, IUdpRegion>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).UdpDelay,
			Setter = (object obj, Dictionary<string, IUdpRegion>? value) =>
			{
				((EntryJson)obj).UdpDelay = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UdpDelay",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("UdpDelay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<IEvalConfig> propertyInfo30 = new JsonPropertyInfoValues<IEvalConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).CdnEvalCfg,
			Setter = (object obj, IEvalConfig? value) =>
			{
				((EntryJson)obj).CdnEvalCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CdnEvalCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("CdnEvalCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<ICdnScoreCfg> propertyInfo31 = new JsonPropertyInfoValues<ICdnScoreCfg>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).CdnScoreCfg,
			Setter = (object obj, ICdnScoreCfg? value) =>
			{
				((EntryJson)obj).CdnScoreCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CdnScoreCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("CdnScoreCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo32 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(EntryJson),
			Converter = null,
			Getter = (object obj) => ((EntryJson)obj).SDKEnvironment,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((EntryJson)obj).SDKEnvironment = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SDKEnvironment",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(EntryJson).GetField("SDKEnvironment", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		return array;
	}

	private JsonTypeInfo<ICdnScoreCfg> Create_ICdnScoreCfg(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ICdnScoreCfg> jsonTypeInfo))
		{
			JsonObjectInfoValues<ICdnScoreCfg> objectInfo = new JsonObjectInfoValues<ICdnScoreCfg>
			{
				ObjectCreator = () => new ICdnScoreCfg(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ICdnScoreCfgPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ICdnScoreCfg).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ICdnScoreCfgPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreCfg),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreCfg)obj).UsedCandidate,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreCfg)obj).UsedCandidate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UsedCandidate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreCfg).GetField("UsedCandidate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<List<ICdnScoreFormula>> propertyInfo2 = new JsonPropertyInfoValues<List<ICdnScoreFormula>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreCfg),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreCfg)obj).Candidates,
			Setter = (object obj, List<ICdnScoreFormula>? value) =>
			{
				((ICdnScoreCfg)obj).Candidates = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Candidates",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreCfg).GetField("Candidates", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ICdnScoreFormula> Create_ICdnScoreFormula(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ICdnScoreFormula> jsonTypeInfo))
		{
			JsonObjectInfoValues<ICdnScoreFormula> objectInfo = new JsonObjectInfoValues<ICdnScoreFormula>
			{
				ObjectCreator = () => new ICdnScoreFormula(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ICdnScoreFormulaPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ICdnScoreFormula).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ICdnScoreFormulaPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreFormula),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreFormula)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreFormula)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreFormula).GetField("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<List<ICdnScoreStep>> propertyInfo2 = new JsonPropertyInfoValues<List<ICdnScoreStep>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreFormula),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreFormula)obj).Steps,
			Setter = (object obj, List<ICdnScoreStep>? value) =>
			{
				((ICdnScoreFormula)obj).Steps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Steps",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreFormula).GetField("Steps", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreFormula),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreFormula)obj).Output,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreFormula)obj).Output = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Output",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreFormula).GetField("Output", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreFormula),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreFormula)obj).Order,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreFormula)obj).Order = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Order",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreFormula).GetField("Order", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreFormula),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreFormula)obj).Note,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreFormula)obj).Note = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Note",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreFormula).GetField("Note", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private JsonTypeInfo<ICdnScoreStep> Create_ICdnScoreStep(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ICdnScoreStep> jsonTypeInfo))
		{
			JsonObjectInfoValues<ICdnScoreStep> objectInfo = new JsonObjectInfoValues<ICdnScoreStep>
			{
				ObjectCreator = () => new ICdnScoreStep(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ICdnScoreStepPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ICdnScoreStep).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ICdnScoreStepPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreStep),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreStep)obj).Let,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreStep)obj).Let = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Let",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreStep).GetField("Let", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreStep),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreStep)obj).Op,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreStep)obj).Op = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Op",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreStep).GetField("Op", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<JsonElement> propertyInfo3 = new JsonPropertyInfoValues<JsonElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreStep),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreStep)obj).A,
			Setter = (object obj, JsonElement value) =>
			{
				((ICdnScoreStep)obj).A = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "A",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreStep).GetField("A", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<JsonElement?> propertyInfo4 = new JsonPropertyInfoValues<JsonElement?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreStep),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreStep)obj).B,
			Setter = (object obj, JsonElement? value) =>
			{
				((ICdnScoreStep)obj).B = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "B",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreStep).GetField("B", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnScoreStep),
			Converter = null,
			Getter = (object obj) => ((ICdnScoreStep)obj).Note,
			Setter = (object obj, string? value) =>
			{
				((ICdnScoreStep)obj).Note = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Note",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnScoreStep).GetField("Note", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private JsonTypeInfo<ICdnUrlData> Create_ICdnUrlData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ICdnUrlData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ICdnUrlData> objectInfo = new JsonObjectInfoValues<ICdnUrlData>
			{
				ObjectCreator = () => new ICdnUrlData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ICdnUrlDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ICdnUrlData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ICdnUrlDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnUrlData),
			Converter = null,
			Getter = (object obj) => ((ICdnUrlData)obj).url,
			Setter = (object obj, string? value) =>
			{
				((ICdnUrlData)obj).url = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "url",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnUrlData).GetField("url", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICdnUrlData),
			Converter = null,
			Getter = (object obj) => ((ICdnUrlData)obj).weight,
			Setter = (object obj, string? value) =>
			{
				((ICdnUrlData)obj).weight = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "weight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICdnUrlData).GetField("weight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IEvalConfig> Create_IEvalConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IEvalConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<IEvalConfig> objectInfo = new JsonObjectInfoValues<IEvalConfig>
			{
				ObjectCreator = () => new IEvalConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IEvalConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IEvalConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IEvalConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<IEvalNetworkConfig> propertyInfo = new JsonPropertyInfoValues<IEvalNetworkConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IEvalConfig),
			Converter = null,
			Getter = (object obj) => ((IEvalConfig)obj).Cellular,
			Setter = (object obj, IEvalNetworkConfig? value) =>
			{
				((IEvalConfig)obj).Cellular = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cellular",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IEvalConfig).GetField("Cellular", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<IEvalNetworkConfig> propertyInfo2 = new JsonPropertyInfoValues<IEvalNetworkConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IEvalConfig),
			Converter = null,
			Getter = (object obj) => ((IEvalConfig)obj).Broadband,
			Setter = (object obj, IEvalNetworkConfig? value) =>
			{
				((IEvalConfig)obj).Broadband = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Broadband",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IEvalConfig).GetField("Broadband", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<IEvalNetworkConfig> Create_IEvalNetworkConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IEvalNetworkConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<IEvalNetworkConfig> objectInfo = new JsonObjectInfoValues<IEvalNetworkConfig>
			{
				ObjectCreator = () => new IEvalNetworkConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IEvalNetworkConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IEvalNetworkConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IEvalNetworkConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<bool?> propertyInfo = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IEvalNetworkConfig),
			Converter = null,
			Getter = (object obj) => ((IEvalNetworkConfig)obj).Shuffle,
			Setter = (object obj, bool? value) =>
			{
				((IEvalNetworkConfig)obj).Shuffle = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shuffle",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IEvalNetworkConfig).GetField("Shuffle", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<float?> propertyInfo2 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IEvalNetworkConfig),
			Converter = null,
			Getter = (object obj) => ((IEvalNetworkConfig)obj).EvalTime,
			Setter = (object obj, float? value) =>
			{
				((IEvalNetworkConfig)obj).EvalTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EvalTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IEvalNetworkConfig).GetField("EvalTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<float?> propertyInfo3 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IEvalNetworkConfig),
			Converter = null,
			Getter = (object obj) => ((IEvalNetworkConfig)obj).SkipSize,
			Setter = (object obj, float? value) =>
			{
				((IEvalNetworkConfig)obj).SkipSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkipSize",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IEvalNetworkConfig).GetField("SkipSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<IGachaUrl> Create_IGachaUrl(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IGachaUrl> jsonTypeInfo))
		{
			JsonObjectInfoValues<IGachaUrl> objectInfo = new JsonObjectInfoValues<IGachaUrl>
			{
				ObjectCreator = () => new IGachaUrl(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IGachaUrlPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IGachaUrl).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IGachaUrlPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGachaUrl),
			Converter = null,
			Getter = (object obj) => ((IGachaUrl)obj).GachaRecord,
			Setter = (object obj, string? value) =>
			{
				((IGachaUrl)obj).GachaRecord = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GachaRecord",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGachaUrl).GetField("GachaRecord", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IGrayBoxConfig> Create_IGrayBoxConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IGrayBoxConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<IGrayBoxConfig> objectInfo = new JsonObjectInfoValues<IGrayBoxConfig>
			{
				ObjectCreator = () => new IGrayBoxConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IGrayBoxConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IGrayBoxConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IGrayBoxConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<IGrayBoxItemConfig>> propertyInfo = new JsonPropertyInfoValues<List<IGrayBoxItemConfig>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxConfig)obj).Items,
			Setter = (object obj, List<IGrayBoxItemConfig>? value) =>
			{
				((IGrayBoxConfig)obj).Items = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Items",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxConfig).GetField("Items", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IGrayBoxItemConfig> Create_IGrayBoxItemConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IGrayBoxItemConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<IGrayBoxItemConfig> objectInfo = new JsonObjectInfoValues<IGrayBoxItemConfig>
			{
				ObjectCreator = () => new IGrayBoxItemConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IGrayBoxItemConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IGrayBoxItemConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxItemConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxItemConfig)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((IGrayBoxItemConfig)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetField("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxItemConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxItemConfig)obj).Divisor,
			Setter = (object obj, int? value) =>
			{
				((IGrayBoxItemConfig)obj).Divisor = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "Divisor",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetField("Divisor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int?> propertyInfo3 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxItemConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxItemConfig)obj).Left,
			Setter = (object obj, int? value) =>
			{
				((IGrayBoxItemConfig)obj).Left = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "Left",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetField("Left", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int?> propertyInfo4 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxItemConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxItemConfig)obj).Right,
			Setter = (object obj, int? value) =>
			{
				((IGrayBoxItemConfig)obj).Right = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "Right",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetField("Right", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<List<int>> propertyInfo5 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGrayBoxItemConfig),
			Converter = null,
			Getter = (object obj) => ((IGrayBoxItemConfig)obj).Ids,
			Setter = (object obj, List<int>? value) =>
			{
				((IGrayBoxItemConfig)obj).Ids = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "Ids",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGrayBoxItemConfig).GetField("Ids", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ILoginServersData> Create_ILoginServersData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ILoginServersData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ILoginServersData> objectInfo = new JsonObjectInfoValues<ILoginServersData>
			{
				ObjectCreator = () => new ILoginServersData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ILoginServersDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ILoginServersData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ILoginServersDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).name,
			Setter = (object obj, string? value) =>
			{
				((ILoginServersData)obj).name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).ip,
			Setter = (object obj, string? value) =>
			{
				((ILoginServersData)obj).ip = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("ip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).id,
			Setter = (object obj, string? value) =>
			{
				((ILoginServersData)obj).id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).Region,
			Setter = (object obj, string? value) =>
			{
				((ILoginServersData)obj).Region = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Region",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("Region", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).PingUrl,
			Setter = (object obj, string? value) =>
			{
				((ILoginServersData)obj).PingUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("PingUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<ITDConfig> propertyInfo6 = new JsonPropertyInfoValues<ITDConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).TDCfg,
			Setter = (object obj, ITDConfig? value) =>
			{
				((ILoginServersData)obj).TDCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TDCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("TDCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<ITDConfig> propertyInfo7 = new JsonPropertyInfoValues<ITDConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).KDCfg,
			Setter = (object obj, ITDConfig? value) =>
			{
				((ILoginServersData)obj).KDCfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KDCfg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("KDCfg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<List<string>> propertyInfo8 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginServersData),
			Converter = null,
			Getter = (object obj) => ((ILoginServersData)obj).LoginUrl,
			Setter = (object obj, List<string>? value) =>
			{
				((ILoginServersData)obj).LoginUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LoginUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginServersData).GetField("LoginUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ILogReport> Create_ILogReport(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ILogReport> jsonTypeInfo))
		{
			JsonObjectInfoValues<ILogReport> objectInfo = new JsonObjectInfoValues<ILogReport>
			{
				ObjectCreator = () => new ILogReport(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ILogReportPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ILogReport).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ILogReportPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILogReport),
			Converter = null,
			Getter = (object obj) => ((ILogReport)obj).name,
			Setter = (object obj, string? value) =>
			{
				((ILogReport)obj).name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILogReport).GetField("name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILogReport),
			Converter = null,
			Getter = (object obj) => ((ILogReport)obj).region,
			Setter = (object obj, string? value) =>
			{
				((ILogReport)obj).region = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "region",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILogReport).GetField("region", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IPrivateServersData> Create_IPrivateServersData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IPrivateServersData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IPrivateServersData> objectInfo = new JsonObjectInfoValues<IPrivateServersData>
			{
				ObjectCreator = () => new IPrivateServersData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IPrivateServersDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IPrivateServersData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IPrivateServersDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPrivateServersData),
			Converter = null,
			Getter = (object obj) => ((IPrivateServersData)obj).enable,
			Setter = (object obj, bool value) =>
			{
				((IPrivateServersData)obj).enable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "enable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPrivateServersData).GetField("enable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPrivateServersData),
			Converter = null,
			Getter = (object obj) => ((IPrivateServersData)obj).serverUrl,
			Setter = (object obj, string? value) =>
			{
				((IPrivateServersData)obj).serverUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "serverUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPrivateServersData).GetField("serverUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ITDConfig> Create_ITDConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ITDConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<ITDConfig> objectInfo = new JsonObjectInfoValues<ITDConfig>
			{
				ObjectCreator = () => new ITDConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ITDConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ITDConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ITDConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ITDConfig),
			Converter = null,
			Getter = (object obj) => ((ITDConfig)obj).URL,
			Setter = (object obj, string? value) =>
			{
				((ITDConfig)obj).URL = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "URL",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ITDConfig).GetField("URL", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ITDConfig),
			Converter = null,
			Getter = (object obj) => ((ITDConfig)obj).AppID,
			Setter = (object obj, string? value) =>
			{
				((ITDConfig)obj).AppID = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AppID",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ITDConfig).GetField("AppID", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IUdpProbe> Create_IUdpProbe(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IUdpProbe> jsonTypeInfo))
		{
			JsonObjectInfoValues<IUdpProbe> objectInfo = new JsonObjectInfoValues<IUdpProbe>
			{
				ObjectCreator = () => new IUdpProbe(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IUdpProbePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IUdpProbe).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IUdpProbePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpProbe),
			Converter = null,
			Getter = (object obj) => ((IUdpProbe)obj).ip,
			Setter = (object obj, string? value) =>
			{
				((IUdpProbe)obj).ip = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpProbe).GetField("ip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpProbe),
			Converter = null,
			Getter = (object obj) => ((IUdpProbe)obj).port,
			Setter = (object obj, int value) =>
			{
				((IUdpProbe)obj).port = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "port",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpProbe).GetField("port", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpProbe),
			Converter = null,
			Getter = (object obj) => ((IUdpProbe)obj).ext,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((IUdpProbe)obj).ext = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ext",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpProbe).GetField("ext", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<IUdpRegion> Create_IUdpRegion(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IUdpRegion> jsonTypeInfo))
		{
			JsonObjectInfoValues<IUdpRegion> objectInfo = new JsonObjectInfoValues<IUdpRegion>
			{
				ObjectCreator = () => new IUdpRegion(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IUdpRegionPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IUdpRegion).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IUdpRegionPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<List<IUdpProbe>> propertyInfo = new JsonPropertyInfoValues<List<IUdpProbe>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpRegion),
			Converter = null,
			Getter = (object obj) => ((IUdpRegion)obj).Probe,
			Setter = (object obj, List<IUdpProbe>? value) =>
			{
				((IUdpRegion)obj).Probe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Probe",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpRegion).GetField("Probe", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpRegion),
			Converter = null,
			Getter = (object obj) => ((IUdpRegion)obj).ProbeInterval,
			Setter = (object obj, int value) =>
			{
				((IUdpRegion)obj).ProbeInterval = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ProbeInterval",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpRegion).GetField("ProbeInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUdpRegion),
			Converter = null,
			Getter = (object obj) => ((IUdpRegion)obj).ProbeOpen,
			Setter = (object obj, bool value) =>
			{
				((IUdpRegion)obj).ProbeOpen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ProbeOpen",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUdpRegion).GetField("ProbeOpen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<IUpdateUrl> Create_IUpdateUrl(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IUpdateUrl> jsonTypeInfo))
		{
			JsonObjectInfoValues<IUpdateUrl> objectInfo = new JsonObjectInfoValues<IUpdateUrl>
			{
				ObjectCreator = () => new IUpdateUrl(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IUpdateUrlPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IUpdateUrl).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IUpdateUrlPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUpdateUrl),
			Converter = null,
			Getter = (object obj) => ((IUpdateUrl)obj).MainUrl,
			Setter = (object obj, string? value) =>
			{
				((IUpdateUrl)obj).MainUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MainUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUpdateUrl).GetField("MainUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IUpdateUrl),
			Converter = null,
			Getter = (object obj) => ((IUpdateUrl)obj).SubUrl,
			Setter = (object obj, string? value) =>
			{
				((IUpdateUrl)obj).SubUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SubUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IUpdateUrl).GetField("SubUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<VulkanSettingConfig> Create_VulkanSettingConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<VulkanSettingConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<VulkanSettingConfig> objectInfo = new JsonObjectInfoValues<VulkanSettingConfig>
			{
				ObjectCreator = () => new VulkanSettingConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => VulkanSettingConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(VulkanSettingConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] VulkanSettingConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VulkanSettingConfig),
			Converter = GetConverterForNullableProperty<int>(new VulkanSettingIntegerConverter(), options),
			Getter = (object obj) => ((VulkanSettingConfig)obj).DefaultValue,
			Setter = (object obj, int? value) =>
			{
				((VulkanSettingConfig)obj).DefaultValue = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DefaultValue",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VulkanSettingConfig).GetField("DefaultValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VulkanSettingConfig),
			Converter = GetConverterForNullableProperty<int>(new VulkanSettingIntegerConverter(), options),
			Getter = (object obj) => ((VulkanSettingConfig)obj).Revision,
			Setter = (object obj, int? value) =>
			{
				((VulkanSettingConfig)obj).Revision = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Revision",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VulkanSettingConfig).GetField("Revision", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<PatchManifest> Create_PatchManifest(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PatchManifest> jsonTypeInfo))
		{
			JsonConverter converter = ExpandConverter(typeof(PatchManifest), new PatchManifestConverter(), options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<PatchManifest>(options, converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<PatchManifestJson> Create_PatchManifestJson(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PatchManifestJson> jsonTypeInfo))
		{
			JsonObjectInfoValues<PatchManifestJson> objectInfo = new JsonObjectInfoValues<PatchManifestJson>
			{
				ObjectCreator = () => new PatchManifestJson(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PatchManifestJsonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(PatchManifestJson).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PatchManifestJsonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<PatchManifest> propertyInfo = new JsonPropertyInfoValues<PatchManifest>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PatchManifestJson),
			Converter = null,
			Getter = (object obj) => ((PatchManifestJson)obj).DiffPatch,
			Setter = (object obj, PatchManifest? value) =>
			{
				((PatchManifestJson)obj).DiffPatch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DiffPatch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PatchManifestJson).GetField("DiffPatch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<RemotePakMapConfig> Create_RemotePakMapConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RemotePakMapConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<RemotePakMapConfig> objectInfo = new JsonObjectInfoValues<RemotePakMapConfig>
			{
				ObjectCreator = () => new RemotePakMapConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RemotePakMapConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RemotePakMapConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RemotePakMapConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<Dictionary<string, VideoItem>> propertyInfo = new JsonPropertyInfoValues<Dictionary<string, VideoItem>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemotePakMapConfig),
			Converter = null,
			Getter = (object obj) => ((RemotePakMapConfig)obj).PakMap,
			Setter = (object obj, Dictionary<string, VideoItem>? value) =>
			{
				((RemotePakMapConfig)obj).PakMap = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PakMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemotePakMapConfig).GetField("PakMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<RemoteVideoConfig> Create_RemoteVideoConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RemoteVideoConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<RemoteVideoConfig> objectInfo = new JsonObjectInfoValues<RemoteVideoConfig>
			{
				ObjectCreator = () => new RemoteVideoConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RemoteVideoConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RemoteVideoConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RemoteVideoConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<RemotePakMapConfig> propertyInfo = new JsonPropertyInfoValues<RemotePakMapConfig>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVideoConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVideoConfig)obj).VideoInfos,
			Setter = (object obj, RemotePakMapConfig? value) =>
			{
				((RemoteVideoConfig)obj).VideoInfos = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VideoInfos",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVideoConfig).GetField("VideoInfos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVideoConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVideoConfig)obj).UpdateTime,
			Setter = (object obj, int value) =>
			{
				((RemoteVideoConfig)obj).UpdateTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpdateTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVideoConfig).GetField("UpdateTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<RemoteVideoConfigUpdateTime> Create_RemoteVideoConfigUpdateTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RemoteVideoConfigUpdateTime> jsonTypeInfo))
		{
			JsonObjectInfoValues<RemoteVideoConfigUpdateTime> objectInfo = new JsonObjectInfoValues<RemoteVideoConfigUpdateTime>
			{
				ObjectCreator = () => new RemoteVideoConfigUpdateTime(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RemoteVideoConfigUpdateTimePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RemoteVideoConfigUpdateTime).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RemoteVideoConfigUpdateTimePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVideoConfigUpdateTime),
			Converter = null,
			Getter = (object obj) => ((RemoteVideoConfigUpdateTime)obj).UpdateTime,
			Setter = (object obj, int value) =>
			{
				((RemoteVideoConfigUpdateTime)obj).UpdateTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpdateTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVideoConfigUpdateTime).GetField("UpdateTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVideoConfigUpdateTime),
			Converter = null,
			Getter = (object obj) => ((RemoteVideoConfigUpdateTime)obj).IndexSha1,
			Setter = (object obj, string? value) =>
			{
				((RemoteVideoConfigUpdateTime)obj).IndexSha1 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IndexSha1",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVideoConfigUpdateTime).GetField("IndexSha1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<VideoItem> Create_VideoItem(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<VideoItem> jsonTypeInfo))
		{
			JsonObjectInfoValues<VideoItem> objectInfo = new JsonObjectInfoValues<VideoItem>
			{
				ObjectCreator = () => new VideoItem(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => VideoItemPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(VideoItem).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] VideoItemPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = null,
			Getter = (object obj) => ((VideoItem)obj).PakName,
			Setter = (object obj, string? value) =>
			{
				((VideoItem)obj).PakName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PakName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("PakName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = (JsonConverter<long>)ExpandConverter(typeof(long), new TsBigIntJsonConverter(), options),
			Getter = (object obj) => ((VideoItem)obj).PakSize,
			Setter = (object obj, long value) =>
			{
				((VideoItem)obj).PakSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PakSize",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("PakSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = null,
			Getter = (object obj) => ((VideoItem)obj).PakHash,
			Setter = (object obj, string? value) =>
			{
				((VideoItem)obj).PakHash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PakHash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("PakHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = null,
			Getter = (object obj) => ((VideoItem)obj).SigName,
			Setter = (object obj, string? value) =>
			{
				((VideoItem)obj).SigName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SigName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("SigName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = (JsonConverter<long>)ExpandConverter(typeof(long), new TsBigIntJsonConverter(), options),
			Getter = (object obj) => ((VideoItem)obj).SigSize,
			Setter = (object obj, long value) =>
			{
				((VideoItem)obj).SigSize = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SigSize",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("SigSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VideoItem),
			Converter = null,
			Getter = (object obj) => ((VideoItem)obj).SigHash,
			Setter = (object obj, string? value) =>
			{
				((VideoItem)obj).SigHash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SigHash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VideoItem).GetField("SigHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<GameWindowStateData> Create_GameWindowStateData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GameWindowStateData> jsonTypeInfo))
		{
			JsonObjectInfoValues<GameWindowStateData> objectInfo = new JsonObjectInfoValues<GameWindowStateData>
			{
				ObjectCreator = () => new GameWindowStateData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GameWindowStateDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GameWindowStateData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GameWindowStateDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameWindowStateData),
			Converter = null,
			Getter = (object obj) => ((GameWindowStateData)obj).status,
			Setter = (object obj, string? value) =>
			{
				((GameWindowStateData)obj).status = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "status",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameWindowStateData).GetField("status", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private JsonTypeInfo<SdkCheckVersionEnd> Create_SdkCheckVersionEnd(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkCheckVersionEnd> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkCheckVersionEnd> objectInfo = new JsonObjectInfoValues<SdkCheckVersionEnd>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkCheckVersionEnd((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkCheckVersionEndPropInit(options),
				ConstructorParameterMetadataInitializer = SdkCheckVersionEndCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkCheckVersionEnd).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkCheckVersionEndPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkCheckVersionEndCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkCheckVersionFail> Create_SdkCheckVersionFail(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkCheckVersionFail> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkCheckVersionFail> objectInfo = new JsonObjectInfoValues<SdkCheckVersionFail>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkCheckVersionFail((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkCheckVersionFailPropInit(options),
				ConstructorParameterMetadataInitializer = SdkCheckVersionFailCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkCheckVersionFail).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkCheckVersionFailPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkCheckVersionFailCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkCheckVersionStart> Create_SdkCheckVersionStart(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkCheckVersionStart> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkCheckVersionStart> objectInfo = new JsonObjectInfoValues<SdkCheckVersionStart>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkCheckVersionStart((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkCheckVersionStartPropInit(options),
				ConstructorParameterMetadataInitializer = SdkCheckVersionStartCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkCheckVersionStart).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkCheckVersionStartPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkCheckVersionStartCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkLogoReportData> Create_SdkLogoReportData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkLogoReportData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkLogoReportData> objectInfo = new JsonObjectInfoValues<SdkLogoReportData>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkLogoReportData((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkLogoReportDataPropInit(options),
				ConstructorParameterMetadataInitializer = SdkLogoReportDataCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkLogoReportData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkLogoReportDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkLogoReportDataCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkReportData> Create_SdkReportData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkReportData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkReportData> objectInfo = new JsonObjectInfoValues<SdkReportData>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkReportData((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkReportDataPropInit(options),
				ConstructorParameterMetadataInitializer = SdkReportDataCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkReportData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkReportDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkReportDataCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkResourceDownloadEnd> Create_SdkResourceDownloadEnd(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkResourceDownloadEnd> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkResourceDownloadEnd> objectInfo = new JsonObjectInfoValues<SdkResourceDownloadEnd>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkResourceDownloadEnd((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkResourceDownloadEndPropInit(options),
				ConstructorParameterMetadataInitializer = SdkResourceDownloadEndCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkResourceDownloadEnd).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkResourceDownloadEndPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkResourceDownloadEndCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkResourceDownloadFail> Create_SdkResourceDownloadFail(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkResourceDownloadFail> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkResourceDownloadFail> objectInfo = new JsonObjectInfoValues<SdkResourceDownloadFail>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkResourceDownloadFail((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkResourceDownloadFailPropInit(options),
				ConstructorParameterMetadataInitializer = SdkResourceDownloadFailCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkResourceDownloadFail).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkResourceDownloadFailPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkResourceDownloadFailCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkResourceDownloadStart> Create_SdkResourceDownloadStart(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkResourceDownloadStart> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkResourceDownloadStart> objectInfo = new JsonObjectInfoValues<SdkResourceDownloadStart>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkResourceDownloadStart((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkResourceDownloadStartPropInit(options),
				ConstructorParameterMetadataInitializer = SdkResourceDownloadStartCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkResourceDownloadStart).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkResourceDownloadStartPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkResourceDownloadStartCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<UserInfo> Create_UserInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<UserInfo> jsonTypeInfo))
		{
			JsonObjectInfoValues<UserInfo> objectInfo = new JsonObjectInfoValues<UserInfo>
			{
				ObjectCreator = () => new UserInfo(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => UserInfoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(UserInfo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] UserInfoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(UserInfo),
			Converter = null,
			Getter = (object obj) => ((UserInfo)obj).channelId,
			Setter = (object obj, string? value) =>
			{
				((UserInfo)obj).channelId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "channelId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(UserInfo).GetField("channelId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private JsonTypeInfo<HotPatchLog> Create_HotPatchLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HotPatchLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<HotPatchLog> objectInfo = new JsonObjectInfoValues<HotPatchLog>
			{
				ObjectCreator = () => new HotPatchLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HotPatchLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(HotPatchLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HotPatchLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[29];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_step_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_step_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_step_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_step_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_url_prefix,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_url_prefix = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_url_prefix",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_url_prefix", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_file_name,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_file_name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_file_name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_file_name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_try_count,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).i_try_count = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_try_count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_try_count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_download_state,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).i_download_state = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_state",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_download_state", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_update_type,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_update_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_update_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_update_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_step_result,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_step_result = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_step_result",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_step_result", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<long?> propertyInfo11 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_latest_time,
			Setter = (object obj, long? value) =>
			{
				((HotPatchLog)obj).i_latest_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_latest_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_latest_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<long?> propertyInfo12 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_out_date_time,
			Setter = (object obj, long? value) =>
			{
				((HotPatchLog)obj).i_out_date_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_out_date_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_out_date_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<long?> propertyInfo13 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).l_trigger_time,
			Setter = (object obj, long? value) =>
			{
				((HotPatchLog)obj).l_trigger_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "l_trigger_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("l_trigger_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_download_speed,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_download_speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_download_speed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_download_speed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int?> propertyInfo15 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_download_size,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_download_size = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_size",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_download_size", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<float?> propertyInfo16 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).f_download_spend,
			Setter = (object obj, float? value) =>
			{
				((HotPatchLog)obj).f_download_spend = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "f_download_spend",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("f_download_spend", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string> propertyInfo18 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).client_platform,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).client_platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("client_platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		array[17].IsGetNullable = false;
		array[17].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo19 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).net_status,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).net_status = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "net_status",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("net_status", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		array[18].IsGetNullable = false;
		array[18].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo20 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_version,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		array[19].IsGetNullable = false;
		array[19].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo21 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).s_device_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).s_device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("s_device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		array[20].IsGetNullable = false;
		array[20].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo22 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		array[21].IsGetNullable = false;
		array[21].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo23 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLog)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		array[22].IsGetNullable = false;
		array[22].IsSetNullable = false;
		JsonPropertyInfoValues<int?> propertyInfo24 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_need_update,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_need_update = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_need_update",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_need_update", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<int?> propertyInfo25 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_type,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<int?> propertyInfo26 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_download_time,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_download_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_download_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<int?> propertyInfo27 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_download_type,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_download_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_download_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<int?> propertyInfo28 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_avg_speed,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_avg_speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_avg_speed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_avg_speed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<int?> propertyInfo29 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLog),
			Converter = null,
			Getter = (object obj) => ((HotPatchLog)obj).i_resource_size,
			Setter = (object obj, int? value) =>
			{
				((HotPatchLog)obj).i_resource_size = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_resource_size",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLog).GetField("i_resource_size", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		return array;
	}

	private JsonTypeInfo<HotPatchLogData> Create_HotPatchLogData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HotPatchLogData> jsonTypeInfo))
		{
			JsonObjectInfoValues<HotPatchLogData> objectInfo = new JsonObjectInfoValues<HotPatchLogData>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new HotPatchLogData((string)args[0], (string)args[1], (string)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => HotPatchLogDataPropInit(options),
				ConstructorParameterMetadataInitializer = HotPatchLogDataCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(HotPatchLogData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HotPatchLogDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] HotPatchLogDataCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "eventId",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<HotPatchLoginReport> Create_HotPatchLoginReport(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HotPatchLoginReport> jsonTypeInfo))
		{
			JsonObjectInfoValues<HotPatchLoginReport> objectInfo = new JsonObjectInfoValues<HotPatchLoginReport>
			{
				ObjectCreator = () => new HotPatchLoginReport(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HotPatchLoginReportPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(HotPatchLoginReport).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HotPatchLoginReportPropInit(JsonSerializerOptions options)
	{
		return new JsonPropertyInfo[0];
	}

	private JsonTypeInfo<HotPatchLogResult> Create_HotPatchLogResult(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HotPatchLogResult> jsonTypeInfo))
		{
			JsonObjectInfoValues<HotPatchLogResult> objectInfo = new JsonObjectInfoValues<HotPatchLogResult>
			{
				ObjectCreator = () => new HotPatchLogResult(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HotPatchLogResultPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(HotPatchLogResult).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HotPatchLogResultPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogResult),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogResult)obj).success,
			Setter = (object obj, bool value) =>
			{
				((HotPatchLogResult)obj).success = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "success",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogResult).GetField("success", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<object> propertyInfo2 = new JsonPropertyInfoValues<object>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogResult),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogResult)obj).info,
			Setter = (object obj, object? value) =>
			{
				((HotPatchLogResult)obj).info = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "info",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogResult).GetField("info", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<InitialMobileResCleanUpViewStateLog> Create_InitialMobileResCleanUpViewStateLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InitialMobileResCleanUpViewStateLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<InitialMobileResCleanUpViewStateLog> objectInfo = new JsonObjectInfoValues<InitialMobileResCleanUpViewStateLog>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new InitialMobileResCleanUpViewStateLog((int)args[0], (string)args[1], (string)args[2], (int)args[3], (string)args[4]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => InitialMobileResCleanUpViewStateLogPropInit(options),
				ConstructorParameterMetadataInitializer = InitialMobileResCleanUpViewStateLogCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(InitialMobileResCleanUpViewStateLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[5]
				{
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(int),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InitialMobileResCleanUpViewStateLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialMobileResCleanUpViewStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialMobileResCleanUpViewStateLog)obj).i_remaining_space,
			Setter = (object obj, int value) =>
			{
				((InitialMobileResCleanUpViewStateLog)obj).i_remaining_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_remaining_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialMobileResCleanUpViewStateLog).GetField("i_remaining_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialMobileResCleanUpViewStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialMobileResCleanUpViewStateLog)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((InitialMobileResCleanUpViewStateLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialMobileResCleanUpViewStateLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialMobileResCleanUpViewStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialMobileResCleanUpViewStateLog)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((InitialMobileResCleanUpViewStateLog)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialMobileResCleanUpViewStateLog).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] InitialMobileResCleanUpViewStateLogCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "canCleanUpSpace",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "traceId",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "chooseByUser",
				ParameterType = typeof(int),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<InitialResDownloadStateLog> Create_InitialResDownloadStateLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<InitialResDownloadStateLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<InitialResDownloadStateLog> objectInfo = new JsonObjectInfoValues<InitialResDownloadStateLog>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new InitialResDownloadStateLog((int)args[0], (int)args[1], (int)args[2], (string)args[3], (string)args[4], (int)args[5], (int)args[6], (int)args[7], (string)args[8]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => InitialResDownloadStateLogPropInit(options),
				ConstructorParameterMetadataInitializer = InitialResDownloadStateLogCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[9]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] InitialResDownloadStateLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_download_type,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_download_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_download_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_download_time,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_download_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_download_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_download_status,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_download_status = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_status",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_download_status", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((InitialResDownloadStateLog)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_remaining_space,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_remaining_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_remaining_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_remaining_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_required_space,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_required_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_required_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_download_pkg,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_download_pkg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_pkg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_download_pkg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_recommand_pkg,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_recommand_pkg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_recommand_pkg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_recommand_pkg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(InitialResDownloadStateLog),
			Converter = null,
			Getter = (object obj) => ((InitialResDownloadStateLog)obj).i_storage_bef,
			Setter = (object obj, int value) =>
			{
				((InitialResDownloadStateLog)obj).i_storage_bef = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_storage_bef",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(InitialResDownloadStateLog).GetField("i_storage_bef", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] InitialResDownloadStateLogCtorParamInit()
	{
		return new JsonParameterInfoValues[9]
		{
			new JsonParameterInfoValues
			{
				Name = "downloadType",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "downloadTime",
				ParameterType = typeof(int),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "downloadStatus",
				ParameterType = typeof(int),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "traceId",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "chooseByUser",
				ParameterType = typeof(int),
				Position = 5,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "remainingSpace",
				ParameterType = typeof(int),
				Position = 6,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "requiredSpace",
				ParameterType = typeof(int),
				Position = 7,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 8,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<LauncherNetworkDetectionBaseLog> Create_LauncherNetworkDetectionBaseLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LauncherNetworkDetectionBaseLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<LauncherNetworkDetectionBaseLog> objectInfo = new JsonObjectInfoValues<LauncherNetworkDetectionBaseLog>
			{
				ObjectCreator = () => new LauncherNetworkDetectionBaseLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LauncherNetworkDetectionBaseLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LauncherNetworkDetectionBaseLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).client_platform,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).client_platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("client_platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<LauncherNetworkDetectionProgressLog> Create_LauncherNetworkDetectionProgressLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LauncherNetworkDetectionProgressLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<LauncherNetworkDetectionProgressLog> objectInfo = new JsonObjectInfoValues<LauncherNetworkDetectionProgressLog>
			{
				ObjectCreator = () => new LauncherNetworkDetectionProgressLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LauncherNetworkDetectionProgressLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LauncherNetworkDetectionProgressLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LauncherNetworkDetectionProgressLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionProgressLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionProgressLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionProgressLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionProgressLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionProgressLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionProgressLog)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionProgressLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionProgressLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionProgressLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionProgressLog)obj).i_cost_time,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionProgressLog)obj).i_cost_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_cost_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionProgressLog).GetField("i_cost_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionProgressLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionProgressLog)obj).i_result_id,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionProgressLog)obj).i_result_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_result_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionProgressLog).GetField("i_result_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).client_platform,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).client_platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("client_platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<LauncherNetworkDetectionResultLog> Create_LauncherNetworkDetectionResultLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LauncherNetworkDetectionResultLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<LauncherNetworkDetectionResultLog> objectInfo = new JsonObjectInfoValues<LauncherNetworkDetectionResultLog>
			{
				ObjectCreator = () => new LauncherNetworkDetectionResultLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LauncherNetworkDetectionResultLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LauncherNetworkDetectionResultLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[12];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).f_avg_ping,
			Setter = (object obj, float value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).f_avg_ping = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "f_avg_ping",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("f_avg_ping", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).i_cost_time,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).i_cost_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_cost_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("i_cost_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).i_pocket_lossrt,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).i_pocket_lossrt = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_pocket_lossrt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("i_pocket_lossrt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).i_result_id,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).i_result_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_result_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("i_result_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionResultLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionResultLog)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionResultLog)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionResultLog).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsGetNullable = false;
		array[9].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherNetworkDetectionBaseLog),
			Converter = null,
			Getter = (object obj) => ((LauncherNetworkDetectionBaseLog)obj).client_platform,
			Setter = (object obj, string? value) =>
			{
				((LauncherNetworkDetectionBaseLog)obj).client_platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherNetworkDetectionBaseLog).GetField("client_platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<LauncherVersionFirstDownloadTypeLog> Create_LauncherVersionFirstDownloadTypeLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LauncherVersionFirstDownloadTypeLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<LauncherVersionFirstDownloadTypeLog> objectInfo = new JsonObjectInfoValues<LauncherVersionFirstDownloadTypeLog>
			{
				ObjectCreator = () => new LauncherVersionFirstDownloadTypeLog(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LauncherVersionFirstDownloadTypeLogPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LauncherVersionFirstDownloadTypeLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherVersionFirstDownloadTypeLog),
			Converter = null,
			Getter = (object obj) => ((LauncherVersionFirstDownloadTypeLog)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LauncherVersionFirstDownloadTypeLog)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherVersionFirstDownloadTypeLog),
			Converter = null,
			Getter = (object obj) => ((LauncherVersionFirstDownloadTypeLog)obj).i_download_type,
			Setter = (object obj, int value) =>
			{
				((LauncherVersionFirstDownloadTypeLog)obj).i_download_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetField("i_download_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherVersionFirstDownloadTypeLog),
			Converter = null,
			Getter = (object obj) => ((LauncherVersionFirstDownloadTypeLog)obj).i_required_space_add,
			Setter = (object obj, int value) =>
			{
				((LauncherVersionFirstDownloadTypeLog)obj).i_required_space_add = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space_add",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetField("i_required_space_add", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherVersionFirstDownloadTypeLog),
			Converter = null,
			Getter = (object obj) => ((LauncherVersionFirstDownloadTypeLog)obj).i_required_space_all,
			Setter = (object obj, int value) =>
			{
				((LauncherVersionFirstDownloadTypeLog)obj).i_required_space_all = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space_all",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetField("i_required_space_all", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LauncherVersionFirstDownloadTypeLog),
			Converter = null,
			Getter = (object obj) => ((LauncherVersionFirstDownloadTypeLog)obj).i_required_space,
			Setter = (object obj, int value) =>
			{
				((LauncherVersionFirstDownloadTypeLog)obj).i_required_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LauncherVersionFirstDownloadTypeLog).GetField("i_required_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private JsonTypeInfo<LoginLogEvent> Create_LoginLogEvent(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginLogEvent> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginLogEvent> objectInfo = new JsonObjectInfoValues<LoginLogEvent>
			{
				ObjectCreator = () => new LoginLogEvent(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginLogEventPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginLogEvent).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginLogEventPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).i_step_id,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).i_step_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_step_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("i_step_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).f_time,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).f_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "f_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("f_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).s_step_result,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).s_step_result = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_step_result",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("s_step_result", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).device_id,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).event_time,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).event_time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("event_time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogEvent),
			Converter = null,
			Getter = (object obj) => ((LoginLogEvent)obj).s_tag,
			Setter = (object obj, string? value) =>
			{
				((LoginLogEvent)obj).s_tag = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_tag",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginLogEvent).GetField("s_tag", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private JsonTypeInfo<LoginLogEventDefine> Create_LoginLogEventDefine(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginLogEventDefine> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginLogEventDefine> objectInfo = new JsonObjectInfoValues<LoginLogEventDefine>
			{
				ObjectCreator = () => new LoginLogEventDefine(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginLogEventDefinePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginLogEventDefine).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginLogEventDefinePropInit(JsonSerializerOptions options)
	{
		return new JsonPropertyInfo[0];
	}

	private JsonTypeInfo<LoginProcessLink> Create_LoginProcessLink(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginProcessLink> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginProcessLink> objectInfo = new JsonObjectInfoValues<LoginProcessLink>
			{
				ObjectCreator = () => new LoginProcessLink(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginProcessLinkPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginProcessLink).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginProcessLinkPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[16];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_user_id,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_user_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_user_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_user_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_user_name,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_user_name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_user_name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_user_name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_login_step,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_login_step = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_login_step",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_login_step", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_app_version,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_app_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_app_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_app_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_launcher_version,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_launcher_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_launcher_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_launcher_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_resource_version,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_resource_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_resource_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_resource_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_client_version,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_client_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_client_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_client_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).i_error_code,
			Setter = (object obj, int value) =>
			{
				((LoginProcessLink)obj).i_error_code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_error_code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("i_error_code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_cpu_info,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_cpu_info = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_cpu_info",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_cpu_info", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_device_info,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_device_info = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_device_info",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_device_info", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_driver_date,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_driver_date = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_driver_date",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_driver_date", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_device_id,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_device_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_device_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_device_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_command_line,
			Setter = (object obj, string? value) =>
			{
				((LoginProcessLink)obj).s_command_line = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_command_line",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_command_line", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginProcessLink),
			Converter = null,
			Getter = (object obj) => ((LoginProcessLink)obj).s_quality_version,
			Setter = (object obj, int value) =>
			{
				((LoginProcessLink)obj).s_quality_version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_quality_version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginProcessLink).GetField("s_quality_version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		return array;
	}

	private JsonTypeInfo<ILocalSendedSave> Create_ILocalSendedSave(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ILocalSendedSave> jsonTypeInfo))
		{
			JsonObjectInfoValues<ILocalSendedSave> objectInfo = new JsonObjectInfoValues<ILocalSendedSave>
			{
				ObjectCreator = () => new ILocalSendedSave(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ILocalSendedSavePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ILocalSendedSave).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ILocalSendedSavePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILocalSendedSave),
			Converter = null,
			Getter = (object obj) => ((ILocalSendedSave)obj).Paths,
			Setter = (object obj, List<string>? value) =>
			{
				((ILocalSendedSave)obj).Paths = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Paths",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILocalSendedSave).GetProperty("Paths", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<MobileResCleanUpFinishStateLog> Create_MobileResCleanUpFinishStateLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MobileResCleanUpFinishStateLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<MobileResCleanUpFinishStateLog> objectInfo = new JsonObjectInfoValues<MobileResCleanUpFinishStateLog>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MobileResCleanUpFinishStateLog((string)args[0], (string)args[1], (string)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MobileResCleanUpFinishStateLogPropInit(options),
				ConstructorParameterMetadataInitializer = MobileResCleanUpFinishStateLogCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MobileResCleanUpFinishStateLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MobileResCleanUpFinishStateLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpFinishStateLog),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpFinishStateLog)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((MobileResCleanUpFinishStateLog)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpFinishStateLog).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] MobileResCleanUpFinishStateLogCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "traceId",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<MobileResCleanUpStateLog> Create_MobileResCleanUpStateLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MobileResCleanUpStateLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<MobileResCleanUpStateLog> objectInfo = new JsonObjectInfoValues<MobileResCleanUpStateLog>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MobileResCleanUpStateLog((int)args[0], (string)args[1], (string)args[2], (List<MobileResCleanUpStateLogContentData>)args[3], (int)args[4], (string)args[5]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MobileResCleanUpStateLogPropInit(options),
				ConstructorParameterMetadataInitializer = MobileResCleanUpStateLogCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MobileResCleanUpStateLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[6]
				{
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(List<MobileResCleanUpStateLogContentData>),
					typeof(int),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MobileResCleanUpStateLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLog),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLog)obj).i_required_space,
			Setter = (object obj, int value) =>
			{
				((MobileResCleanUpStateLog)obj).i_required_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLog).GetField("i_required_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<List<MobileResCleanUpStateLogContentData>> propertyInfo2 = new JsonPropertyInfoValues<List<MobileResCleanUpStateLogContentData>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLog),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLog)obj).o_content,
			Setter = (object obj, List<MobileResCleanUpStateLogContentData>? value) =>
			{
				((MobileResCleanUpStateLog)obj).o_content = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "o_content",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLog).GetField("o_content", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLog),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLog)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((MobileResCleanUpStateLog)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLog).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLog),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLog)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((MobileResCleanUpStateLog)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLog).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] MobileResCleanUpStateLogCtorParamInit()
	{
		return new JsonParameterInfoValues[6]
		{
			new JsonParameterInfoValues
			{
				Name = "cleanUpSpace",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "traceId",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "content",
				ParameterType = typeof(List<MobileResCleanUpStateLogContentData>),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "type",
				ParameterType = typeof(int),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 5,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<MobileResCleanUpStateLogContentData> Create_MobileResCleanUpStateLogContentData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MobileResCleanUpStateLogContentData> jsonTypeInfo))
		{
			JsonObjectInfoValues<MobileResCleanUpStateLogContentData> objectInfo = new JsonObjectInfoValues<MobileResCleanUpStateLogContentData>
			{
				ObjectCreator = () => new MobileResCleanUpStateLogContentData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MobileResCleanUpStateLogContentDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(MobileResCleanUpStateLogContentData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MobileResCleanUpStateLogContentDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLogContentData),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLogContentData)obj).Id,
			Setter = (object obj, int value) =>
			{
				((MobileResCleanUpStateLogContentData)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLogContentData).GetField("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MobileResCleanUpStateLogContentData),
			Converter = null,
			Getter = (object obj) => ((MobileResCleanUpStateLogContentData)obj).Type,
			Setter = (object obj, int value) =>
			{
				((MobileResCleanUpStateLogContentData)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MobileResCleanUpStateLogContentData).GetField("Type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<INetworkDetectionConfig> Create_INetworkDetectionConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<INetworkDetectionConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<INetworkDetectionConfig> objectInfo = new JsonObjectInfoValues<INetworkDetectionConfig>
			{
				ObjectCreator = () => new INetworkDetectionConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => INetworkDetectionConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(INetworkDetectionConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] INetworkDetectionConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(INetworkDetectionConfig),
			Converter = null,
			Getter = (object obj) => ((INetworkDetectionConfig)obj).ip,
			Setter = (object obj, string? value) =>
			{
				((INetworkDetectionConfig)obj).ip = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(INetworkDetectionConfig).GetProperty("ip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(INetworkDetectionConfig),
			Converter = null,
			Getter = (object obj) => ((INetworkDetectionConfig)obj).PingUrl,
			Setter = (object obj, string? value) =>
			{
				((INetworkDetectionConfig)obj).PingUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(INetworkDetectionConfig).GetProperty("PingUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int[]> propertyInfo3 = new JsonPropertyInfoValues<int[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(INetworkDetectionConfig),
			Converter = null,
			Getter = (object obj) => ((INetworkDetectionConfig)obj).UdpPort,
			Setter = (object obj, int[]? value) =>
			{
				((INetworkDetectionConfig)obj).UdpPort = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UdpPort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(INetworkDetectionConfig).GetProperty("UdpPort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int[]), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string[]> propertyInfo4 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(INetworkDetectionConfig),
			Converter = null,
			Getter = (object obj) => ((INetworkDetectionConfig)obj).LoginUrl,
			Setter = (object obj, string[]? value) =>
			{
				((INetworkDetectionConfig)obj).LoginUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LoginUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(INetworkDetectionConfig).GetProperty("LoginUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string[]), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<BilibiliParam> Create_BilibiliParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BilibiliParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<BilibiliParam> objectInfo = new JsonObjectInfoValues<BilibiliParam>
			{
				ObjectCreator = () => new BilibiliParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => BilibiliParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(BilibiliParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BilibiliParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BilibiliParam),
			Converter = null,
			Getter = (object obj) => ((BilibiliParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((BilibiliParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BilibiliParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BilibiliParam),
			Converter = null,
			Getter = (object obj) => ((BilibiliParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((BilibiliParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(BilibiliParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ClientSwitch> Create_ClientSwitch(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ClientSwitch> jsonTypeInfo))
		{
			JsonObjectInfoValues<ClientSwitch> objectInfo = new JsonObjectInfoValues<ClientSwitch>
			{
				ObjectCreator = () => new ClientSwitch(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ClientSwitchPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ClientSwitch).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ClientSwitchPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientSwitch),
			Converter = null,
			Getter = (object obj) => ((ClientSwitch)obj).td,
			Setter = (object obj, bool value) =>
			{
				((ClientSwitch)obj).td = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "td",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientSwitch).GetField("td", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientSwitch),
			Converter = null,
			Getter = (object obj) => ((ClientSwitch)obj).didGt,
			Setter = (object obj, bool value) =>
			{
				((ClientSwitch)obj).didGt = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "didGt",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientSwitch).GetField("didGt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientSwitch),
			Converter = null,
			Getter = (object obj) => ((ClientSwitch)obj).kefu,
			Setter = (object obj, bool value) =>
			{
				((ClientSwitch)obj).kefu = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "kefu",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientSwitch).GetField("kefu", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientSwitch),
			Converter = null,
			Getter = (object obj) => ((ClientSwitch)obj).sobot,
			Setter = (object obj, bool value) =>
			{
				((ClientSwitch)obj).sobot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sobot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientSwitch).GetField("sobot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<ClientUrl> Create_ClientUrl(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ClientUrl> jsonTypeInfo))
		{
			JsonObjectInfoValues<ClientUrl> objectInfo = new JsonObjectInfoValues<ClientUrl>
			{
				ObjectCreator = () => new ClientUrl(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ClientUrlPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ClientUrl).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ClientUrlPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ClientUrl),
			Converter = null,
			Getter = (object obj) => ((ClientUrl)obj).accCenterUrl,
			Setter = (object obj, string? value) =>
			{
				((ClientUrl)obj).accCenterUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "accCenterUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ClientUrl).GetField("accCenterUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<CsLinkEntry> Create_CsLinkEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<CsLinkEntry> jsonTypeInfo))
		{
			JsonObjectInfoValues<CsLinkEntry> objectInfo = new JsonObjectInfoValues<CsLinkEntry>
			{
				ObjectCreator = () => new CsLinkEntry(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => CsLinkEntryPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(CsLinkEntry).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] CsLinkEntryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(CsLinkEntry),
			Converter = null,
			Getter = (object obj) => ((CsLinkEntry)obj).link,
			Setter = (object obj, string? value) =>
			{
				((CsLinkEntry)obj).link = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "link",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(CsLinkEntry).GetField("link", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<DouyinParam> Create_DouyinParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DouyinParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<DouyinParam> objectInfo = new JsonObjectInfoValues<DouyinParam>
			{
				ObjectCreator = () => new DouyinParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => DouyinParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(DouyinParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] DouyinParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DouyinParam),
			Converter = null,
			Getter = (object obj) => ((DouyinParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((DouyinParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(DouyinParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DouyinParam),
			Converter = null,
			Getter = (object obj) => ((DouyinParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((DouyinParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(DouyinParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IBlockData> Create_IBlockData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IBlockData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IBlockData> objectInfo = new JsonObjectInfoValues<IBlockData>
			{
				ObjectCreator = () => new IBlockData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IBlockDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IBlockData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IBlockDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<IBlockDataContent>> propertyInfo = new JsonPropertyInfoValues<List<IBlockDataContent>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IBlockData),
			Converter = null,
			Getter = (object obj) => ((IBlockData)obj).blockList,
			Setter = (object obj, List<IBlockDataContent>? value) =>
			{
				((IBlockData)obj).blockList = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "blockList",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IBlockData).GetField("blockList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IBlockDataContent> Create_IBlockDataContent(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IBlockDataContent> jsonTypeInfo))
		{
			JsonObjectInfoValues<IBlockDataContent> objectInfo = new JsonObjectInfoValues<IBlockDataContent>
			{
				ObjectCreator = () => new IBlockDataContent(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IBlockDataContentPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IBlockDataContent).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IBlockDataContentPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IBlockDataContent),
			Converter = null,
			Getter = (object obj) => ((IBlockDataContent)obj).accountId,
			Setter = (object obj, string? value) =>
			{
				((IBlockDataContent)obj).accountId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "accountId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IBlockDataContent).GetField("accountId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IBlockDataContent),
			Converter = null,
			Getter = (object obj) => ((IBlockDataContent)obj).isBlocking,
			Setter = (object obj, bool value) =>
			{
				((IBlockDataContent)obj).isBlocking = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "isBlocking",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IBlockDataContent).GetField("isBlocking", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IBlockDataContent),
			Converter = null,
			Getter = (object obj) => ((IBlockDataContent)obj).isBlocked,
			Setter = (object obj, bool value) =>
			{
				((IBlockDataContent)obj).isBlocked = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "isBlocked",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IBlockDataContent).GetField("isBlocked", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<IBlockResponseData> Create_IBlockResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IBlockResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IBlockResponseData> objectInfo = new JsonObjectInfoValues<IBlockResponseData>
			{
				ObjectCreator = () => new IBlockResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IBlockResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IBlockResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IBlockResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<IBlockData> propertyInfo = new JsonPropertyInfoValues<IBlockData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IBlockResponseData),
			Converter = null,
			Getter = (object obj) => ((IBlockResponseData)obj).data,
			Setter = (object obj, IBlockData? value) =>
			{
				((IBlockResponseData)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IBlockResponseData).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ICheckoutProductResponse> Create_ICheckoutProductResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ICheckoutProductResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<ICheckoutProductResponse> objectInfo = new JsonObjectInfoValues<ICheckoutProductResponse>
			{
				ObjectCreator = () => new ICheckoutProductResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ICheckoutProductResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ICheckoutProductResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ICheckoutProductResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICheckoutProductResponse),
			Converter = null,
			Getter = (object obj) => ((ICheckoutProductResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((ICheckoutProductResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICheckoutProductResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICheckoutProductResponse),
			Converter = null,
			Getter = (object obj) => ((ICheckoutProductResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((ICheckoutProductResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICheckoutProductResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ICheckoutProductResponse),
			Converter = null,
			Getter = (object obj) => ((ICheckoutProductResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((ICheckoutProductResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ICheckoutProductResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<IConfigJson> Create_IConfigJson(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IConfigJson> jsonTypeInfo))
		{
			JsonObjectInfoValues<IConfigJson> objectInfo = new JsonObjectInfoValues<IConfigJson>
			{
				ObjectCreator = () => new IConfigJson(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IConfigJsonPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IConfigJson).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IConfigJsonPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<IPlatformData> propertyInfo = new JsonPropertyInfoValues<IPlatformData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConfigJson),
			Converter = null,
			Getter = (object obj) => ((IConfigJson)obj).PS5,
			Setter = (object obj, IPlatformData? value) =>
			{
				((IConfigJson)obj).PS5 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PS5",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConfigJson).GetField("PS5", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IConnectResponse> Create_IConnectResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IConnectResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<IConnectResponse> objectInfo = new JsonObjectInfoValues<IConnectResponse>
			{
				ObjectCreator = () => new IConnectResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IConnectResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IConnectResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IConnectResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<IConnectResponseData> propertyInfo = new JsonPropertyInfoValues<IConnectResponseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponse),
			Converter = null,
			Getter = (object obj) => ((IConnectResponse)obj).data,
			Setter = (object obj, IConnectResponseData? value) =>
			{
				((IConnectResponse)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponse).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponse),
			Converter = null,
			Getter = (object obj) => ((IConnectResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((IConnectResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponse),
			Converter = null,
			Getter = (object obj) => ((IConnectResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((IConnectResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponse),
			Converter = null,
			Getter = (object obj) => ((IConnectResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((IConnectResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<IConnectResponseData> Create_IConnectResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IConnectResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IConnectResponseData> objectInfo = new JsonObjectInfoValues<IConnectResponseData>
			{
				ObjectCreator = () => new IConnectResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IConnectResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IConnectResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IConnectResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[20];
		JsonPropertyInfoValues<ThirdLogin> propertyInfo = new JsonPropertyInfoValues<ThirdLogin>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).thirdLogin,
			Setter = (object obj, ThirdLogin? value) =>
			{
				((IConnectResponseData)obj).thirdLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "thirdLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("thirdLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).heartFreq,
			Setter = (object obj, int value) =>
			{
				((IConnectResponseData)obj).heartFreq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "heartFreq",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("heartFreq", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).heartEnable,
			Setter = (object obj, int value) =>
			{
				((IConnectResponseData)obj).heartEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "heartEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("heartEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).uagr,
			Setter = (object obj, string? value) =>
			{
				((IConnectResponseData)obj).uagr = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "uagr",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("uagr", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).pagr,
			Setter = (object obj, string? value) =>
			{
				((IConnectResponseData)obj).pagr = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "pagr",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("pagr", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).childArgUrl,
			Setter = (object obj, string? value) =>
			{
				((IConnectResponseData)obj).childArgUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "childArgUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("childArgUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).pwdLife,
			Setter = (object obj, string? value) =>
			{
				((IConnectResponseData)obj).pwdLife = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "pwdLife",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("pwdLife", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<ClientSwitch> propertyInfo8 = new JsonPropertyInfoValues<ClientSwitch>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).clientSwitch,
			Setter = (object obj, ClientSwitch? value) =>
			{
				((IConnectResponseData)obj).clientSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("clientSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<ClientUrl> propertyInfo9 = new JsonPropertyInfoValues<ClientUrl>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).clientUrl,
			Setter = (object obj, ClientUrl? value) =>
			{
				((IConnectResponseData)obj).clientUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("clientUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).kefuInterval,
			Setter = (object obj, int value) =>
			{
				((IConnectResponseData)obj).kefuInterval = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "kefuInterval",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("kefuInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<ThirdShareParams> propertyInfo11 = new JsonPropertyInfoValues<ThirdShareParams>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).thirdShareParams,
			Setter = (object obj, ThirdShareParams? value) =>
			{
				((IConnectResponseData)obj).thirdShareParams = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "thirdShareParams",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("thirdShareParams", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).regionMinAge,
			Setter = (object obj, int value) =>
			{
				((IConnectResponseData)obj).regionMinAge = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "regionMinAge",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("regionMinAge", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).ageCheckBox,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).ageCheckBox = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ageCheckBox",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("ageCheckBox", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<bool> propertyInfo14 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).didSmSwitch,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).didSmSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "didSmSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("didSmSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<bool> propertyInfo15 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).didTxSwitch,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).didTxSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "didTxSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("didTxSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<bool> propertyInfo16 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).geetestSwitch,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).geetestSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "geetestSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("geetestSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<bool> propertyInfo17 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).audioSwitch,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).audioSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "audioSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("audioSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<bool> propertyInfo18 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).iosCrossDistrict,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).iosCrossDistrict = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "iosCrossDistrict",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("iosCrossDistrict", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<bool> propertyInfo19 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).googleCrossDistrict,
			Setter = (object obj, bool value) =>
			{
				((IConnectResponseData)obj).googleCrossDistrict = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "googleCrossDistrict",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("googleCrossDistrict", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<int> propertyInfo20 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IConnectResponseData),
			Converter = null,
			Getter = (object obj) => ((IConnectResponseData)obj).googlePcConsumeIntervalSec,
			Setter = (object obj, int value) =>
			{
				((IConnectResponseData)obj).googlePcConsumeIntervalSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "googlePcConsumeIntervalSec",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IConnectResponseData).GetField("googlePcConsumeIntervalSec", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		return array;
	}

	private JsonTypeInfo<IGetAccessTokenResponse> Create_IGetAccessTokenResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IGetAccessTokenResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<IGetAccessTokenResponse> objectInfo = new JsonObjectInfoValues<IGetAccessTokenResponse>
			{
				ObjectCreator = () => new IGetAccessTokenResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IGetAccessTokenResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IGetAccessTokenResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IGetAccessTokenResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<IGetAccessTokenResponseData> propertyInfo = new JsonPropertyInfoValues<IGetAccessTokenResponseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponse)obj).data,
			Setter = (object obj, IGetAccessTokenResponseData? value) =>
			{
				((IGetAccessTokenResponse)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponse).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((IGetAccessTokenResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((IGetAccessTokenResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((IGetAccessTokenResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<IGetAccessTokenResponseData> Create_IGetAccessTokenResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IGetAccessTokenResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IGetAccessTokenResponseData> objectInfo = new JsonObjectInfoValues<IGetAccessTokenResponseData>
			{
				ObjectCreator = () => new IGetAccessTokenResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IGetAccessTokenResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IGetAccessTokenResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IGetAccessTokenResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponseData),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponseData)obj).access_token,
			Setter = (object obj, string? value) =>
			{
				((IGetAccessTokenResponseData)obj).access_token = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "access_token",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponseData).GetField("access_token", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IGetAccessTokenResponseData),
			Converter = null,
			Getter = (object obj) => ((IGetAccessTokenResponseData)obj).expires_in,
			Setter = (object obj, long value) =>
			{
				((IGetAccessTokenResponseData)obj).expires_in = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "expires_in",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IGetAccessTokenResponseData).GetField("expires_in", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<IIdTokenData> Create_IIdTokenData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IIdTokenData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IIdTokenData> objectInfo = new JsonObjectInfoValues<IIdTokenData>
			{
				ObjectCreator = () => new IIdTokenData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IIdTokenDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IIdTokenData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IIdTokenDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).age,
			Setter = (object obj, int value) =>
			{
				((IIdTokenData)obj).age = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "age",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("age", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).at_hash,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).at_hash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "at_hash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("at_hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string[]> propertyInfo3 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).aud,
			Setter = (object obj, string[]? value) =>
			{
				((IIdTokenData)obj).aud = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "aud",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("aud", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).auth_mode,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).auth_mode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "auth_mode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("auth_mode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).device_type,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).device_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "device_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("device_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).duid,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).duid = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "duid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("duid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).env_iss_id,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).env_iss_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "env_iss_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("env_iss_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).exp,
			Setter = (object obj, int value) =>
			{
				((IIdTokenData)obj).exp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "exp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("exp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).iat,
			Setter = (object obj, int value) =>
			{
				((IIdTokenData)obj).iat = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "iat",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("iat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).iss,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).iss = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "iss",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("iss", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsGetNullable = false;
		array[9].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).legal_country,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).legal_country = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "legal_country",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("legal_country", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).locale,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).locale = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "locale",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("locale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).online_id,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).online_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "online_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("online_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).sub,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).sub = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sub",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("sub", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IIdTokenData),
			Converter = null,
			Getter = (object obj) => ((IIdTokenData)obj).ver,
			Setter = (object obj, string? value) =>
			{
				((IIdTokenData)obj).ver = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ver",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IIdTokenData).GetField("ver", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ILoginResponse> Create_ILoginResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ILoginResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<ILoginResponse> objectInfo = new JsonObjectInfoValues<ILoginResponse>
			{
				ObjectCreator = () => new ILoginResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ILoginResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ILoginResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ILoginResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<ILoginResponseData> propertyInfo = new JsonPropertyInfoValues<ILoginResponseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponse),
			Converter = null,
			Getter = (object obj) => ((ILoginResponse)obj).data,
			Setter = (object obj, ILoginResponseData? value) =>
			{
				((ILoginResponse)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponse).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponse),
			Converter = null,
			Getter = (object obj) => ((ILoginResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((ILoginResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponse),
			Converter = null,
			Getter = (object obj) => ((ILoginResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponse),
			Converter = null,
			Getter = (object obj) => ((ILoginResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((ILoginResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<ILoginResponseData> Create_ILoginResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ILoginResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ILoginResponseData> objectInfo = new JsonObjectInfoValues<ILoginResponseData>
			{
				ObjectCreator = () => new ILoginResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ILoginResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ILoginResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ILoginResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[11];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).username,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).username = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "username",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("username", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).id,
			Setter = (object obj, long value) =>
			{
				((ILoginResponseData)obj).id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).loginType,
			Setter = (object obj, int value) =>
			{
				((ILoginResponseData)obj).loginType = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "loginType",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("loginType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).code,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).cuid,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).cuid = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "cuid",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("cuid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).bindDevSwitch,
			Setter = (object obj, bool value) =>
			{
				((ILoginResponseData)obj).bindDevSwitch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "bindDevSwitch",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("bindDevSwitch", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).autoToken,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).autoToken = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "autoToken",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("autoToken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).thirdNickName,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).thirdNickName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "thirdNickName",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("thirdNickName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).firstLgn,
			Setter = (object obj, int value) =>
			{
				((ILoginResponseData)obj).firstLgn = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "firstLgn",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("firstLgn", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).realNameMethod,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).realNameMethod = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "realNameMethod",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("realNameMethod", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsGetNullable = false;
		array[9].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ILoginResponseData),
			Converter = null,
			Getter = (object obj) => ((ILoginResponseData)obj).thirdUnionId,
			Setter = (object obj, string? value) =>
			{
				((ILoginResponseData)obj).thirdUnionId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "thirdUnionId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ILoginResponseData).GetField("thirdUnionId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IPlatformData> Create_IPlatformData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IPlatformData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IPlatformData> objectInfo = new JsonObjectInfoValues<IPlatformData>
			{
				ObjectCreator = () => new IPlatformData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IPlatformDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IPlatformData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IPlatformDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).projectId,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).projectId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "projectId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("projectId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).channelId,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).channelId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "channelId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("channelId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).platform,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).platform = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "platform",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("platform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).version,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).sdkVersion,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).sdkVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sdkVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("sdkVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).sdkServerVersion,
			Setter = (object obj, string? value) =>
			{
				((IPlatformData)obj).sdkServerVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sdkServerVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("sdkServerVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<IPlatformReleaseData> propertyInfo7 = new JsonPropertyInfoValues<IPlatformReleaseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).Development,
			Setter = (object obj, IPlatformReleaseData? value) =>
			{
				((IPlatformData)obj).Development = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Development",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("Development", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<IPlatformReleaseData> propertyInfo8 = new JsonPropertyInfoValues<IPlatformReleaseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).PreRelease,
			Setter = (object obj, IPlatformReleaseData? value) =>
			{
				((IPlatformData)obj).PreRelease = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreRelease",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("PreRelease", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<IPlatformReleaseData> propertyInfo9 = new JsonPropertyInfoValues<IPlatformReleaseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformData),
			Converter = null,
			Getter = (object obj) => ((IPlatformData)obj).Release,
			Setter = (object obj, IPlatformReleaseData? value) =>
			{
				((IPlatformData)obj).Release = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Release",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformData).GetField("Release", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IPlatformReleaseData> Create_IPlatformReleaseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IPlatformReleaseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IPlatformReleaseData> objectInfo = new JsonObjectInfoValues<IPlatformReleaseData>
			{
				ObjectCreator = () => new IPlatformReleaseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IPlatformReleaseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IPlatformReleaseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IPlatformReleaseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformReleaseData),
			Converter = null,
			Getter = (object obj) => ((IPlatformReleaseData)obj).CdnUrlPrefix,
			Setter = (object obj, List<string>? value) =>
			{
				((IPlatformReleaseData)obj).CdnUrlPrefix = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CdnUrlPrefix",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformReleaseData).GetField("CdnUrlPrefix", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IPlatformReleaseData),
			Converter = null,
			Getter = (object obj) => ((IPlatformReleaseData)obj).productId,
			Setter = (object obj, string? value) =>
			{
				((IPlatformReleaseData)obj).productId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "productId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IPlatformReleaseData).GetField("productId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IQueryGoodsResponse> Create_IQueryGoodsResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IQueryGoodsResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<IQueryGoodsResponse> objectInfo = new JsonObjectInfoValues<IQueryGoodsResponse>
			{
				ObjectCreator = () => new IQueryGoodsResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IQueryGoodsResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IQueryGoodsResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IQueryGoodsResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<List<IQueryGoodsResponseData>> propertyInfo = new JsonPropertyInfoValues<List<IQueryGoodsResponseData>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponse),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponse)obj).data,
			Setter = (object obj, List<IQueryGoodsResponseData>? value) =>
			{
				((IQueryGoodsResponse)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponse).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponse),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((IQueryGoodsResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponse),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponse),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((IQueryGoodsResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<IQueryGoodsResponseData> Create_IQueryGoodsResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IQueryGoodsResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IQueryGoodsResponseData> objectInfo = new JsonObjectInfoValues<IQueryGoodsResponseData>
			{
				ObjectCreator = () => new IQueryGoodsResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IQueryGoodsResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IQueryGoodsResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).goodsId,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponseData)obj).goodsId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "goodsId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("goodsId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).name,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponseData)obj).name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).currency,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponseData)obj).currency = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "currency",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("currency", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).price,
			Setter = (object obj, double value) =>
			{
				((IQueryGoodsResponseData)obj).price = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "price",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("price", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).desc,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponseData)obj).desc = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "desc",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("desc", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IQueryGoodsResponseData),
			Converter = null,
			Getter = (object obj) => ((IQueryGoodsResponseData)obj).channelGoodsId,
			Setter = (object obj, string? value) =>
			{
				((IQueryGoodsResponseData)obj).channelGoodsId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "channelGoodsId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IQueryGoodsResponseData).GetField("channelGoodsId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IRenewAccessTokenResponse> Create_IRenewAccessTokenResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IRenewAccessTokenResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<IRenewAccessTokenResponse> objectInfo = new JsonObjectInfoValues<IRenewAccessTokenResponse>
			{
				ObjectCreator = () => new IRenewAccessTokenResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IRenewAccessTokenResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IRenewAccessTokenResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IRenewAccessTokenResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<IRenewAccessTokenResponseData> propertyInfo = new JsonPropertyInfoValues<IRenewAccessTokenResponseData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IRenewAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IRenewAccessTokenResponse)obj).data,
			Setter = (object obj, IRenewAccessTokenResponseData? value) =>
			{
				((IRenewAccessTokenResponse)obj).data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRenewAccessTokenResponse).GetField("data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IRenewAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IRenewAccessTokenResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((IRenewAccessTokenResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRenewAccessTokenResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IRenewAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IRenewAccessTokenResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((IRenewAccessTokenResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRenewAccessTokenResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IRenewAccessTokenResponse),
			Converter = null,
			Getter = (object obj) => ((IRenewAccessTokenResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((IRenewAccessTokenResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRenewAccessTokenResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<IRenewAccessTokenResponseData> Create_IRenewAccessTokenResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IRenewAccessTokenResponseData> jsonTypeInfo))
		{
			JsonObjectInfoValues<IRenewAccessTokenResponseData> objectInfo = new JsonObjectInfoValues<IRenewAccessTokenResponseData>
			{
				ObjectCreator = () => new IRenewAccessTokenResponseData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IRenewAccessTokenResponseDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IRenewAccessTokenResponseData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IRenewAccessTokenResponseDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IRenewAccessTokenResponseData),
			Converter = null,
			Getter = (object obj) => ((IRenewAccessTokenResponseData)obj).expireSec,
			Setter = (object obj, string? value) =>
			{
				((IRenewAccessTokenResponseData)obj).expireSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "expireSec",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRenewAccessTokenResponseData).GetField("expireSec", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<IReportResponse> Create_IReportResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReportResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<IReportResponse> objectInfo = new JsonObjectInfoValues<IReportResponse>
			{
				ObjectCreator = () => new IReportResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IReportResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(IReportResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IReportResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IReportResponse),
			Converter = null,
			Getter = (object obj) => ((IReportResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((IReportResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IReportResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IReportResponse),
			Converter = null,
			Getter = (object obj) => ((IReportResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((IReportResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IReportResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(IReportResponse),
			Converter = null,
			Getter = (object obj) => ((IReportResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((IReportResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IReportResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<ISdkRequestEmailCodeResponse> Create_ISdkRequestEmailCodeResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ISdkRequestEmailCodeResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<ISdkRequestEmailCodeResponse> objectInfo = new JsonObjectInfoValues<ISdkRequestEmailCodeResponse>
			{
				ObjectCreator = () => new ISdkRequestEmailCodeResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ISdkRequestEmailCodeResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ISdkRequestEmailCodeResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ISdkRequestEmailCodeResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ISdkRequestEmailCodeResponse),
			Converter = null,
			Getter = (object obj) => ((ISdkRequestEmailCodeResponse)obj).code,
			Setter = (object obj, int value) =>
			{
				((ISdkRequestEmailCodeResponse)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ISdkRequestEmailCodeResponse).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ISdkRequestEmailCodeResponse),
			Converter = null,
			Getter = (object obj) => ((ISdkRequestEmailCodeResponse)obj).msg,
			Setter = (object obj, string? value) =>
			{
				((ISdkRequestEmailCodeResponse)obj).msg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "msg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ISdkRequestEmailCodeResponse).GetField("msg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ISdkRequestEmailCodeResponse),
			Converter = null,
			Getter = (object obj) => ((ISdkRequestEmailCodeResponse)obj).timestamp,
			Setter = (object obj, long value) =>
			{
				((ISdkRequestEmailCodeResponse)obj).timestamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "timestamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ISdkRequestEmailCodeResponse).GetField("timestamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<KujiequParam> Create_KujiequParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<KujiequParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<KujiequParam> objectInfo = new JsonObjectInfoValues<KujiequParam>
			{
				ObjectCreator = () => new KujiequParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => KujiequParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(KujiequParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] KujiequParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(KujiequParam),
			Converter = null,
			Getter = (object obj) => ((KujiequParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((KujiequParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(KujiequParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(KujiequParam),
			Converter = null,
			Getter = (object obj) => ((KujiequParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((KujiequParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(KujiequParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<LoginElement> Create_LoginElement(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginElement> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginElement> objectInfo = new JsonObjectInfoValues<LoginElement>
			{
				ObjectCreator = () => new LoginElement(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginElementPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginElement).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginElementPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginElement),
			Converter = null,
			Getter = (object obj) => ((LoginElement)obj).enabled,
			Setter = (object obj, int value) =>
			{
				((LoginElement)obj).enabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "enabled",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginElement).GetField("enabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private JsonTypeInfo<QQParam> Create_QQParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<QQParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<QQParam> objectInfo = new JsonObjectInfoValues<QQParam>
			{
				ObjectCreator = () => new QQParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => QQParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(QQParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] QQParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QQParam),
			Converter = null,
			Getter = (object obj) => ((QQParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((QQParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QQParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QQParam),
			Converter = null,
			Getter = (object obj) => ((QQParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((QQParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QQParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<SdkPlatformConfig> Create_SdkPlatformConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkPlatformConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkPlatformConfig> objectInfo = new JsonObjectInfoValues<SdkPlatformConfig>
			{
				ObjectCreator = () => new SdkPlatformConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkPlatformConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SdkPlatformConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkPlatformConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[16];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).PrivacyPolicy,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).PrivacyPolicy = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PrivacyPolicy",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("PrivacyPolicy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).TermsOfService,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).TermsOfService = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TermsOfService",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("TermsOfService", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).ChildProtocol,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).ChildProtocol = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ChildProtocol",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("ChildProtocol", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).ServerUrl,
			Setter = (object obj, List<string>? value) =>
			{
				((SdkPlatformConfig)obj).ServerUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ServerUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("ServerUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<List<string>> propertyInfo5 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).PayUrl,
			Setter = (object obj, List<string>? value) =>
			{
				((SdkPlatformConfig)obj).PayUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PayUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("PayUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).client_id,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).client_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("client_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).client_secret,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).client_secret = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "client_secret",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("client_secret", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).platform_pkg,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).platform_pkg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "platform_pkg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("platform_pkg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).platform_client_id,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).platform_client_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "platform_client_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("platform_client_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).platform_client_secret,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).platform_client_secret = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "platform_client_secret",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("platform_client_secret", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsGetNullable = false;
		array[9].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).UserCenterUrl,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).UserCenterUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UserCenterUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("UserCenterUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).CustomServiceUrl,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).CustomServiceUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CustomServiceUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("CustomServiceUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).DataReportUrl,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).DataReportUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataReportUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("DataReportUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).DataReportId,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).DataReportId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DataReportId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("DataReportId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).kuro_DataReportUrl,
			Setter = (object obj, string? value) =>
			{
				((SdkPlatformConfig)obj).kuro_DataReportUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "kuro_DataReportUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("kuro_DataReportUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<string, CsLinkEntry>> propertyInfo16 = new JsonPropertyInfoValues<Dictionary<string, CsLinkEntry>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkPlatformConfig),
			Converter = null,
			Getter = (object obj) => ((SdkPlatformConfig)obj).cs_links,
			Setter = (object obj, Dictionary<string, CsLinkEntry>? value) =>
			{
				((SdkPlatformConfig)obj).cs_links = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "cs_links",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkPlatformConfig).GetField("cs_links", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		array[15].IsGetNullable = false;
		array[15].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ShareSDKParam> Create_ShareSDKParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ShareSDKParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<ShareSDKParam> objectInfo = new JsonObjectInfoValues<ShareSDKParam>
			{
				ObjectCreator = () => new ShareSDKParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ShareSDKParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ShareSDKParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ShareSDKParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ShareSDKParam),
			Converter = null,
			Getter = (object obj) => ((ShareSDKParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((ShareSDKParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ShareSDKParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ShareSDKParam),
			Converter = null,
			Getter = (object obj) => ((ShareSDKParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((ShareSDKParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ShareSDKParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ThirdLogin> Create_ThirdLogin(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThirdLogin> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThirdLogin> objectInfo = new JsonObjectInfoValues<ThirdLogin>
			{
				ObjectCreator = () => new ThirdLogin(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThirdLoginPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ThirdLogin).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThirdLoginPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[19];
		JsonPropertyInfoValues<LoginElement> propertyInfo = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).wechat,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).wechat = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "wechat",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("wechat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo2 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).qq,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).qq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "qq",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("qq", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo3 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).phone,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).phone = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "phone",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("phone", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo4 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).phoneQk,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).phoneQk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "phoneQk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("phoneQk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo5 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).tourist,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).tourist = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "tourist",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("tourist", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo6 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).accLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).accLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "accLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("accLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo7 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).accReg,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).accReg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "accReg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("accReg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo8 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).apple,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).apple = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "apple",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("apple", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo9 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).qrLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).qrLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "qrLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("qrLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo10 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).emailLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).emailLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "emailLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("emailLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		array[9].IsGetNullable = false;
		array[9].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo11 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).emailReg,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).emailReg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "emailReg",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("emailReg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		array[10].IsGetNullable = false;
		array[10].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo12 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).fbLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).fbLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "fbLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("fbLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		array[11].IsGetNullable = false;
		array[11].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo13 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).gcLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).gcLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "gcLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("gcLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		array[12].IsGetNullable = false;
		array[12].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo14 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).googleLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).googleLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "googleLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("googleLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		array[13].IsGetNullable = false;
		array[13].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo15 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).lineLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).lineLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "lineLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("lineLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		array[14].IsGetNullable = false;
		array[14].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo16 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).twitterLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).twitterLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "twitterLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("twitterLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		array[15].IsGetNullable = false;
		array[15].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo17 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).naverLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).naverLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "naverLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("naverLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		array[16].IsGetNullable = false;
		array[16].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo18 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).psnLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).psnLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "psnLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("psnLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		array[17].IsGetNullable = false;
		array[17].IsSetNullable = false;
		JsonPropertyInfoValues<LoginElement> propertyInfo19 = new JsonPropertyInfoValues<LoginElement>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdLogin),
			Converter = null,
			Getter = (object obj) => ((ThirdLogin)obj).psnEmailLogin,
			Setter = (object obj, LoginElement? value) =>
			{
				((ThirdLogin)obj).psnEmailLogin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "psnEmailLogin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdLogin).GetField("psnEmailLogin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		array[18].IsGetNullable = false;
		array[18].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ThirdShareParams> Create_ThirdShareParams(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThirdShareParams> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThirdShareParams> objectInfo = new JsonObjectInfoValues<ThirdShareParams>
			{
				ObjectCreator = () => new ThirdShareParams(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThirdShareParamsPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ThirdShareParams).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThirdShareParamsPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<QQParam> propertyInfo = new JsonPropertyInfoValues<QQParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).qq,
			Setter = (object obj, QQParam? value) =>
			{
				((ThirdShareParams)obj).qq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "qq",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("qq", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(QQParam), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<WeChatParam> propertyInfo2 = new JsonPropertyInfoValues<WeChatParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).wechat,
			Setter = (object obj, WeChatParam? value) =>
			{
				((ThirdShareParams)obj).wechat = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "wechat",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("wechat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WeChatParam), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<BilibiliParam> propertyInfo3 = new JsonPropertyInfoValues<BilibiliParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).bilibili,
			Setter = (object obj, BilibiliParam? value) =>
			{
				((ThirdShareParams)obj).bilibili = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "bilibili",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("bilibili", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(BilibiliParam), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<DouyinParam> propertyInfo4 = new JsonPropertyInfoValues<DouyinParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).douyin,
			Setter = (object obj, DouyinParam? value) =>
			{
				((ThirdShareParams)obj).douyin = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "douyin",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("douyin", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(DouyinParam), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<WeiboParam> propertyInfo5 = new JsonPropertyInfoValues<WeiboParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).weibo,
			Setter = (object obj, WeiboParam? value) =>
			{
				((ThirdShareParams)obj).weibo = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "weibo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("weibo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(WeiboParam), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<KujiequParam> propertyInfo6 = new JsonPropertyInfoValues<KujiequParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).kujiequ,
			Setter = (object obj, KujiequParam? value) =>
			{
				((ThirdShareParams)obj).kujiequ = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "kujiequ",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("kujiequ", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(KujiequParam), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		array[5].IsGetNullable = false;
		array[5].IsSetNullable = false;
		JsonPropertyInfoValues<ShareSDKParam> propertyInfo7 = new JsonPropertyInfoValues<ShareSDKParam>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdShareParams),
			Converter = null,
			Getter = (object obj) => ((ThirdShareParams)obj).sharesdk,
			Setter = (object obj, ShareSDKParam? value) =>
			{
				((ThirdShareParams)obj).sharesdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sharesdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ThirdShareParams).GetProperty("sharesdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ShareSDKParam), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<WeChatParam> Create_WeChatParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<WeChatParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<WeChatParam> objectInfo = new JsonObjectInfoValues<WeChatParam>
			{
				ObjectCreator = () => new WeChatParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => WeChatParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(WeChatParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] WeChatParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WeChatParam),
			Converter = null,
			Getter = (object obj) => ((WeChatParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((WeChatParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WeChatParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WeChatParam),
			Converter = null,
			Getter = (object obj) => ((WeChatParam)obj).appSecret,
			Setter = (object obj, string? value) =>
			{
				((WeChatParam)obj).appSecret = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appSecret",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WeChatParam).GetProperty("appSecret", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<WeiboParam> Create_WeiboParam(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<WeiboParam> jsonTypeInfo))
		{
			JsonObjectInfoValues<WeiboParam> objectInfo = new JsonObjectInfoValues<WeiboParam>
			{
				ObjectCreator = () => new WeiboParam(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => WeiboParamPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(WeiboParam).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] WeiboParamPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WeiboParam),
			Converter = null,
			Getter = (object obj) => ((WeiboParam)obj).appId,
			Setter = (object obj, string? value) =>
			{
				((WeiboParam)obj).appId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WeiboParam).GetProperty("appId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(WeiboParam),
			Converter = null,
			Getter = (object obj) => ((WeiboParam)obj).appKey,
			Setter = (object obj, string? value) =>
			{
				((WeiboParam)obj).appKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "appKey",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(WeiboParam).GetProperty("appKey", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<PreDownloadConfig> Create_PreDownloadConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PreDownloadConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<PreDownloadConfig> objectInfo = new JsonObjectInfoValues<PreDownloadConfig>
			{
				ObjectCreator = () => new PreDownloadConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PreDownloadConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(PreDownloadConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PreDownloadConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PreDownloadConfig),
			Converter = null,
			Getter = (object obj) => ((PreDownloadConfig)obj).MixUri,
			Setter = (object obj, string? value) =>
			{
				((PreDownloadConfig)obj).MixUri = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MixUri",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PreDownloadConfig).GetField("MixUri", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PreDownloadConfig),
			Converter = null,
			Getter = (object obj) => ((PreDownloadConfig)obj).ResUri,
			Setter = (object obj, string? value) =>
			{
				((PreDownloadConfig)obj).ResUri = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResUri",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PreDownloadConfig).GetField("ResUri", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PreDownloadConfig),
			Converter = null,
			Getter = (object obj) => ((PreDownloadConfig)obj).ModifyTime,
			Setter = (object obj, int value) =>
			{
				((PreDownloadConfig)obj).ModifyTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ModifyTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PreDownloadConfig).GetField("ModifyTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<RemoteConfig> Create_RemoteConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RemoteConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<RemoteConfig> objectInfo = new JsonObjectInfoValues<RemoteConfig>
			{
				ObjectCreator = () => new RemoteConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RemoteConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RemoteConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RemoteConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).PackageVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteConfig)obj).PackageVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PackageVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("PackageVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).LauncherPackageVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteConfig)obj).LauncherPackageVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LauncherPackageVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("LauncherPackageVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).LauncherVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteConfig)obj).LauncherVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LauncherVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("LauncherVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).ResourceVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteConfig)obj).ResourceVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResourceVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("ResourceVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).ChangeList,
			Setter = (object obj, string? value) =>
			{
				((RemoteConfig)obj).ChangeList = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ChangeList",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("ChangeList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<long?> propertyInfo6 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).UpdateTime,
			Setter = (object obj, long? value) =>
			{
				((RemoteConfig)obj).UpdateTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpdateTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("UpdateTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo7 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).LauncherIndexSha1,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((RemoteConfig)obj).LauncherIndexSha1 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LauncherIndexSha1",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("LauncherIndexSha1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo8 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).ResourceIndexSha1,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((RemoteConfig)obj).ResourceIndexSha1 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResourceIndexSha1",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("ResourceIndexSha1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<List<VersionItem>> propertyInfo9 = new JsonPropertyInfoValues<List<VersionItem>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteConfig)obj).Versions,
			Setter = (object obj, List<VersionItem>? value) =>
			{
				((RemoteConfig)obj).Versions = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Versions",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteConfig).GetField("Versions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private JsonTypeInfo<RemoteVersionConfig> Create_RemoteVersionConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RemoteVersionConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<RemoteVersionConfig> objectInfo = new JsonObjectInfoValues<RemoteVersionConfig>
			{
				ObjectCreator = () => new RemoteVersionConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RemoteVersionConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RemoteVersionConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RemoteVersionConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVersionConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVersionConfig)obj).PackageVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteVersionConfig)obj).PackageVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PackageVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVersionConfig).GetField("PackageVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVersionConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVersionConfig)obj).LauncherPackageVersion,
			Setter = (object obj, string? value) =>
			{
				((RemoteVersionConfig)obj).LauncherPackageVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LauncherPackageVersion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVersionConfig).GetField("LauncherPackageVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVersionConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVersionConfig)obj).ChangeList,
			Setter = (object obj, string? value) =>
			{
				((RemoteVersionConfig)obj).ChangeList = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ChangeList",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVersionConfig).GetField("ChangeList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<long?> propertyInfo4 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVersionConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVersionConfig)obj).UpdateTime,
			Setter = (object obj, long? value) =>
			{
				((RemoteVersionConfig)obj).UpdateTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpdateTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVersionConfig).GetField("UpdateTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<Dictionary<string, VersionItem>> propertyInfo5 = new JsonPropertyInfoValues<Dictionary<string, VersionItem>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RemoteVersionConfig),
			Converter = null,
			Getter = (object obj) => ((RemoteVersionConfig)obj).ResVersions,
			Setter = (object obj, Dictionary<string, VersionItem>? value) =>
			{
				((RemoteVersionConfig)obj).ResVersions = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ResVersions",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RemoteVersionConfig).GetField("ResVersions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ResDownloadDeviceStorageState> Create_ResDownloadDeviceStorageState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ResDownloadDeviceStorageState> jsonTypeInfo))
		{
			JsonObjectInfoValues<ResDownloadDeviceStorageState> objectInfo = new JsonObjectInfoValues<ResDownloadDeviceStorageState>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ResDownloadDeviceStorageState((int)args[0], (bool)args[1], (int)args[2], (int)args[3], (string)args[4], (string)args[5], (int)args[6], (string)args[7]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => ResDownloadDeviceStorageStatePropInit(options),
				ConstructorParameterMetadataInitializer = ResDownloadDeviceStorageStateCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[8]
				{
					typeof(int),
					typeof(bool),
					typeof(int),
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(int),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ResDownloadDeviceStorageStatePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).i_download_type,
			Setter = (object obj, int value) =>
			{
				((ResDownloadDeviceStorageState)obj).i_download_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_download_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("i_download_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).b_if_storage_alert,
			Setter = (object obj, bool value) =>
			{
				((ResDownloadDeviceStorageState)obj).b_if_storage_alert = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "b_if_storage_alert",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("b_if_storage_alert", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).i_required_space,
			Setter = (object obj, int value) =>
			{
				((ResDownloadDeviceStorageState)obj).i_required_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_required_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("i_required_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).i_remaining_space,
			Setter = (object obj, int value) =>
			{
				((ResDownloadDeviceStorageState)obj).i_remaining_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_remaining_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("i_remaining_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).s_trace_id,
			Setter = (object obj, string? value) =>
			{
				((ResDownloadDeviceStorageState)obj).s_trace_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "s_trace_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("s_trace_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResDownloadDeviceStorageState),
			Converter = null,
			Getter = (object obj) => ((ResDownloadDeviceStorageState)obj).i_type,
			Setter = (object obj, int value) =>
			{
				((ResDownloadDeviceStorageState)obj).i_type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_type",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResDownloadDeviceStorageState).GetField("i_type", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		array[6].IsGetNullable = false;
		array[6].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		array[8].IsGetNullable = false;
		array[8].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] ResDownloadDeviceStorageStateCtorParamInit()
	{
		return new JsonParameterInfoValues[8]
		{
			new JsonParameterInfoValues
			{
				Name = "downloadType",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "ifStorageAlert",
				ParameterType = typeof(bool),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "requiredSpace",
				ParameterType = typeof(int),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "remainingSpace",
				ParameterType = typeof(int),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "traceId",
				ParameterType = typeof(string),
				Position = 5,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "chooseByUser",
				ParameterType = typeof(int),
				Position = 6,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 7,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<SdkGameLoadComplete> Create_SdkGameLoadComplete(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SdkGameLoadComplete> jsonTypeInfo))
		{
			JsonObjectInfoValues<SdkGameLoadComplete> objectInfo = new JsonObjectInfoValues<SdkGameLoadComplete>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new SdkGameLoadComplete((Dictionary<string, string>)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => SdkGameLoadCompletePropInit(options),
				ConstructorParameterMetadataInitializer = SdkGameLoadCompleteCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(SdkGameLoadComplete).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(Dictionary<string, string>) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SdkGameLoadCompletePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SdkReportData),
			Converter = null,
			Getter = (object obj) => ((SdkReportData)obj).IfGlobalSdk,
			Setter = (object obj, bool value) =>
			{
				((SdkReportData)obj).IfGlobalSdk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IfGlobalSdk",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SdkReportData).GetField("IfGlobalSdk", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private static JsonParameterInfoValues[] SdkGameLoadCompleteCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "eventData",
				ParameterType = typeof(Dictionary<string, string>),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<LoginPlayerInfo> Create_LoginPlayerInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginPlayerInfo> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginPlayerInfo> objectInfo = new JsonObjectInfoValues<LoginPlayerInfo>
			{
				ObjectCreator = () => new LoginPlayerInfo(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginPlayerInfoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginPlayerInfo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginPlayerInfoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginPlayerInfo),
			Converter = null,
			Getter = (object obj) => ((LoginPlayerInfo)obj).Code,
			Setter = (object obj, int value) =>
			{
				((LoginPlayerInfo)obj).Code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginPlayerInfo).GetField("Code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginPlayerInfo),
			Converter = null,
			Getter = (object obj) => ((LoginPlayerInfo)obj).SdkLoginCode,
			Setter = (object obj, int value) =>
			{
				((LoginPlayerInfo)obj).SdkLoginCode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SdkLoginCode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginPlayerInfo).GetField("SdkLoginCode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginPlayerInfo),
			Converter = null,
			Getter = (object obj) => ((LoginPlayerInfo)obj).UserId,
			Setter = (object obj, string? value) =>
			{
				((LoginPlayerInfo)obj).UserId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UserId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginPlayerInfo).GetField("UserId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<List<UserRegionInfo>> propertyInfo4 = new JsonPropertyInfoValues<List<UserRegionInfo>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginPlayerInfo),
			Converter = null,
			Getter = (object obj) => ((LoginPlayerInfo)obj).UserInfos,
			Setter = (object obj, List<UserRegionInfo>? value) =>
			{
				((LoginPlayerInfo)obj).UserInfos = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UserInfos",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginPlayerInfo).GetField("UserInfos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginPlayerInfo),
			Converter = null,
			Getter = (object obj) => ((LoginPlayerInfo)obj).RecommendRegion,
			Setter = (object obj, string? value) =>
			{
				((LoginPlayerInfo)obj).RecommendRegion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RecommendRegion",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginPlayerInfo).GetField("RecommendRegion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<UserRegionInfo> Create_UserRegionInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<UserRegionInfo> jsonTypeInfo))
		{
			JsonObjectInfoValues<UserRegionInfo> objectInfo = new JsonObjectInfoValues<UserRegionInfo>
			{
				ObjectCreator = () => new UserRegionInfo(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => UserRegionInfoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(UserRegionInfo).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] UserRegionInfoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(UserRegionInfo),
			Converter = null,
			Getter = (object obj) => ((UserRegionInfo)obj).Region,
			Setter = (object obj, string? value) =>
			{
				((UserRegionInfo)obj).Region = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Region",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(UserRegionInfo).GetField("Region", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(UserRegionInfo),
			Converter = null,
			Getter = (object obj) => ((UserRegionInfo)obj).Level,
			Setter = (object obj, int value) =>
			{
				((UserRegionInfo)obj).Level = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Level",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(UserRegionInfo).GetField("Level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(UserRegionInfo),
			Converter = null,
			Getter = (object obj) => ((UserRegionInfo)obj).LastOnlineTime,
			Setter = (object obj, long value) =>
			{
				((UserRegionInfo)obj).LastOnlineTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastOnlineTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(UserRegionInfo).GetField("LastOnlineTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private JsonTypeInfo<StorageAlertLog> Create_StorageAlertLog(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<StorageAlertLog> jsonTypeInfo))
		{
			JsonObjectInfoValues<StorageAlertLog> objectInfo = new JsonObjectInfoValues<StorageAlertLog>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new StorageAlertLog((int)args[0], (string)args[1], (string)args[2]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => StorageAlertLogPropInit(options),
				ConstructorParameterMetadataInitializer = StorageAlertLogCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(StorageAlertLog).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
				{
					typeof(int),
					typeof(string),
					typeof(string)
				}, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] StorageAlertLogPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(StorageAlertLog),
			Converter = null,
			Getter = (object obj) => ((StorageAlertLog)obj).i_remaining_space,
			Setter = (object obj, int value) =>
			{
				((StorageAlertLog)obj).i_remaining_space = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "i_remaining_space",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(StorageAlertLog).GetField("i_remaining_space", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).event_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).event_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "event_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("event_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).unique_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).unique_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "unique_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("unique_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HotPatchLogData),
			Converter = null,
			Getter = (object obj) => ((HotPatchLogData)obj).player_id,
			Setter = (object obj, string? value) =>
			{
				((HotPatchLogData)obj).player_id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "player_id",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HotPatchLogData).GetField("player_id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		return array;
	}

	private static JsonParameterInfoValues[] StorageAlertLogCtorParamInit()
	{
		return new JsonParameterInfoValues[3]
		{
			new JsonParameterInfoValues
			{
				Name = "remainingSpace",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			},
			new JsonParameterInfoValues
			{
				Name = "uniqueId",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			},
			new JsonParameterInfoValues
			{
				Name = "playerId",
				ParameterType = typeof(string),
				Position = 2,
				HasDefaultValue = true,
				DefaultValue = null,
				IsNullable = true
			}
		};
	}

	private JsonTypeInfo<HttpSubPackageResult> Create_HttpSubPackageResult(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HttpSubPackageResult> jsonTypeInfo))
		{
			JsonObjectInfoValues<HttpSubPackageResult> objectInfo = new JsonObjectInfoValues<HttpSubPackageResult>
			{
				ObjectCreator = () => new HttpSubPackageResult(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HttpSubPackageResultPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(HttpSubPackageResult).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HttpSubPackageResultPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).code,
			Setter = (object obj, int value) =>
			{
				((HttpSubPackageResult)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).userId,
			Setter = (object obj, long value) =>
			{
				((HttpSubPackageResult)obj).userId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "userId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("userId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<int>> propertyInfo3 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).needConfirmQuestIdSet,
			Setter = (object obj, List<int>? value) =>
			{
				((HttpSubPackageResult)obj).needConfirmQuestIdSet = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "needConfirmQuestIdSet",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("needConfirmQuestIdSet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<int>> propertyInfo4 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).finishQuestIdSet,
			Setter = (object obj, List<int>? value) =>
			{
				((HttpSubPackageResult)obj).finishQuestIdSet = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "finishQuestIdSet",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("finishQuestIdSet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<List<int>> propertyInfo5 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).currentBlockIdSet,
			Setter = (object obj, List<int>? value) =>
			{
				((HttpSubPackageResult)obj).currentBlockIdSet = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "currentBlockIdSet",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("currentBlockIdSet", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<List<uint>> propertyInfo6 = new JsonPropertyInfoValues<List<uint>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).mp4FinishQuestFlag,
			Setter = (object obj, List<uint>? value) =>
			{
				((HttpSubPackageResult)obj).mp4FinishQuestFlag = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "mp4FinishQuestFlag",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("mp4FinishQuestFlag", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).sex,
			Setter = (object obj, int value) =>
			{
				((HttpSubPackageResult)obj).sex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "sex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("sex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<List<ResourcePackagePositionData>> propertyInfo8 = new JsonPropertyInfoValues<List<ResourcePackagePositionData>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).positions,
			Setter = (object obj, List<ResourcePackagePositionData>? value) =>
			{
				((HttpSubPackageResult)obj).positions = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "positions",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("positions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpSubPackageResult),
			Converter = null,
			Getter = (object obj) => ((HttpSubPackageResult)obj).curRecallId,
			Setter = (object obj, int value) =>
			{
				((HttpSubPackageResult)obj).curRecallId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "curRecallId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpSubPackageResult).GetField("curRecallId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private JsonTypeInfo<ResourcePackagePositionData> Create_ResourcePackagePositionData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ResourcePackagePositionData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ResourcePackagePositionData> objectInfo = new JsonObjectInfoValues<ResourcePackagePositionData>
			{
				ObjectCreator = () => new ResourcePackagePositionData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ResourcePackagePositionDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ResourcePackagePositionData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ResourcePackagePositionDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResourcePackagePositionData),
			Converter = null,
			Getter = (object obj) => ((ResourcePackagePositionData)obj).instanceId,
			Setter = (object obj, int value) =>
			{
				((ResourcePackagePositionData)obj).instanceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "instanceId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResourcePackagePositionData).GetField("instanceId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResourcePackagePositionData),
			Converter = null,
			Getter = (object obj) => ((ResourcePackagePositionData)obj).x,
			Setter = (object obj, double value) =>
			{
				((ResourcePackagePositionData)obj).x = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "x",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResourcePackagePositionData).GetField("x", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResourcePackagePositionData),
			Converter = null,
			Getter = (object obj) => ((ResourcePackagePositionData)obj).y,
			Setter = (object obj, double value) =>
			{
				((ResourcePackagePositionData)obj).y = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "y",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResourcePackagePositionData).GetField("y", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResourcePackagePositionData),
			Converter = null,
			Getter = (object obj) => ((ResourcePackagePositionData)obj).z,
			Setter = (object obj, double value) =>
			{
				((ResourcePackagePositionData)obj).z = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			PropertyName = "z",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResourcePackagePositionData).GetField("z", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<PakListConfig> Create_PakListConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PakListConfig> jsonTypeInfo))
		{
			JsonObjectInfoValues<PakListConfig> objectInfo = new JsonObjectInfoValues<PakListConfig>
			{
				ObjectCreator = () => new PakListConfig(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PakListConfigPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(PakListConfig).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PakListConfigPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PakListConfig),
			Converter = null,
			Getter = (object obj) => ((PakListConfig)obj).Hash,
			Setter = (object obj, string? value) =>
			{
				((PakListConfig)obj).Hash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PakListConfig).GetField("Hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PakListConfig),
			Converter = null,
			Getter = (object obj) => ((PakListConfig)obj).Random,
			Setter = (object obj, string? value) =>
			{
				((PakListConfig)obj).Random = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Random",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PakListConfig).GetField("Random", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PakListConfig),
			Converter = null,
			Getter = (object obj) => ((PakListConfig)obj).Key,
			Setter = (object obj, string? value) =>
			{
				((PakListConfig)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PakListConfig).GetField("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PakListConfig),
			Converter = null,
			Getter = (object obj) => ((PakListConfig)obj).UpdateTime,
			Setter = (object obj, int value) =>
			{
				((PakListConfig)obj).UpdateTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpdateTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(PakListConfig).GetField("UpdateTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<VersionItem> Create_VersionItem(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<VersionItem> jsonTypeInfo))
		{
			JsonObjectInfoValues<VersionItem> objectInfo = new JsonObjectInfoValues<VersionItem>
			{
				ObjectCreator = () => new VersionItem(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => VersionItemPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(VersionItem).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] VersionItemPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VersionItem),
			Converter = null,
			Getter = (object obj) => ((VersionItem)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((VersionItem)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VersionItem).GetField("Name", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VersionItem),
			Converter = null,
			Getter = (object obj) => ((VersionItem)obj).Version,
			Setter = (object obj, string? value) =>
			{
				((VersionItem)obj).Version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VersionItem).GetField("Version", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(VersionItem),
			Converter = null,
			Getter = (object obj) => ((VersionItem)obj).IndexSha1,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((VersionItem)obj).IndexSha1 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IndexSha1",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(VersionItem).GetField("IndexSha1", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<HttpResult> Create_HttpResult(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HttpResult> jsonTypeInfo))
		{
			JsonObjectInfoValues<HttpResult> objectInfo = new JsonObjectInfoValues<HttpResult>
			{
				ObjectCreator = () => new HttpResult(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HttpResultPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(HttpResult).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HttpResultPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[14];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).code,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).code = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "code",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("code", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).token,
			Setter = (object obj, string? value) =>
			{
				((HttpResult)obj).token = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "token",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("token", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<List<NetHostInfo>> propertyInfo3 = new JsonPropertyInfoValues<List<NetHostInfo>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).udpHosts,
			Setter = (object obj, List<NetHostInfo>? value) =>
			{
				((HttpResult)obj).udpHosts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "udpHosts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("udpHosts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<List<NetHostInfo>> propertyInfo4 = new JsonPropertyInfoValues<List<NetHostInfo>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).tcpHosts,
			Setter = (object obj, List<NetHostInfo>? value) =>
			{
				((HttpResult)obj).tcpHosts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "tcpHosts",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("tcpHosts", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).tcpRatio,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).tcpRatio = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "tcpRatio",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("tcpRatio", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<GatewayLatencyConfigVo> propertyInfo6 = new JsonPropertyInfoValues<GatewayLatencyConfigVo>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).gatewayLatencyConfig,
			Setter = (object obj, GatewayLatencyConfigVo? value) =>
			{
				((HttpResult)obj).gatewayLatencyConfig = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "gatewayLatencyConfig",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("gatewayLatencyConfig", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).userData,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).userData = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "userData",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("userData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).errMessage,
			Setter = (object obj, string? value) =>
			{
				((HttpResult)obj).errMessage = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "errMessage",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("errMessage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		array[7].IsGetNullable = false;
		array[7].IsSetNullable = false;
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).sex,
			Setter = (object obj, int? value) =>
			{
				((HttpResult)obj).sex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "sex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("sex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<long> propertyInfo10 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).banTimeStamp,
			Setter = (object obj, long value) =>
			{
				((HttpResult)obj).banTimeStamp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "banTimeStamp",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("banTimeStamp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).banReason,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).banReason = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "banReason",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("banReason", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).clientWaitingMode,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).clientWaitingMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientWaitingMode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("clientWaitingMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).clientWaitingTime,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).clientWaitingTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientWaitingTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("clientWaitingTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HttpResult),
			Converter = null,
			Getter = (object obj) => ((HttpResult)obj).clientAutoInInterval,
			Setter = (object obj, int value) =>
			{
				((HttpResult)obj).clientAutoInInterval = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "clientAutoInInterval",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(HttpResult).GetField("clientAutoInInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		return array;
	}

	private JsonTypeInfo<LoginNoticeEx> Create_LoginNoticeEx(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LoginNoticeEx> jsonTypeInfo))
		{
			JsonObjectInfoValues<LoginNoticeEx> objectInfo = new JsonObjectInfoValues<LoginNoticeEx>
			{
				ObjectCreator = () => new LoginNoticeEx(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LoginNoticeExPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LoginNoticeEx).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LoginNoticeExPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginNoticeEx),
			Converter = null,
			Getter = (object obj) => ((LoginNoticeEx)obj).title,
			Setter = (object obj, string? value) =>
			{
				((LoginNoticeEx)obj).title = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "title",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginNoticeEx).GetField("title", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginNoticeEx),
			Converter = null,
			Getter = (object obj) => ((LoginNoticeEx)obj).content,
			Setter = (object obj, string? value) =>
			{
				((LoginNoticeEx)obj).content = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "content",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginNoticeEx).GetField("content", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<string[]> propertyInfo3 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginNoticeEx),
			Converter = null,
			Getter = (object obj) => ((LoginNoticeEx)obj).whiteList,
			Setter = (object obj, string[]? value) =>
			{
				((LoginNoticeEx)obj).whiteList = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "whiteList",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginNoticeEx).GetField("whiteList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginNoticeEx),
			Converter = null,
			Getter = (object obj) => ((LoginNoticeEx)obj).startTimeMs,
			Setter = (object obj, double value) =>
			{
				((LoginNoticeEx)obj).startTimeMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "startTimeMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginNoticeEx).GetField("startTimeMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<double> propertyInfo5 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginNoticeEx),
			Converter = null,
			Getter = (object obj) => ((LoginNoticeEx)obj).endTimeMs,
			Setter = (object obj, double value) =>
			{
				((LoginNoticeEx)obj).endTimeMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "endTimeMs",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LoginNoticeEx).GetField("endTimeMs", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private JsonTypeInfo<Result> Create_Result(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Result> jsonTypeInfo))
		{
			JsonObjectInfoValues<Result> objectInfo = new JsonObjectInfoValues<Result>
			{
				ObjectCreator = () => new Result(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ResultPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Result).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ResultPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<ResultData> propertyInfo = new JsonPropertyInfoValues<ResultData>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Result),
			Converter = null,
			Getter = (object obj) => ((Result)obj).Data,
			Setter = (object obj, ResultData? value) =>
			{
				((Result)obj).Data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Data",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Result).GetField("Data", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		return array;
	}

	private JsonTypeInfo<ResultData> Create_ResultData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ResultData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ResultData> objectInfo = new JsonObjectInfoValues<ResultData>
			{
				ObjectCreator = () => new ResultData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ResultDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ResultData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ResultDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ResultData),
			Converter = null,
			Getter = (object obj) => ((ResultData)obj).ImageUrl,
			Setter = (object obj, string? value) =>
			{
				((ResultData)obj).ImageUrl = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ImageUrl",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ResultData).GetField("ImageUrl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<Dictionary<int, double>> Create_DictionaryInt32Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, double>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, double>>
			{
				ObjectCreator = () => new Dictionary<int, double>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, double>, int, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, double>> Create_DictionaryStringDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, double>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, double>>
			{
				ObjectCreator = () => new Dictionary<string, double>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, double>, string, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, IUdpRegion>> Create_DictionaryStringIUdpRegion(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, IUdpRegion>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, IUdpRegion>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, IUdpRegion>>
			{
				ObjectCreator = () => new Dictionary<string, IUdpRegion>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, IUdpRegion>, string, IUdpRegion>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, VulkanSettingConfig>> Create_DictionaryStringVulkanSettingConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, VulkanSettingConfig>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, VulkanSettingConfig>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, VulkanSettingConfig>>
			{
				ObjectCreator = () => new Dictionary<string, VulkanSettingConfig>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, VulkanSettingConfig>, string, VulkanSettingConfig>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, PatchManifestJson>> Create_DictionaryStringPatchManifestJson(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, PatchManifestJson>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, PatchManifestJson>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, PatchManifestJson>>
			{
				ObjectCreator = () => new Dictionary<string, PatchManifestJson>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, PatchManifestJson>, string, PatchManifestJson>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, VideoItem>> Create_DictionaryStringVideoItem(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, VideoItem>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, VideoItem>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, VideoItem>>
			{
				ObjectCreator = () => new Dictionary<string, VideoItem>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, VideoItem>, string, VideoItem>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, CsLinkEntry>> Create_DictionaryStringCsLinkEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, CsLinkEntry>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, CsLinkEntry>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, CsLinkEntry>>
			{
				ObjectCreator = () => new Dictionary<string, CsLinkEntry>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, CsLinkEntry>, string, CsLinkEntry>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, VersionItem>> Create_DictionaryStringVersionItem(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, VersionItem>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, VersionItem>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, VersionItem>>
			{
				ObjectCreator = () => new Dictionary<string, VersionItem>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, VersionItem>, string, VersionItem>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, object>> Create_DictionaryStringObject(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, object>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, object>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, object>>
			{
				ObjectCreator = () => new Dictionary<string, object>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, object>, string, object>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, string>> Create_DictionaryStringString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, string>>
			{
				ObjectCreator = () => new Dictionary<string, string>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, string>, string, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<NetHostInfo>> Create_ListNetHostInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NetHostInfo>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NetHostInfo>> collectionInfo = new JsonCollectionInfoValues<List<NetHostInfo>>
			{
				ObjectCreator = () => new List<NetHostInfo>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NetHostInfo>, NetHostInfo>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ICdnScoreFormula>> Create_ListICdnScoreFormula(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ICdnScoreFormula>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ICdnScoreFormula>> collectionInfo = new JsonCollectionInfoValues<List<ICdnScoreFormula>>
			{
				ObjectCreator = () => new List<ICdnScoreFormula>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ICdnScoreFormula>, ICdnScoreFormula>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ICdnScoreStep>> Create_ListICdnScoreStep(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ICdnScoreStep>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ICdnScoreStep>> collectionInfo = new JsonCollectionInfoValues<List<ICdnScoreStep>>
			{
				ObjectCreator = () => new List<ICdnScoreStep>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ICdnScoreStep>, ICdnScoreStep>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ICdnUrlData>> Create_ListICdnUrlData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ICdnUrlData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ICdnUrlData>> collectionInfo = new JsonCollectionInfoValues<List<ICdnUrlData>>
			{
				ObjectCreator = () => new List<ICdnUrlData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ICdnUrlData>, ICdnUrlData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<IGrayBoxItemConfig>> Create_ListIGrayBoxItemConfig(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<IGrayBoxItemConfig>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<IGrayBoxItemConfig>> collectionInfo = new JsonCollectionInfoValues<List<IGrayBoxItemConfig>>
			{
				ObjectCreator = () => new List<IGrayBoxItemConfig>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<IGrayBoxItemConfig>, IGrayBoxItemConfig>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ILoginServersData>> Create_ListILoginServersData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ILoginServersData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ILoginServersData>> collectionInfo = new JsonCollectionInfoValues<List<ILoginServersData>>
			{
				ObjectCreator = () => new List<ILoginServersData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ILoginServersData>, ILoginServersData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<IUdpProbe>> Create_ListIUdpProbe(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<IUdpProbe>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<IUdpProbe>> collectionInfo = new JsonCollectionInfoValues<List<IUdpProbe>>
			{
				ObjectCreator = () => new List<IUdpProbe>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<IUdpProbe>, IUdpProbe>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<MobileResCleanUpStateLogContentData>> Create_ListMobileResCleanUpStateLogContentData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<MobileResCleanUpStateLogContentData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<MobileResCleanUpStateLogContentData>> collectionInfo = new JsonCollectionInfoValues<List<MobileResCleanUpStateLogContentData>>
			{
				ObjectCreator = () => new List<MobileResCleanUpStateLogContentData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<MobileResCleanUpStateLogContentData>, MobileResCleanUpStateLogContentData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<IBlockDataContent>> Create_ListIBlockDataContent(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<IBlockDataContent>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<IBlockDataContent>> collectionInfo = new JsonCollectionInfoValues<List<IBlockDataContent>>
			{
				ObjectCreator = () => new List<IBlockDataContent>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<IBlockDataContent>, IBlockDataContent>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<IQueryGoodsResponseData>> Create_ListIQueryGoodsResponseData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<IQueryGoodsResponseData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<IQueryGoodsResponseData>> collectionInfo = new JsonCollectionInfoValues<List<IQueryGoodsResponseData>>
			{
				ObjectCreator = () => new List<IQueryGoodsResponseData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<IQueryGoodsResponseData>, IQueryGoodsResponseData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<UserRegionInfo>> Create_ListUserRegionInfo(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<UserRegionInfo>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<UserRegionInfo>> collectionInfo = new JsonCollectionInfoValues<List<UserRegionInfo>>
			{
				ObjectCreator = () => new List<UserRegionInfo>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<UserRegionInfo>, UserRegionInfo>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ResourcePackagePositionData>> Create_ListResourcePackagePositionData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ResourcePackagePositionData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ResourcePackagePositionData>> collectionInfo = new JsonCollectionInfoValues<List<ResourcePackagePositionData>>
			{
				ObjectCreator = () => new List<ResourcePackagePositionData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ResourcePackagePositionData>, ResourcePackagePositionData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<VersionItem>> Create_ListVersionItem(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<VersionItem>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<VersionItem>> collectionInfo = new JsonCollectionInfoValues<List<VersionItem>>
			{
				ObjectCreator = () => new List<VersionItem>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<VersionItem>, VersionItem>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<int>> Create_ListInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<int>> collectionInfo = new JsonCollectionInfoValues<List<int>>
			{
				ObjectCreator = () => new List<int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<int>, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<uint>> Create_ListUInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<uint>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<uint>> collectionInfo = new JsonCollectionInfoValues<List<uint>>
			{
				ObjectCreator = () => new List<uint>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<uint>, uint>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<JsonElement> Create_JsonElement(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JsonElement> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JsonElement>(options, JsonMetadataServices.JsonElementConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<JsonElement?> Create_NullableJsonElement(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<JsonElement?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<JsonElement>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<JsonElement?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int[]> Create_Int32Array(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<int[]> collectionInfo = new JsonCollectionInfoValues<int[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long?> Create_NullableInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<long>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<object> Create_Object(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<object> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<object>(options, JsonMetadataServices.ObjectConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> collectionInfo = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<uint> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<uint>(options, JsonMetadataServices.UInt32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public LauncherJsonSourceGenContext()
		: base(null)
	{
	}

	public LauncherJsonSourceGenContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	private static JsonConverter<TJsonMetadataType?> GetConverterForNullableProperty<TJsonMetadataType>(JsonConverter converter, JsonSerializerOptions options) where TJsonMetadataType : struct
	{
		if (converter.CanConvert(typeof(TJsonMetadataType?)))
		{
			return (JsonConverter<TJsonMetadataType?>)ExpandConverter(typeof(TJsonMetadataType?), converter, options, validateCanConvert: false);
		}
		converter = ExpandConverter(typeof(TJsonMetadataType), converter, options);
		return JsonMetadataServices.GetNullableConverter(JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, converter));
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(bool?))
		{
			return Create_NullableBoolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(float))
		{
			return Create_Single(options);
		}
		if (type == typeof(float?))
		{
			return Create_NullableSingle(options);
		}
		if (type == typeof(GatewayLatencyConfigVo))
		{
			return Create_GatewayLatencyConfigVo(options);
		}
		if (type == typeof(NetHostInfo))
		{
			return Create_NetHostInfo(options);
		}
		if (type == typeof(AppLinksLog))
		{
			return Create_AppLinksLog(options);
		}
		if (type == typeof(ClientFightConfigData))
		{
			return Create_ClientFightConfigData(options);
		}
		if (type == typeof(EntryJson))
		{
			return Create_EntryJson(options);
		}
		if (type == typeof(ICdnScoreCfg))
		{
			return Create_ICdnScoreCfg(options);
		}
		if (type == typeof(ICdnScoreFormula))
		{
			return Create_ICdnScoreFormula(options);
		}
		if (type == typeof(ICdnScoreStep))
		{
			return Create_ICdnScoreStep(options);
		}
		if (type == typeof(ICdnUrlData))
		{
			return Create_ICdnUrlData(options);
		}
		if (type == typeof(IEvalConfig))
		{
			return Create_IEvalConfig(options);
		}
		if (type == typeof(IEvalNetworkConfig))
		{
			return Create_IEvalNetworkConfig(options);
		}
		if (type == typeof(IGachaUrl))
		{
			return Create_IGachaUrl(options);
		}
		if (type == typeof(IGrayBoxConfig))
		{
			return Create_IGrayBoxConfig(options);
		}
		if (type == typeof(IGrayBoxItemConfig))
		{
			return Create_IGrayBoxItemConfig(options);
		}
		if (type == typeof(ILoginServersData))
		{
			return Create_ILoginServersData(options);
		}
		if (type == typeof(ILogReport))
		{
			return Create_ILogReport(options);
		}
		if (type == typeof(IPrivateServersData))
		{
			return Create_IPrivateServersData(options);
		}
		if (type == typeof(ITDConfig))
		{
			return Create_ITDConfig(options);
		}
		if (type == typeof(IUdpProbe))
		{
			return Create_IUdpProbe(options);
		}
		if (type == typeof(IUdpRegion))
		{
			return Create_IUdpRegion(options);
		}
		if (type == typeof(IUpdateUrl))
		{
			return Create_IUpdateUrl(options);
		}
		if (type == typeof(VulkanSettingConfig))
		{
			return Create_VulkanSettingConfig(options);
		}
		if (type == typeof(PatchManifest))
		{
			return Create_PatchManifest(options);
		}
		if (type == typeof(PatchManifestJson))
		{
			return Create_PatchManifestJson(options);
		}
		if (type == typeof(RemotePakMapConfig))
		{
			return Create_RemotePakMapConfig(options);
		}
		if (type == typeof(RemoteVideoConfig))
		{
			return Create_RemoteVideoConfig(options);
		}
		if (type == typeof(RemoteVideoConfigUpdateTime))
		{
			return Create_RemoteVideoConfigUpdateTime(options);
		}
		if (type == typeof(VideoItem))
		{
			return Create_VideoItem(options);
		}
		if (type == typeof(GameWindowStateData))
		{
			return Create_GameWindowStateData(options);
		}
		if (type == typeof(SdkCheckVersionEnd))
		{
			return Create_SdkCheckVersionEnd(options);
		}
		if (type == typeof(SdkCheckVersionFail))
		{
			return Create_SdkCheckVersionFail(options);
		}
		if (type == typeof(SdkCheckVersionStart))
		{
			return Create_SdkCheckVersionStart(options);
		}
		if (type == typeof(SdkLogoReportData))
		{
			return Create_SdkLogoReportData(options);
		}
		if (type == typeof(SdkReportData))
		{
			return Create_SdkReportData(options);
		}
		if (type == typeof(SdkResourceDownloadEnd))
		{
			return Create_SdkResourceDownloadEnd(options);
		}
		if (type == typeof(SdkResourceDownloadFail))
		{
			return Create_SdkResourceDownloadFail(options);
		}
		if (type == typeof(SdkResourceDownloadStart))
		{
			return Create_SdkResourceDownloadStart(options);
		}
		if (type == typeof(UserInfo))
		{
			return Create_UserInfo(options);
		}
		if (type == typeof(HotPatchLog))
		{
			return Create_HotPatchLog(options);
		}
		if (type == typeof(HotPatchLogData))
		{
			return Create_HotPatchLogData(options);
		}
		if (type == typeof(HotPatchLoginReport))
		{
			return Create_HotPatchLoginReport(options);
		}
		if (type == typeof(HotPatchLogResult))
		{
			return Create_HotPatchLogResult(options);
		}
		if (type == typeof(InitialMobileResCleanUpViewStateLog))
		{
			return Create_InitialMobileResCleanUpViewStateLog(options);
		}
		if (type == typeof(InitialResDownloadStateLog))
		{
			return Create_InitialResDownloadStateLog(options);
		}
		if (type == typeof(LauncherNetworkDetectionBaseLog))
		{
			return Create_LauncherNetworkDetectionBaseLog(options);
		}
		if (type == typeof(LauncherNetworkDetectionProgressLog))
		{
			return Create_LauncherNetworkDetectionProgressLog(options);
		}
		if (type == typeof(LauncherNetworkDetectionResultLog))
		{
			return Create_LauncherNetworkDetectionResultLog(options);
		}
		if (type == typeof(LauncherVersionFirstDownloadTypeLog))
		{
			return Create_LauncherVersionFirstDownloadTypeLog(options);
		}
		if (type == typeof(LoginLogEvent))
		{
			return Create_LoginLogEvent(options);
		}
		if (type == typeof(LoginLogEventDefine))
		{
			return Create_LoginLogEventDefine(options);
		}
		if (type == typeof(LoginProcessLink))
		{
			return Create_LoginProcessLink(options);
		}
		if (type == typeof(ILocalSendedSave))
		{
			return Create_ILocalSendedSave(options);
		}
		if (type == typeof(MobileResCleanUpFinishStateLog))
		{
			return Create_MobileResCleanUpFinishStateLog(options);
		}
		if (type == typeof(MobileResCleanUpStateLog))
		{
			return Create_MobileResCleanUpStateLog(options);
		}
		if (type == typeof(MobileResCleanUpStateLogContentData))
		{
			return Create_MobileResCleanUpStateLogContentData(options);
		}
		if (type == typeof(INetworkDetectionConfig))
		{
			return Create_INetworkDetectionConfig(options);
		}
		if (type == typeof(BilibiliParam))
		{
			return Create_BilibiliParam(options);
		}
		if (type == typeof(ClientSwitch))
		{
			return Create_ClientSwitch(options);
		}
		if (type == typeof(ClientUrl))
		{
			return Create_ClientUrl(options);
		}
		if (type == typeof(CsLinkEntry))
		{
			return Create_CsLinkEntry(options);
		}
		if (type == typeof(DouyinParam))
		{
			return Create_DouyinParam(options);
		}
		if (type == typeof(IBlockData))
		{
			return Create_IBlockData(options);
		}
		if (type == typeof(IBlockDataContent))
		{
			return Create_IBlockDataContent(options);
		}
		if (type == typeof(IBlockResponseData))
		{
			return Create_IBlockResponseData(options);
		}
		if (type == typeof(ICheckoutProductResponse))
		{
			return Create_ICheckoutProductResponse(options);
		}
		if (type == typeof(IConfigJson))
		{
			return Create_IConfigJson(options);
		}
		if (type == typeof(IConnectResponse))
		{
			return Create_IConnectResponse(options);
		}
		if (type == typeof(IConnectResponseData))
		{
			return Create_IConnectResponseData(options);
		}
		if (type == typeof(IGetAccessTokenResponse))
		{
			return Create_IGetAccessTokenResponse(options);
		}
		if (type == typeof(IGetAccessTokenResponseData))
		{
			return Create_IGetAccessTokenResponseData(options);
		}
		if (type == typeof(IIdTokenData))
		{
			return Create_IIdTokenData(options);
		}
		if (type == typeof(ILoginResponse))
		{
			return Create_ILoginResponse(options);
		}
		if (type == typeof(ILoginResponseData))
		{
			return Create_ILoginResponseData(options);
		}
		if (type == typeof(IPlatformData))
		{
			return Create_IPlatformData(options);
		}
		if (type == typeof(IPlatformReleaseData))
		{
			return Create_IPlatformReleaseData(options);
		}
		if (type == typeof(IQueryGoodsResponse))
		{
			return Create_IQueryGoodsResponse(options);
		}
		if (type == typeof(IQueryGoodsResponseData))
		{
			return Create_IQueryGoodsResponseData(options);
		}
		if (type == typeof(IRenewAccessTokenResponse))
		{
			return Create_IRenewAccessTokenResponse(options);
		}
		if (type == typeof(IRenewAccessTokenResponseData))
		{
			return Create_IRenewAccessTokenResponseData(options);
		}
		if (type == typeof(IReportResponse))
		{
			return Create_IReportResponse(options);
		}
		if (type == typeof(ISdkRequestEmailCodeResponse))
		{
			return Create_ISdkRequestEmailCodeResponse(options);
		}
		if (type == typeof(KujiequParam))
		{
			return Create_KujiequParam(options);
		}
		if (type == typeof(LoginElement))
		{
			return Create_LoginElement(options);
		}
		if (type == typeof(QQParam))
		{
			return Create_QQParam(options);
		}
		if (type == typeof(SdkPlatformConfig))
		{
			return Create_SdkPlatformConfig(options);
		}
		if (type == typeof(ShareSDKParam))
		{
			return Create_ShareSDKParam(options);
		}
		if (type == typeof(ThirdLogin))
		{
			return Create_ThirdLogin(options);
		}
		if (type == typeof(ThirdShareParams))
		{
			return Create_ThirdShareParams(options);
		}
		if (type == typeof(WeChatParam))
		{
			return Create_WeChatParam(options);
		}
		if (type == typeof(WeiboParam))
		{
			return Create_WeiboParam(options);
		}
		if (type == typeof(PreDownloadConfig))
		{
			return Create_PreDownloadConfig(options);
		}
		if (type == typeof(RemoteConfig))
		{
			return Create_RemoteConfig(options);
		}
		if (type == typeof(RemoteVersionConfig))
		{
			return Create_RemoteVersionConfig(options);
		}
		if (type == typeof(ResDownloadDeviceStorageState))
		{
			return Create_ResDownloadDeviceStorageState(options);
		}
		if (type == typeof(SdkGameLoadComplete))
		{
			return Create_SdkGameLoadComplete(options);
		}
		if (type == typeof(LoginPlayerInfo))
		{
			return Create_LoginPlayerInfo(options);
		}
		if (type == typeof(UserRegionInfo))
		{
			return Create_UserRegionInfo(options);
		}
		if (type == typeof(StorageAlertLog))
		{
			return Create_StorageAlertLog(options);
		}
		if (type == typeof(HttpSubPackageResult))
		{
			return Create_HttpSubPackageResult(options);
		}
		if (type == typeof(ResourcePackagePositionData))
		{
			return Create_ResourcePackagePositionData(options);
		}
		if (type == typeof(PakListConfig))
		{
			return Create_PakListConfig(options);
		}
		if (type == typeof(VersionItem))
		{
			return Create_VersionItem(options);
		}
		if (type == typeof(HttpResult))
		{
			return Create_HttpResult(options);
		}
		if (type == typeof(LoginNoticeEx))
		{
			return Create_LoginNoticeEx(options);
		}
		if (type == typeof(Result))
		{
			return Create_Result(options);
		}
		if (type == typeof(ResultData))
		{
			return Create_ResultData(options);
		}
		if (type == typeof(Dictionary<int, double>))
		{
			return Create_DictionaryInt32Double(options);
		}
		if (type == typeof(Dictionary<string, double>))
		{
			return Create_DictionaryStringDouble(options);
		}
		if (type == typeof(Dictionary<string, IUdpRegion>))
		{
			return Create_DictionaryStringIUdpRegion(options);
		}
		if (type == typeof(Dictionary<string, VulkanSettingConfig>))
		{
			return Create_DictionaryStringVulkanSettingConfig(options);
		}
		if (type == typeof(Dictionary<string, PatchManifestJson>))
		{
			return Create_DictionaryStringPatchManifestJson(options);
		}
		if (type == typeof(Dictionary<string, VideoItem>))
		{
			return Create_DictionaryStringVideoItem(options);
		}
		if (type == typeof(Dictionary<string, CsLinkEntry>))
		{
			return Create_DictionaryStringCsLinkEntry(options);
		}
		if (type == typeof(Dictionary<string, VersionItem>))
		{
			return Create_DictionaryStringVersionItem(options);
		}
		if (type == typeof(Dictionary<string, object>))
		{
			return Create_DictionaryStringObject(options);
		}
		if (type == typeof(Dictionary<string, string>))
		{
			return Create_DictionaryStringString(options);
		}
		if (type == typeof(List<NetHostInfo>))
		{
			return Create_ListNetHostInfo(options);
		}
		if (type == typeof(List<ICdnScoreFormula>))
		{
			return Create_ListICdnScoreFormula(options);
		}
		if (type == typeof(List<ICdnScoreStep>))
		{
			return Create_ListICdnScoreStep(options);
		}
		if (type == typeof(List<ICdnUrlData>))
		{
			return Create_ListICdnUrlData(options);
		}
		if (type == typeof(List<IGrayBoxItemConfig>))
		{
			return Create_ListIGrayBoxItemConfig(options);
		}
		if (type == typeof(List<ILoginServersData>))
		{
			return Create_ListILoginServersData(options);
		}
		if (type == typeof(List<IUdpProbe>))
		{
			return Create_ListIUdpProbe(options);
		}
		if (type == typeof(List<MobileResCleanUpStateLogContentData>))
		{
			return Create_ListMobileResCleanUpStateLogContentData(options);
		}
		if (type == typeof(List<IBlockDataContent>))
		{
			return Create_ListIBlockDataContent(options);
		}
		if (type == typeof(List<IQueryGoodsResponseData>))
		{
			return Create_ListIQueryGoodsResponseData(options);
		}
		if (type == typeof(List<UserRegionInfo>))
		{
			return Create_ListUserRegionInfo(options);
		}
		if (type == typeof(List<ResourcePackagePositionData>))
		{
			return Create_ListResourcePackagePositionData(options);
		}
		if (type == typeof(List<VersionItem>))
		{
			return Create_ListVersionItem(options);
		}
		if (type == typeof(List<int>))
		{
			return Create_ListInt32(options);
		}
		if (type == typeof(List<string>))
		{
			return Create_ListString(options);
		}
		if (type == typeof(List<uint>))
		{
			return Create_ListUInt32(options);
		}
		if (type == typeof(JsonElement))
		{
			return Create_JsonElement(options);
		}
		if (type == typeof(JsonElement?))
		{
			return Create_NullableJsonElement(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(int[]))
		{
			return Create_Int32Array(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(long?))
		{
			return Create_NullableInt64(options);
		}
		if (type == typeof(object))
		{
			return Create_Object(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		return null;
	}
}
