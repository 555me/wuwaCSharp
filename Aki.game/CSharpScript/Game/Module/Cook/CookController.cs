using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Cook;

[Controller(0)]
public class CookController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendCookingDataRequestAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CookController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookController cookController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					CookingDataRequest val = CookingDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20107, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendCookingDataRequestAsync_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CookingDataResponse val3 = (CookingDataResponse)val2.GetResult();
				if ((int)val3.Code == 0)
				{
					cookController.HandleCookingProtocolResponse(val3);
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 29974, null, showToScreen: true, isShowErrorCode: false);
					if (UiManager.Instance.IsViewShow(EUiViewName.CookRootView))
					{
						UiManager.Instance.CloseView(EUiViewName.CookRootView);
					}
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CShowFixCookView_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CookController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookController cookController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CookController cookController2 = _003C_003E4__this;
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.UnlockCook);
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("UnlockTitle"), (string)null);
					confirmBoxDataNew.SetTitle(localTextNew);
					CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(cookController.GetCurrentFixId());
					string localText = CookConfig.Instance.GetLocalText(cookFixToolById.Description);
					int num2 = 0;
					string text = "";
					Dictionary<int, int>.Enumerator enumerator = cookFixToolById.Items().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							num2 = current.Value;
							Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(current.Key);
							CookConfig instance = CookConfig.Instance;
							ItemInfo value = config.Value;
							text = instance.GetLocalText(value.Name);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					confirmBoxDataNew.SetTextArgs(num2.ToString(), text, localText);
					bool value2 = cookController.CheckCanFix();
					confirmBoxDataNew.InteractionMap.Add(2, value2);
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					CookFixTool cookFixToolById2 = CookConfig.Instance.GetCookFixToolById(cookController.GetCurrentFixId());
					enumerator = cookFixToolById2.Items().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current2 = enumerator.Current;
							int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(current2.Key);
							dictionary.Add(current2.Key, itemCountByConfigId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					confirmBoxDataNew.ItemIdMap = dictionary;
					confirmBoxDataNew.FunctionMap.Add(2, () =>
					{
						cookController2.SendFixToolRequest(cookController2.GetCurrentFixId(), cookController2.GetCurrentEntityId().Value);
					});
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					confirmBoxDataNew.FinishOpenFunction = (bool isSuccess, int _) =>
					{
						customPromise.SetResult(isSuccess);
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowFixCookView_003Ed__51>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public int CookCoinId;

	private TimerHandle? CookDisplayTimerId;

	public bool IsPlayingSuccessDisplay;

	public bool IsPlayingFailDisplay;

	private Action? OnCookSuccessFinished;

	private Action? OnCookFailFinished;

	private static CookController? _Instance;

	public static CookController Instance => _Instance;

	protected override bool OnInit()
	{
		CookCoinId = ConfigCommonParamById.GetIntConfig("CookCost") ?? (-1);
		return ((ControllerBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		ClearCookDisplay();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearCookDisplay();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, UpdateCookRoleItemDataList);
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, ShowCookStudy);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ActiveRole, (Delegate)new Action<int>(UpdateCookRoleItemDataList));
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(ShowCookStudy));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)LoadNewList);
	}

	private static void UpdateCookRoleItemDataList(int i)
	{
		CookModel.Instance.UpdateCookRoleItemDataList();
	}

	private void ShowCookStudy(int configId, int count)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(configId).Value;
		if (Array.IndexOf(value.ShowTypes(), 24) >= 0)
		{
			CookFormula cookFormulaByFormulaItemId = CookConfig.Instance.GetCookFormulaByFormulaItemId(configId);
			string localText = CookConfig.Instance.GetLocalText(cookFormulaByFormulaItemId.Name);
			GenericPromptController.Instance.ShowPromptByCode("CookStudy", localText);
			EventSystem.Instance.Emit(EEventName.UpdateFormula);
		}
	}

	private void LoadNewList()
	{
		CookModel.Instance.CreateMachiningDataList();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16979, (Action<IMessage, CallbackStatus>)HandleCookingInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)16449, (Action<IMessage, CallbackStatus>)HandleCookingFormulaUpdateNotify);
	}

	private void HandleCookingInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CookingInfoUpdateNotify val = (CookingInfoUpdateNotify)msg;
		CookModel.Instance.UpdateCookerInfo(val.CookingInfo);
		EventSystem.Instance.Emit(EEventName.UpdateCookerInfo);
	}

	private void HandleCookingFormulaUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		CookingFormulaUpdateNotify val = (CookingFormulaUpdateNotify)msg;
		CookModel.Instance.UpdateCookingDataList((IReadOnlyList<SingleFoodFormulaInfo>)val.FoodFormulaInfos);
		CookModel.Instance.UpdateMachiningDataList((IReadOnlyList<SingleProcessedFoodFormulaInfo>)val.ProcessedFoodFormulaInfos, isNew: true);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16979);
		Net.Instance.UnRegister((ENotifyMessageId)16449);
	}

	public bool CheckCanShowExpItem()
	{
		return CookModel.Instance.GetCookerInfo().AddExp != 0;
	}

	private void HandleCookingProtocolResponse(CookingDataResponse? response)
	{
		CookModel.Instance.CreateCookerInfo(response.CookingInfo);
		CookModel.Instance.CreateCookingDataList((IReadOnlyList<SingleFoodFormulaInfo>)response.FoodFormulaInfos);
		CookModel.Instance.UpdateCookingDataByServerConfig((IReadOnlyList<OneFormulaConfig>)response.FormulaConfigs);
		CookModel.Instance.UpdateMachiningDataList((IReadOnlyList<SingleProcessedFoodFormulaInfo>)response.ProcessedFoodFormulaInfos, isNew: false);
		CookModel.Instance.SaveLimitRefreshTime(response.LimitRefreshTime);
	}

	[AsyncStateMachine(typeof(_003CSendCookingDataRequestAsync_003Ed__20))]
	public UniTask<bool> SendCookingDataRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendCookingDataRequestAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendCookingDataRequestAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendCookFormulaRequest(int formulaId)
	{
		CookFormulaRequest val = CookFormulaRequest.Create();
		val.CookFormulaId = formulaId;
		Net.Instance.Call((ERequestMessageId)23335, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HandleCookFormulaResponse, 0);
	}

	private void HandleCookFormulaResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		CookFormulaResponse val = (CookFormulaResponse)msg;
		if ((int)val.Code == 0)
		{
			CookModel.Instance.UnlockCookMenuData(val.CookFormulaId);
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(val.CookFormulaId);
			string localText = CookConfig.Instance.GetLocalText(cookFormulaById.Name);
			GenericPromptController.Instance.ShowPromptByCode("CookStudy", localText);
			EventSystem.Instance.Emit(EEventName.UpdateFormula);
		}
		else
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, 26821);
		}
	}

	public void SendCookFoodRequest(int formulaId, int roleId, int cookCount)
	{
		CookFoodRequest val = CookFoodRequest.Create();
		val.Id = formulaId;
		val.RoleId = roleId;
		val.CookCount = cookCount;
		val.InteractEntityId = CookModel.Instance.CurrentInteractCreatureDataLongId.Value;
		Net.Instance.Call((ERequestMessageId)24427, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HandleCookFoodResponse, 0);
	}

	private void HandleCookFoodResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		CookFoodResponse val = (CookFoodResponse)msg;
		if ((int)val.Code == 0)
		{
			ICookingData cookingDataById = CookModel.Instance.GetCookingDataById(val.Id);
			if (cookingDataById != null)
			{
				cookingDataById.LastRoleId = val.RoleId;
			}
			List<SingleItemInfo> list = new List<SingleItemInfo>();
			if (val.ItemInfos != null)
			{
				foreach (SingleItemInfo itemInfo in val.ItemInfos)
				{
					list.Add(itemInfo);
				}
			}
			if (val.ExtraItemInfos != null && val.ExtraItemInfos.Count != 0)
			{
				foreach (SingleItemInfo extraItemInfo in val.ExtraItemInfos)
				{
					list.Add(extraItemInfo);
				}
			}
			CookModel.Instance.UpdateCookItemList(list);
			SetCompositeRewardView(val);
			PlayCookSuccessDisplay(() =>
			{
				ItemRewardController.Instance.OpenCompositeRewardView(2001);
			});
			EventSystem.Instance.Emit(EEventName.CookSuccess);
		}
		else
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, 21982);
			EventSystem.Instance.Emit(EEventName.CookFail);
		}
	}

	private void SetCompositeRewardView(CookFoodResponse response)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		CookModel instance = CookModel.Instance;
		ICookerInfoData cookerInfo = instance.GetCookerInfo();
		int cookingLevel = cookerInfo.CookingLevel;
		int cookerMaxLevel = instance.GetCookerMaxLevel();
		CookLevel cookLevelByLevel = instance.GetCookLevelByLevel(cookerMaxLevel);
		int totalProficiencys = cookerInfo.TotalProficiencys;
		int completeness = cookLevelByLevel.Completeness;
		int lastExp = instance.LastExp;
		List<IRewardProgress> progressQueue = null;
		if (lastExp != totalProficiencys && (lastExp < completeness || (cookingLevel < cookerMaxLevel && totalProficiencys < completeness)))
		{
			CookLevel cookLevelByLevel2 = instance.GetCookLevelByLevel(Math.Min(cookerMaxLevel, cookingLevel + 1));
			RewardProgress item = new RewardProgress
			{
				FromProgress = lastExp,
				ToProgress = totalProficiencys,
				MaxProgress = cookLevelByLevel2.Completeness
			};
			progressQueue = new List<IRewardProgress> { item };
		}
		instance.LastExp = totalProficiencys;
		List<RewardItemData> list = new List<RewardItemData>();
		if (response.ItemInfos != null)
		{
			foreach (SingleItemInfo itemInfo in response.ItemInfos)
			{
				RewardItemData item2 = new RewardItemData(itemInfo.ItemId, itemInfo.ItemNum);
				list.Add(item2);
			}
		}
		if (response.ExtraItemInfos != null)
		{
			foreach (SingleItemInfo extraItemInfo in response.ExtraItemInfos)
			{
				RewardItemData item3 = new RewardItemData(extraItemInfo.ItemId, extraItemInfo.ItemNum);
				list.Add(item3);
			}
		}
		ItemRewardController.Instance.SetItemList(list);
		ItemRewardController.Instance.SetProgressQueue(progressQueue);
	}

	private List<ISingleItemInfo> PrimaryFoodFilter(List<ISingleItemInfo> primaryFoodList)
	{
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		foreach (ISingleItemInfo primaryFood in primaryFoodList)
		{
			if (primaryFood.Proto_IsUnlock)
			{
				list.Add(primaryFood);
			}
		}
		return list;
	}

	public void SendFoodProcessRequest(int formulaId, List<ISingleItemInfo> primaryFoodList, int cookCount)
	{
		FoodProcessRequest val = FoodProcessRequest.Create();
		val.Id = formulaId;
		foreach (ISingleItemInfo item in PrimaryFoodFilter(primaryFoodList))
		{
			SingleItemInfo val2 = SingleItemInfo.Create();
			val2.ItemId = item.Proto_ItemId;
			val2.ItemNum = item.Proto_ItemNum;
			val.PrimaryFood.Add(val2);
		}
		val.CookCount = cookCount;
		val.InteractEntityId = CookModel.Instance.CurrentInteractCreatureDataLongId.Value;
		Net.Instance.Call((ERequestMessageId)25304, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HandleFoodProcessResponse, 0);
	}

	private void HandleFoodProcessResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		FoodProcessResponse val = (FoodProcessResponse)msg;
		if ((int)val.Code == 0)
		{
			IMachiningData machiningDataById = CookModel.Instance.GetMachiningDataById(val.Id);
			bool lockState = val.LockState;
			if (machiningDataById != null)
			{
				machiningDataById.IsUnLock = lockState;
				if (val.UnlockParam != null && val.UnlockParam.Count != 0)
				{
					machiningDataById.UnlockList.Clear();
					foreach (int item in val.UnlockParam)
					{
						machiningDataById.UnlockList.Add(item);
					}
				}
			}
			CookModel.Instance.UpdateCookItemList((IReadOnlyList<SingleItemInfo>)val.FinalFood);
			if (lockState)
			{
				PlayCookSuccessDisplay(() =>
				{
					ItemRewardController.Instance.OpenCompositeRewardView(2002);
				});
			}
			else
			{
				PlayCookFailDisplay(() =>
				{
					ItemRewardController.Instance.OpenCompositeRewardView(2005, isSuccess: false);
				});
			}
			if (val.LockState)
			{
				EventSystem.Instance.Emit(EEventName.MachiningSuccess);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.MachiningStudyFail);
			}
		}
		else
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, 19628);
		}
	}

	public void SendCertificateLevelRewardRequest()
	{
		CertificateLevelRewardRequest val = CertificateLevelRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)28593, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)HandleCertificateLevelRewardResponse, 0);
	}

	private void HandleCertificateLevelRewardResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CertificateLevelRewardResponse val = (CertificateLevelRewardResponse)msg;
		if ((int)val.Code == 0)
		{
			EventSystem.Instance.Emit(EEventName.UpgradeCookerLevel);
		}
		else
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, 15954);
		}
	}

	public void SendFixToolRequest(int fixId, long entityId)
	{
		FixToolRequest val = FixToolRequest.Create();
		val.FixTool = fixId;
		val.EntityId = entityId;
		Net.Instance.Call((ERequestMessageId)24677, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FixToolResponse response = (FixToolResponse)msg;
			HandleFixToolResponse(response, _, fixId);
		}), 0);
	}

	private void HandleFixToolResponse(FixToolResponse? response, CallbackStatus? _, int fixId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.Code == 0)
		{
			Log.Instance.Info((ELogModule)169, (ELogAuthor)50, "请求修复厨具成功", new ReadOnlySpan<(string, object)>(("修复Id", (object)fixId)));
			EventSystem.Instance.Emit(EEventName.FixSuccess);
		}
		else
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.Code, 18491);
		}
	}

	public void SetCurrentFixId(int fixId)
	{
		CookModel.Instance.CurrentFixId = fixId;
	}

	public int GetCurrentFixId()
	{
		return CookModel.Instance.CurrentFixId;
	}

	public void SetCurrentEntityId(long entityId)
	{
		CookModel.Instance.CurrentEntityId = entityId;
	}

	public long? GetCurrentEntityId()
	{
		return CookModel.Instance.CurrentEntityId;
	}

	public bool CheckCanCook(int itemId)
	{
		return CookModel.Instance.CheckCanCook(itemId);
	}

	public bool CheckCanProcessed(int itemId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
		int num = cookProcessedById.ConsumeItemsId().Length;
		for (int i = 0; i < num; i++)
		{
			OneItemConfig val = cookProcessedById.ConsumeItemsId()[i];
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(val.ItemId);
			if (val.Count > itemCountByConfigId)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckCanAdd(int sum, int itemId, ECookListType type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case ECookListType.Cooking:
		{
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
			return DoCheckCanAdd(sum, cookFormulaById.ConsumeItems());
		}
		case ECookListType.Machining:
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
			return DoCheckCanAdd(sum, cookProcessedById.ConsumeItemsId());
		}
		default:
			return false;
		}
	}

	private bool DoCheckCanAdd(int sum, OneItemConfig[] itemMap)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		int num = itemMap.Length;
		for (int i = 0; i < num; i++)
		{
			OneItemConfig val = itemMap[i];
			int num2 = sum * val.Count;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(val.ItemId);
			if (num2 > itemCountByConfigId)
			{
				return false;
			}
		}
		return true;
	}

	public int GetMaxCreateCount(int itemId, ECookListType type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case ECookListType.Cooking:
		{
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
			return DoGetMaxCreateCount(cookFormulaById.ConsumeItems());
		}
		case ECookListType.Machining:
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
			return DoGetMaxCreateCount(cookProcessedById.ConsumeItemsId());
		}
		default:
			return 0;
		}
	}

	private int DoGetMaxCreateCount(OneItemConfig[] itemMap)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int num = ConfigCommonParamById.GetIntConfig("max_cooking_count").Value;
		int num2 = itemMap.Length;
		for (int i = 0; i < num2; i++)
		{
			OneItemConfig val = itemMap[i];
			int count = val.Count;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(val.ItemId);
			if (count > itemCountByConfigId)
			{
				return 0;
			}
			double num3 = MathUtils.Instance.GetFloatPointFloor((float)(itemCountByConfigId / count), 0);
			num = (((double)num < num3) ? num : ((int)num3));
		}
		return num;
	}

	public bool CheckIsBuff(int roleId, int itemId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
		int num = cookFormulaById.RoleList().Length;
		for (int i = 0; i < num; i++)
		{
			if (cookFormulaById.RoleList()[i] == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsBuffEx(int roleId, int itemId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
		int[] array = cookFormulaById.RoleList();
		int num = array.Length;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (array[i] == roleId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		foreach (int roleId2 in RoleModel.Instance.GetRoleIdList())
		{
			for (int j = 0; j < num; j++)
			{
				if (array[j] == roleId2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public string GetCookInfoText(int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		RoleInfo value = roleConfig.Value;
		IReadOnlyList<Skill> skillList = instance.GetSkillList(value.SkillId);
		string result = "";
		if (skillList != null)
		{
			foreach (Skill item in skillList)
			{
				Skill current = item;
				if (current.LeftSkillEffect != 0)
				{
					result = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(current.SkillDescribe, (string)null), current.SkillDetailNum());
				}
			}
		}
		return result;
	}

	public bool CheckCanFix()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(GetCurrentFixId());
		foreach (KeyValuePair<int, int> item in cookFixToolById.Items())
		{
			int key = item.Key;
			int value = item.Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key);
			if (value > itemCountByConfigId)
			{
				return false;
			}
		}
		return true;
	}

	public List<CommonItemData> GetCookItemSelectedList(int itemId)
	{
		List<CommonItemData> commonItemByShowType = InventoryModel.Instance.GetCommonItemByShowType(InventoryDefine.EShowType.CookMaterial);
		IMachiningData machiningDataById = CookModel.Instance.GetMachiningDataById(itemId);
		List<CommonItemData> list = new List<CommonItemData>();
		foreach (CommonItemData item in commonItemByShowType)
		{
			if (!machiningDataById.UnlockList.Contains(item.GetConfigId()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool CheckTmpListHasLock()
	{
		foreach (ISingleItemInfo tmpMachiningItem in CookModel.Instance.GetTmpMachiningItemList())
		{
			if (!tmpMachiningItem.Proto_IsUnlock)
			{
				return true;
			}
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(tmpMachiningItem.Proto_ItemId);
			if (tmpMachiningItem.Proto_ItemNum > itemCountByConfigId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsUnlock(int machiningId, int itemId)
	{
		return CookModel.Instance.GetMachiningDataById(machiningId).UnlockList.Contains(itemId);
	}

	public bool CheckCanGetCookerLevel()
	{
		ICookerInfoData cookerInfo = CookModel.Instance.GetCookerInfo();
		if (cookerInfo.CookingLevel != CookModel.Instance.GetCookerMaxLevel())
		{
			int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(cookerInfo.CookingLevel);
			if (cookerInfo.TotalProficiencys >= sumExpByLevel)
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CShowFixCookView_003Ed__51))]
	public UniTask<bool> ShowFixCookView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowFixCookView_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowFixCookView_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayCookSuccessDisplay(Action? onFinished = null)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		ClearCookDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			onFinished?.Invoke();
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.CookRootView);
		if (viewByName != null)
		{
			UiTimeDilation.Instance.SetGameTimeDilation(new UiViewInfoForTimeDilation
			{
				ViewId = viewByName.GetViewId(),
				TimeDilation = 1f,
				DebugName = EUiViewName.CookRootView,
				Reason = "Cook"
			});
		}
		IsPlayingSuccessDisplay = true;
		OnCookSuccessFinished = onFinished;
		EventSystem.Instance.Emit(EEventName.OnBeginPlayCookSuccessDisplay);
		currentEntityTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.成功"]);
		CookDisplayTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			EventSystem.Instance.Emit(EEventName.OnPlayCookSuccessDisplayFinished);
			UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.CookRootView);
			if (viewByName2 != null)
			{
				UiTimeDilation.Instance.SetGameTimeDilation(new UiViewInfoForTimeDilation
				{
					ViewId = viewByName2.GetViewId(),
					TimeDilation = viewByName2.ViewInfo.TimeDilation,
					DebugName = EUiViewName.CookRootView,
					Reason = "Cook"
				});
			}
			IsPlayingSuccessDisplay = false;
			if (OnCookSuccessFinished != null)
			{
				OnCookSuccessFinished();
			}
		}), 300f, (Stat)null, (string)null, true, 1f);
	}

	public void SkipCookSuccessDisplay()
	{
		if (IsPlayingSuccessDisplay)
		{
			if (OnCookSuccessFinished != null)
			{
				OnCookSuccessFinished();
			}
			OnCookSuccessFinished = null;
		}
	}

	public void PlayCookFailDisplay(Action? onFinished = null)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		ClearCookDisplay();
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent == null)
		{
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.CookRootView);
		if (viewByName != null)
		{
			UiTimeDilation.Instance.SetGameTimeDilation(new UiViewInfoForTimeDilation
			{
				ViewId = viewByName.GetViewId(),
				TimeDilation = 1f,
				DebugName = EUiViewName.CookRootView,
				Reason = "Cook"
			});
		}
		IsPlayingFailDisplay = true;
		OnCookFailFinished = onFinished;
		EventSystem.Instance.Emit(EEventName.OnBeginPlayCookFailDisplay);
		currentEntityTagComponent.AddTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"]);
		CookDisplayTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			EventSystem.Instance.Emit(EEventName.OnPlayCookFailDisplayFinished);
			UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.CookRootView);
			if (viewByName2 != null)
			{
				UiTimeDilation.Instance.SetGameTimeDilation(new UiViewInfoForTimeDilation
				{
					ViewId = viewByName2.GetViewId(),
					TimeDilation = viewByName2.ViewInfo.TimeDilation,
					DebugName = EUiViewName.CookRootView,
					Reason = "Cook"
				});
			}
			IsPlayingFailDisplay = false;
			if (OnCookFailFinished != null)
			{
				OnCookFailFinished();
			}
		}), 300f, (Stat)null, (string)null, true, 1f);
	}

	public void SkipCookFailDisplay()
	{
		if (IsPlayingFailDisplay)
		{
			if (OnCookFailFinished != null)
			{
				OnCookFailFinished();
			}
			OnCookFailFinished = null;
		}
	}

	public void ClearCookDisplay()
	{
		LevelTagComponent currentEntityTagComponent = GetCurrentEntityTagComponent();
		if (currentEntityTagComponent != null)
		{
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.成功"]);
			currentEntityTagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.场景交互物.失败"]);
		}
		if (CookDisplayTimerId != null && TimerSystem.GameplayTimeInstance.Has(CookDisplayTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(CookDisplayTimerId);
			CookDisplayTimerId = null;
		}
		IsPlayingSuccessDisplay = false;
		IsPlayingFailDisplay = false;
		OnCookSuccessFinished = null;
		OnCookFailFinished = null;
	}

	private static LevelTagComponent? GetCurrentEntityTagComponent()
	{
		int valueOrDefault = InteractionModel.Instance.CurrentInteractEntityId.GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return null;
		}
		Entity val = EntitySystem.Instance.Get(valueOrDefault);
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<LevelTagComponent>();
	}

	public void TryRequestChangeEntityStateByEvent(ECookMechanismState @event, UiViewBase view)
	{
		bool flag = false;
		IReadOnlyList<EUiViewName> cookEntityCanChangeArray = CookDefine.CookEntityCanChangeArray;
		EUiViewName name = view.ViewInfo.Name;
		for (int i = 0; i < cookEntityCanChangeArray.Count; i++)
		{
			if (cookEntityCanChangeArray[i] == name)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		int valueOrDefault = InteractionModel.Instance.CurrentInteractEntityId.GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			Log.Instance.Error((ELogModule)169, (ELogAuthor)65, "当前无法获取交互实体的id", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long creatureDataId = CreatureModel.Instance.GetCreatureDataId(valueOrDefault);
		if (creatureDataId == 0L)
		{
			Log.Instance.Error((ELogModule)169, (ELogAuthor)65, "当前交互实体无法获取服务端实体uid", new ReadOnlySpan<(string, object)>(("client entity uid", (object)valueOrDefault)));
		}
		else
		{
			LevelGeneralNetworks.RequestEntitySendEvent(creatureDataId, @event.ToString());
		}
	}

	public static CookController GetOrCreateInstance()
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
		_Instance = new CookController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CookController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
