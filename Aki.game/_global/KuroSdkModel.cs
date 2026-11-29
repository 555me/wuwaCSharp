using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class KuroSdkModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetSdkBlockUserMap_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, bool>> _003C_003Et__builder;

		public KuroSdkModel _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkModel kuroSdkModel = _003C_003E4__this;
			Dictionary<string, bool> sdkBlockUserMap;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (!kuroSdkModel.GetSdkBlockUserState)
				{
					val = KuroSdkController.Instance.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetSdkBlockUserMap_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				sdkBlockUserMap = kuroSdkModel.SdkBlockUserMap;
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
				sdkBlockUserMap = kuroSdkModel.SdkBlockUserMap;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(sdkBlockUserMap);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSdkTrophyInfo_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroSdkModel _003C_003E4__this;

		private Awaiter<List<ISdkTrophyInfo>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkModel CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter<List<ISdkTrophyInfo>> val;
				if (num != 0)
				{
					IReadOnlyList<Achievement> configList = ConfigAchievementAll.GetConfigList(true);
					int num2 = 0;
					if (configList != null)
					{
						IEnumerator<Achievement> enumerator = configList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								Achievement current = enumerator.Current;
								if (current.ThirdPartyTrophyId >= 0)
								{
									num2++;
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkTrophyInfo(0, num2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISdkTrophyInfo>>, _003CInitSdkTrophyInfo_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<ISdkTrophyInfo> result = val.GetResult();
				CS_0024_003C_003E8__locals2.SdkTrophyInfoMap = new Dictionary<string, ISdkTrophyInfo>();
				result?.ForEach((ISdkTrophyInfo value) =>
				{
					CS_0024_003C_003E8__locals2.SdkTrophyInfoMap.Add(value.TrophyId, value);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string LAGUSANSBOLD = "LaguSansBold.otf";

	private const string MOTOYTA = "MotoyaAporoStdW5.otf";

	private const string SUITEBOLD = "SUITE-Bold.otf";

	private const string H7GBKHEAVY = "H7GBKHeavy.TTF";

	private const string KANIT = "Kanit-Medium.ttf";

	private const string DEFAULTEMPTY = " ";

	public bool ReportedInitState;

	private FBasicInfo? BaseInfo;

	private readonly Dictionary<string, QueryProductSt> QueryProductInfoMap;

	private Dictionary<string, ISdkTrophyInfo> SdkTrophyInfoMap;

	public bool CanUseSdk;

	public string CurrentPayItemName;

	public bool SdkGetFocusState;

	public Dictionary<string, bool> SdkBlockUserMap;

	private bool GetSdkBlockUserState;

	public bool PlayStationPlayOnlyState;

	public bool XboxPlayOnlyState;

	public string? UserId;

	public string? OnlineId;

	private int CurrentProgressActivityIndex;

	private PlayStationActivityConfig[]? ProgressActivityList;

	public string? AccountId;

	public string CurrentPayingOrderId;

	public bool NeedOpenReviewState;

	public int ReviewDelay;

	public int CurrentReviewId;

	public bool NeedReviewConfirmBox;

	public CustomPromise<bool>? QueryPromise;

	private PostWebViewEntryPointData? EntryPointData;

	private IntroductionData? IntroductionData;

	public bool NoticeRedDotState;

	public string NoticeSign;

	public string GmIntroductionLink = "";

	public bool IntroductionNoticeState;

	private readonly List<string> CurrentOpeningStaticActivityList = new List<string>();

	private readonly Dictionary<int, bool> PlayerChatPermissionMap = new Dictionary<int, bool>();

	private static KuroSdkModel? _Instance;

	public static KuroSdkModel Instance => _Instance;

	public KuroSdkModel()
	{
		ReportedInitState = false;
		QueryProductInfoMap = new Dictionary<string, QueryProductSt>();
		SdkTrophyInfoMap = new Dictionary<string, ISdkTrophyInfo>();
		CanUseSdk = false;
		CurrentPayItemName = "";
		SdkGetFocusState = false;
		SdkBlockUserMap = new Dictionary<string, bool>();
		GetSdkBlockUserState = false;
		PlayStationPlayOnlyState = false;
		CurrentProgressActivityIndex = -1;
		CurrentPayingOrderId = "";
		NeedOpenReviewState = false;
		ReviewDelay = 0;
		CurrentReviewId = 0;
		NeedReviewConfirmBox = false;
		NoticeRedDotState = false;
		NoticeSign = "1";
	}

	protected override bool OnInit()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CanUseSdk = UKuroStaticLibrary.IsModuleLoaded("KuroSDK") && BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		KuroSdkReport.Instance.Init();
		InitSdkTrophyInfo();
		InitProgressActivityList();
		return true;
	}

	public void OnGetSdkBlockUserMap(Dictionary<string, bool> blockUserMap)
	{
		SdkBlockUserMap = blockUserMap;
		GetSdkBlockUserState = true;
	}

	[AsyncStateMachine(typeof(_003CGetSdkBlockUserMap_003Ed__38))]
	public UniTask<Dictionary<string, bool>> GetSdkBlockUserMap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkBlockUserMap_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, bool>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkBlockUserMap_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSdkTrophyInfo_003Ed__39))]
	private UniTask InitSdkTrophyInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSdkTrophyInfo_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSdkTrophyInfo_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Dictionary<string, ISdkTrophyInfo> GetSdkTrophyInfo()
	{
		return SdkTrophyInfoMap;
	}

	public void InitProgressActivityList()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PlayStationActivityConfig> configList = ConfigPlayStationActivityConfigAll.GetConfigList(true);
		if (configList != null && configList.Count != 0)
		{
			int count = configList.Count;
			ProgressActivityList = new PlayStationActivityConfig[count];
			for (int i = 0; i < count; i++)
			{
				ProgressActivityList[i] = configList[i];
			}
		}
	}

	public void UpdateActivityProgress(int currentFinishQuestId = 0)
	{
		bool flag = false;
		int nextProgressActivityQuestId = GetNextProgressActivityQuestId();
		if (currentFinishQuestId == 0 || (currentFinishQuestId != 0 && currentFinishQuestId == nextProgressActivityQuestId))
		{
			flag = true;
		}
		bool flag2 = false;
		if (flag)
		{
			int currentProgressActivityIndex = CurrentProgressActivityIndex;
			flag2 = UpdateDynamicActivityProgress(currentProgressActivityIndex);
		}
		bool flag3 = UpdateStaticActivityProgress();
		if (flag2 | flag3)
		{
			UpdateActivityAvailability();
		}
	}

	private bool UpdateStaticActivityProgress()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PlayStationStaticActivity> configList = ConfigPlayStationStaticActivityAll.GetConfigList(true);
		if (configList == null || configList.Count == 0)
		{
			return false;
		}
		bool result = false;
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (PlayStationStaticActivity item in configList)
		{
			PlayStationStaticActivity current = item;
			if (instance.CheckQuestFinished(current.QuestId) && !CurrentOpeningStaticActivityList.Contains(current.ActivityStringId))
			{
				platformSdk.StartActivity(current.ActivityStringId);
				if (!CurrentOpeningStaticActivityList.Contains(current.ActivityStringId))
				{
					CurrentOpeningStaticActivityList.Add(current.ActivityStringId);
					result = true;
				}
			}
		}
		return result;
	}

	private bool UpdateDynamicActivityProgress(int oldCurrentProgressActivityIndex)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (ProgressActivityList == null || ProgressActivityList.Length == 0)
		{
			return false;
		}
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (CurrentProgressActivityIndex < 0)
		{
			CurrentProgressActivityIndex = 0;
			platformSdk.StartActivity(ProgressActivityList[0].ActivityStringId);
		}
		if (CurrentProgressActivityIndex >= ProgressActivityList.Length - 1)
		{
			return oldCurrentProgressActivityIndex != CurrentProgressActivityIndex;
		}
		int num = ProgressActivityList.Length;
		QuestNewModel instance = QuestNewModel.Instance;
		int num2 = CurrentProgressActivityIndex;
		for (int i = num2 + 1; i < num; i++)
		{
			PlayStationActivityConfig val = ProgressActivityList[num2];
			PlayStationActivityConfig val2 = ProgressActivityList[i];
			if (val2.QuestId != 0 && !instance.CheckQuestFinished(val2.QuestId))
			{
				break;
			}
			platformSdk.EndActivity(val.ActivityStringId);
			platformSdk.StartActivity(val2.ActivityStringId);
			CurrentProgressActivityIndex = i;
			num2++;
		}
		return oldCurrentProgressActivityIndex != CurrentProgressActivityIndex;
	}

	public void UpdateActivityAvailability()
	{
		if (ProgressActivityList == null || CurrentProgressActivityIndex < 0 || CurrentProgressActivityIndex >= ProgressActivityList.Length)
		{
			return;
		}
		TArray<string> val = new TArray<string>();
		TArray<string> val2 = new TArray<string>();
		for (int i = 0; i < ProgressActivityList.Length; i++)
		{
			if (i == CurrentProgressActivityIndex)
			{
				val.Add(ProgressActivityList[i].ActivityStringId);
				continue;
			}
			string activityStringId = ProgressActivityList[i].ActivityStringId;
			if (!CurrentOpeningStaticActivityList.Contains(activityStringId))
			{
				val2.Add(activityStringId);
			}
		}
		foreach (string currentOpeningStaticActivity in CurrentOpeningStaticActivityList)
		{
			if (!val.Contains(currentOpeningStaticActivity))
			{
				val.Add(currentOpeningStaticActivity);
			}
		}
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ChangeActivityAvailability(val, val2);
	}

	public int GetNextProgressActivityQuestId()
	{
		if (ProgressActivityList == null || CurrentProgressActivityIndex < 0 || CurrentProgressActivityIndex + 1 >= ProgressActivityList.Length)
		{
			return -1;
		}
		return ProgressActivityList[CurrentProgressActivityIndex + 1].QuestId;
	}

	public void OnQueryProductInfo(QueryProductSt[]? data)
	{
		if (data != null)
		{
			foreach (QueryProductSt queryProductSt in data)
			{
				if (queryProductSt.GoodId != null)
				{
					QueryProductInfoMap[queryProductSt.GoodId] = queryProductSt;
				}
			}
		}
		QueryPromise?.SetResult(true);
		QueryPromise = null;
	}

	public string GetQueryProductCurrency(string payId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return "";
		}
		Nullable payConf = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
		if (payConf.HasValue)
		{
			Dictionary<string, QueryProductSt> queryProductInfoMap = QueryProductInfoMap;
			Pay value = payConf.Value;
			if (queryProductInfoMap.TryGetValue(value.ProductId, out QueryProductSt value2) && !string.IsNullOrEmpty(value2.Currency))
			{
				return value2.Currency;
			}
		}
		return "";
	}

	public float GetQueryProductPrice(string payId)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Pay val;
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			Nullable payConf = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
			object obj;
			if (!payConf.HasValue)
			{
				obj = null;
			}
			else
			{
				val = payConf.GetValueOrDefault();
				obj = val.ProductId;
			}
			string text = (string)obj;
			DisplayProductInfo productInfoByGoodsId = PayItemModel.Instance.GetProductInfoByGoodsId(text ?? "");
			if (productInfoByGoodsId != null && productInfoByGoodsId.Price != null && float.TryParse(productInfoByGoodsId.Price, out var result))
			{
				return result;
			}
			return 0f;
		}
		Nullable payConf2 = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
		if (payConf2.HasValue)
		{
			Dictionary<string, QueryProductSt> queryProductInfoMap = QueryProductInfoMap;
			val = payConf2.Value;
			if (queryProductInfoMap.TryGetValue(val.ProductId, out QueryProductSt value) && value.Price.HasValue)
			{
				return value.Price.Value;
			}
		}
		return 0f;
	}

	public string? GetQueryProductShowPrice(string payId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Pay val;
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			Nullable payConf = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
			object obj;
			if (!payConf.HasValue)
			{
				obj = null;
			}
			else
			{
				val = payConf.GetValueOrDefault();
				obj = val.ProductId;
			}
			string goodsId = (string)obj;
			DisplayProductInfo productInfoByGoodsId = PayItemModel.Instance.GetProductInfoByGoodsId(goodsId);
			if (productInfoByGoodsId != null)
			{
				return productInfoByGoodsId.Price;
			}
			if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfShowDefaultPrice())
			{
				return " ";
			}
			return null;
		}
		Nullable payConf2 = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
		if (payConf2.HasValue)
		{
			Dictionary<string, QueryProductSt> queryProductInfoMap = QueryProductInfoMap;
			val = payConf2.Value;
			if (queryProductInfoMap.TryGetValue(val.ProductId, out QueryProductSt value) && !string.IsNullOrEmpty(value.Currency) && value.Price.HasValue && value.Price != 0f)
			{
				string? currency = value.Currency;
				float? price = value.Price;
				return currency + price;
			}
		}
		return null;
	}

	public string? GetQueryProductName(string payId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable payConf = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
		if (payConf.HasValue)
		{
			Dictionary<string, QueryProductSt> queryProductInfoMap = QueryProductInfoMap;
			Pay value = payConf.Value;
			if (queryProductInfoMap.TryGetValue(value.ProductId, out QueryProductSt value2))
			{
				return value2.Name;
			}
		}
		return null;
	}

	public string? GetQueryProductDesc(string payId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable payConf = PayItemConfig.Instance.GetPayConf(int.Parse(payId));
		if (payConf.HasValue)
		{
			Dictionary<string, QueryProductSt> queryProductInfoMap = QueryProductInfoMap;
			Pay value = payConf.Value;
			if (queryProductInfoMap.TryGetValue(value.ProductId, out QueryProductSt value2))
			{
				return value2.Desc;
			}
		}
		return null;
	}

	public FBasicInfo? GetBasicInfo()
	{
		if (CanUseSdk)
		{
			FBasicInfo? baseInfo = BaseInfo;
			if (baseInfo != null && baseInfo.bIsValid)
			{
				return BaseInfo;
			}
			BaseInfo = UKuroSDKManager.GetBasicInfo();
			return BaseInfo;
		}
		return null;
	}

	public string GetDeviceFontAsset()
	{
		string fontAsset = GetFontAsset();
		return GetFontPlatformName(fontAsset);
	}

	public string GetFontAsset()
	{
		return LanguageSystem.Instance.PackageLanguage switch
		{
			"en" => "LaguSansBold.otf", 
			"ja" => "MotoyaAporoStdW5.otf", 
			"ko" => "SUITE-Bold.otf", 
			"ru" => "LaguSansBold.otf", 
			"de" => "LaguSansBold.otf", 
			"es" => "LaguSansBold.otf", 
			"pt" => "LaguSansBold.otf", 
			"id" => "LaguSansBold.otf", 
			"fr" => "LaguSansBold.otf", 
			"vi" => "LaguSansBold.otf", 
			"th" => "Kanit-Medium.ttf", 
			_ => "H7GBKHeavy.TTF", 
		};
	}

	private string GetFontPlatformName(string source)
	{
		if (Platform.Instance.IsIOSPlatform() || Platform.Instance.IsMacPlatform())
		{
			return source switch
			{
				"LaguSansBold.otf" => "LaguSans-Bold.otf", 
				"H7GBKHeavy.TTF" => "ARFangXinShuH7GBK-Heavy.TTF", 
				"MotoyaAporoStdW5.otf" => "MotoyaAporoStd-W5.otf", 
				"SUITE-Bold.otf" => "SUITE-Bold.otf", 
				"Kanit-Medium.ttf" => "Kanit-Medium.ttf", 
				_ => source, 
			};
		}
		return source;
	}

	public string GetCurrentFontName()
	{
		return GetFontAsset() switch
		{
			"LaguSansBold.otf" => "Lagu Sans", 
			"H7GBKHeavy.TTF" => "文鼎方新书H7GBK_H", 
			"MotoyaAporoStdW5.otf" => "Motoya Aporo Std W5", 
			"SUITE-Bold.otf" => "SUITE", 
			"Kanit-Medium.ttf" => "Kanit Medium", 
			_ => "文鼎方新书H7GBK_H", 
		};
	}

	public void OnSdkFocusChange(bool sdkGetFocusState)
	{
		SdkGetFocusState = sdkGetFocusState;
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "OnSdkFocusChange", new ReadOnlySpan<(string, object)>(("state", (object)sdkGetFocusState)));
		if (SdkGetFocusState)
		{
			UiNavigationGlobalData.AddBlockListenerFocusTag("SdkFocus");
		}
		else
		{
			UiNavigationGlobalData.DeleteBlockListenerFocusTag("SdkFocus");
		}
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.Emit(EEventName.OnSdkFocusStateChange, SdkGetFocusState);
	}

	public bool GetSdkFocusState()
	{
		return SdkGetFocusState;
	}

	public void SetPlayStationPlayOnlyState(bool state)
	{
		PlayStationPlayOnlyState = state;
		KuroSdkController.Instance.SetPlayOnly(state);
		EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.PlayStationOnly);
	}

	public void SetXboxPlayOnlyState(bool state)
	{
		XboxPlayOnlyState = state;
		KuroSdkController.Instance.SetPlayOnly(state);
		EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.XboxOnly);
	}

	public string? GetSdkPackageId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetProductId();
		}
		return KuroSdkController.Instance.GetPackageId();
	}

	public void SetEntryPointData(PostWebViewEntryPointData? data)
	{
		EntryPointData = data;
	}

	public PostWebViewEntryPointData? GetEntryPointData()
	{
		return EntryPointData;
	}

	public void SetIntroductionData(IntroductionData? data)
	{
		IntroductionData = data;
		RefreshIntroductionRedDotState();
	}

	public IntroductionData? GetIntroductionData()
	{
		return IntroductionData;
	}

	private void RefreshIntroductionRedDotState()
	{
		string? s = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)18) as ServerStorageString).Get() ?? "";
		long result = 0L;
		long.TryParse(s, out result);
		if (IntroductionData != null && IntroductionData.version != result)
		{
			IntroductionNoticeState = true;
		}
		else
		{
			IntroductionNoticeState = false;
		}
		EventSystem.Instance.Emit(EEventName.SdkIntroductionRedPointRefresh);
	}

	public void SaveCurrentClickIntroductionVersion()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)18) as ServerStorageString).Set((IntroductionData != null) ? IntroductionData.version.ToString() : "");
		IntroductionNoticeState = false;
		EventSystem.Instance.Emit(EEventName.SdkIntroductionRedPointRefresh);
	}

	public int GetNoticePlatformId()
	{
		if (Platform.Instance.IsAndroidPlatform())
		{
			return 2;
		}
		if (Platform.Instance.IsIOSPlatform())
		{
			return 3;
		}
		if (Platform.Instance.IsPs5Platform())
		{
			return 4;
		}
		if (Platform.Instance.IsMacPlatform())
		{
			return 5;
		}
		return 1;
	}

	public NoticeContentData[] FilterCurrentNeedShowNoticeContent(NoticeData source, string roleId)
	{
		List<NoticeContentData> list = new List<NoticeContentData>();
		string channelId = KuroSdkController.Instance.GetChannelId();
		NoticeContentData[] game = source.game;
		NoticeContentData[] activity = source.activity;
		List<NoticeContentData> list2 = new List<NoticeContentData>();
		list2.AddRange(game);
		list2.AddRange(activity);
		int noticePlatformId = GetNoticePlatformId();
		foreach (NoticeContentData item in list2)
		{
			bool flag = roleId != "0";
			if (CheckNoticeContentInValidTime(item) && CheckNoticeContentInWhiteList(item, roleId) && (item.permanent != 0 || flag) && CheckNoticeContentInChannel(item, channelId) && CheckNoticeContentInPlatform(item, noticePlatformId))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	private bool CheckNoticeContentInValidTime(NoticeContentData data)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = data.startTimeMs / 1000.0;
		double num2 = data.endTimeMs / 1000.0;
		if (serverTime >= num)
		{
			return serverTime <= num2;
		}
		return false;
	}

	private bool CheckNoticeContentInWhiteList(NoticeContentData data, string roleId)
	{
		bool result = true;
		if (data.whiteList.Length != 0)
		{
			int[] whiteList = data.whiteList;
			for (int i = 0; i < whiteList.Length; i++)
			{
				if (whiteList[i] == int.Parse(roleId))
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	private bool CheckNoticeContentInChannel(NoticeContentData data, string channelId)
	{
		bool result = true;
		if (data.channel.Length != 0)
		{
			string[] channel = data.channel;
			for (int i = 0; i < channel.Length; i++)
			{
				if (channel[i] == channelId)
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	private bool CheckNoticeContentInPlatform(NoticeContentData data, int platformId)
	{
		bool result = true;
		if (data.platform.Length != 0)
		{
			int[] platform = data.platform;
			for (int i = 0; i < platform.Length; i++)
			{
				if (platform[i] == platformId)
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	public string GetNoticeContentUrl(int currentIndex)
	{
		if (Instance.GetEntryPointData() == null)
		{
			return "";
		}
		PostWebViewEntryPointData entryPointData = Instance.GetEntryPointData();
		if (currentIndex >= entryPointData.contentUrl.Length)
		{
			return entryPointData.contentUrl[currentIndex - 1];
		}
		return entryPointData.contentUrl[currentIndex];
	}

	public string GetQueryNoticeReadStateUrl(int currentIndex = 0)
	{
		if (Instance.GetEntryPointData() == null)
		{
			return "";
		}
		string apiUrl = GetApiUrl(currentIndex);
		string value = ((!PlayerInfoModel.Instance.GetId().HasValue) ? "0" : PlayerInfoModel.Instance.GetId().ToString());
		string noticeSign = Instance.NoticeSign;
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		return $"{apiUrl}/notice/read-ids/list?uid={value}&sign={noticeSign}&serverId={currentLoginServerId}";
	}

	public string GetEntryPointUrl()
	{
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		return $"{PublicUtil.Instance.GetNoticeBaseUrl()}/gamenotice/{PublicUtil.Instance.GetGameId()}/{currentLoginServerId}/entrypoint.json";
	}

	private string GetNoticePreUrl(int currentIndex = 0)
	{
		if (Instance.GetEntryPointData() == null)
		{
			return "";
		}
		PostWebViewEntryPointData entryPointData = Instance.GetEntryPointData();
		if (currentIndex >= entryPointData.h5AppUrl.Length)
		{
			return entryPointData.h5AppUrl[currentIndex - 1];
		}
		return entryPointData.h5AppUrl[currentIndex];
	}

	public string GetPlatformStr()
	{
		if (Platform.Instance.IsAndroidPlatform())
		{
			return "Android";
		}
		if (Platform.Instance.IsIOSPlatform())
		{
			return "iOS";
		}
		if (Platform.Instance.IsMacPlatform())
		{
			return "Mac";
		}
		if (Platform.Instance.IsPs5Platform())
		{
			return "PS5";
		}
		if (Platform.Instance.IsXSXPlatform())
		{
			return "XSX";
		}
		if (Platform.Instance.IsWinGDKPlatform())
		{
			return "WinGDK";
		}
		if (Platform.Instance.IsOpenHarmonyPlatform())
		{
			return "OpenHarmony";
		}
		return "PC";
	}

	public string GetNoticeUrl(int currentIndex = 0, EOpenNoticeStage stage = EOpenNoticeStage.Normal)
	{
		string noticePreUrl = GetNoticePreUrl(currentIndex);
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		string deviceDid = KuroSdkController.Instance.GetDeviceDid();
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		string value = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		string gameId = PublicUtil.Instance.GetGameId();
		string channelId = KuroSdkController.Instance.GetChannelId();
		string platformStr = GetPlatformStr();
		string noticeSign = Instance.NoticeSign;
		string value2 = UKuroStaticLibrary.Base64Encode(PublicUtil.Instance.GetPublicInfo());
		string value3;
		string value4;
		if (stage == EOpenNoticeStage.BeforeLogin)
		{
			value3 = "before_login";
			value4 = "1000000000";
		}
		else
		{
			value3 = LoginModel.Instance.GetSdkLoginInfo()?.Uid ?? "";
			value4 = ((!instance.GetId().HasValue) ? "0" : instance.GetId().ToString());
		}
		return $"{noticePreUrl}?server_id={currentLoginServerId}&lang={packageLanguage}&did={deviceDid}&role_id={value4}&svr_area={value}&game_id={gameId}&channel={channelId}&platform={platformStr}&user_id={value3}&sign={noticeSign}&login_info={value2}";
	}

	public string GetQueryNoticeRedDotStateUrl(int currentIndex = 0)
	{
		if (Instance.GetEntryPointData() == null)
		{
			return "";
		}
		string apiUrl = GetApiUrl(currentIndex);
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		string value = ((!PlayerInfoModel.Instance.GetId().HasValue) ? "0" : PlayerInfoModel.Instance.GetId().ToString());
		string noticeSign = Instance.NoticeSign;
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		string channelId = KuroSdkController.Instance.GetChannelId();
		string platformStr = GetPlatformStr();
		string gameId = PublicUtil.Instance.GetGameId();
		string value2 = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		return $"{apiUrl}/notice/red-dot/get?uid={value}&sign={noticeSign}&serverId={currentLoginServerId}&language={packageLanguage}&channel={channelId}&platform={platformStr}&gameId={gameId}&svrArea={value2}";
	}

	private string GetApiUrl(int currentIndex = 0)
	{
		PostWebViewEntryPointData entryPointData = Instance.GetEntryPointData();
		if (entryPointData == null)
		{
			return "";
		}
		if (entryPointData.apiUrls != null && entryPointData.apiUrls.Length != 0)
		{
			int num = ((currentIndex < entryPointData.apiUrls.Length) ? currentIndex : (entryPointData.apiUrls.Length - 1));
			return entryPointData.apiUrls[num];
		}
		return entryPointData.apiUrl;
	}

	public string GetIntroductionVersionUrl()
	{
		string text = "";
		if (GmIntroductionLink != "")
		{
			text = GmIntroductionLink;
		}
		if (text == "")
		{
			text = ((!KuroSdkController.Instance.GetIfGlobalSdk()) ? CommonConfig.Instance.GetGuideMainlandLinkUrl() : CommonConfig.Instance.GetGuideOverseaLinkUrl());
		}
		return text + "/introduction/redot.json";
	}

	public void OnMatchTeamNotify(MatchTeamInfo matchTeamInfo)
	{
		foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
		{
			if (!string.IsNullOrEmpty(playerInfo.XboxOnlineId))
			{
				RefreshPlayerChatPermission(playerInfo.PlayerId, playerInfo.XboxOnlineId);
			}
		}
	}

	public void RefreshPlayerChatPermissionByPlayerDetails(PlayerDetails playerDetails)
	{
		if (!string.IsNullOrEmpty(playerDetails.XboxUserId))
		{
			RefreshPlayerChatPermission(playerDetails.PlayerId, playerDetails.XboxUserId);
		}
	}

	public void RefreshPlayerChatPermission(int playerId, string userId)
	{
		KuroSdkController.Instance.CheckPermission(userId, ESdkPermission.CommunicateUsingText, (bool result) =>
		{
			PlayerChatPermissionMap[playerId] = result;
		});
	}

	public bool GetPlayerChatPermission(int playerId)
	{
		return PlayerChatPermissionMap.GetValueOrDefault(playerId, defaultValue: true);
	}

	public EXboxMultiplayerActivityJoinRestriction GetRoomRestriction()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EPlayStationJoinAble gameJoinTypeToPlayStationJoinType = OnlineModel.Instance.GetGameJoinTypeToPlayStationJoinType();
		EXboxMultiplayerActivityJoinRestriction val = (EXboxMultiplayerActivityJoinRestriction)2;
		return gameJoinTypeToPlayStationJoinType switch
		{
			EPlayStationJoinAble.Anyone => (EXboxMultiplayerActivityJoinRestriction)0, 
			EPlayStationJoinAble.Friends => (EXboxMultiplayerActivityJoinRestriction)2, 
			EPlayStationJoinAble.NoOne => (EXboxMultiplayerActivityJoinRestriction)1, 
			_ => (EXboxMultiplayerActivityJoinRestriction)2, 
		};
	}

	public static KuroSdkModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new KuroSdkModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroSdkModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
