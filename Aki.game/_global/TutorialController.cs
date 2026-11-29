using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class TutorialController : UiControllerBase
{
	private static TutorialController? _Instance;

	public static TutorialController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18252, (Action<IMessage, CallbackStatus>)OnTutorialUnlockedIdsNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18252);
	}

	public void OpenExclusiveTutorial(EExclusiveTutorialType type)
	{
		TutorialViewParam param = new TutorialViewParam
		{
			ExclusiveType = type
		};
		UiManager.Instance.OpenView(EUiViewName.TutorialPopView, param);
	}

	private void OnTutorialUnlockedIdsNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (TutorialInfo unLock in ((TutorialUnlockNotify)msg).UnLockList)
		{
			TutorialModel.Instance.UpdateUnlockTutorials(unLock);
		}
	}

	private void OnDataDone()
	{
		TutorialModel.Instance.InitDefaultUnlockTutorials();
		TutorialInfoRequest val = TutorialInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)23765, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TutorialInfoResponse val2 = (TutorialInfoResponse)msg;
			if (val2 != null)
			{
				TutorialModel.Instance.InitUnlockTutorials((IReadOnlyList<TutorialInfo>)val2.UnLockList);
				List<TutorialItemData> unlockedTutorialDataByType = TutorialModel.Instance.GetUnlockedTutorialDataByType(ETutorialType.All);
				if (unlockedTutorialDataByType != null && unlockedTutorialDataByType.Count > 0)
				{
					TutorialModel.Instance.InvokeTutorialRedDot(unlockedTutorialDataByType[0].SavedData);
				}
				TutorialModel.Instance.InitTutorialTotalData();
			}
		}), 0);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.TutorialView, CanOpenView, "TutorialController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.TutorialView, CanOpenView);
	}

	public void OnTutorialTipExistChanged(bool isExist)
	{
		EventSystem.Instance.Emit(EEventName.OnTutorialTipExistChanged, isExist);
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		if (!FunctionModel.Instance.IsOpen(10022))
		{
			return false;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialTipsView) && !UiManager.Instance.IsViewOpen(EUiViewName.FunctionView) && !GuideModel.Instance.HaveCurrentTutorial())
		{
			return false;
		}
		return true;
	}

	public void OpenTutorialView()
	{
		UiManager.Instance.OpenView(EUiViewName.TutorialView);
	}

	public void GmUnlockOneTutorial(int tutorialId)
	{
		TutorialUnlockRequest val = TutorialUnlockRequest.Create();
		val.Id = tutorialId;
		Net.Instance.Call((ERequestMessageId)29752, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TutorialUnlockResponse val2 = (TutorialUnlockResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				TutorialModel.Instance.UpdateUnlockTutorials(val2.UnLockInfo);
			}
		}), 0);
	}

	public void RemoveRedDotTutorialId(int tutorialId)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		TutorialModel.Instance.RemoveRedDotTutorialId(tutorialId);
		Nullable guideTutorial = GuideConfig.Instance.GetGuideTutorial(tutorialId);
		if (guideTutorial.HasValue)
		{
			GuideTutorial valueOrDefault = guideTutorial.GetValueOrDefault();
			if (valueOrDefault.DefaultUnlock)
			{
				TryUnlockAndOpenTutorialTip(tutorialId, (bool success) =>
				{
					if (success)
					{
						SendGetAwardRequest(tutorialId);
					}
				});
				return;
			}
		}
		SendGetAwardRequest(tutorialId);
	}

	private void SendGetAwardRequest(int tutorialId)
	{
		if (!TutorialConfig.Instance.HasUnlockReward(tutorialId))
		{
			return;
		}
		TutorialReceiveRequest val = TutorialReceiveRequest.Create();
		val.Id = tutorialId;
		Net.Instance.Call((ERequestMessageId)19441, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TutorialReceiveResponse val2 = (TutorialReceiveResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				int num = 0;
				using (IEnumerator<int> enumerator = val2.ItemMap.Keys.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						num = enumerator.Current;
					}
				}
				int num2 = val2.ItemMap[num];
				List<(int, int)> rewardList = TutorialModel.Instance.RewardList;
				if (rewardList.Count > 0)
				{
					for (int i = 0; i < rewardList.Count; i++)
					{
						int item = rewardList[i].Item1;
						int item2 = rewardList[i].Item2;
						if (item == num)
						{
							rewardList[i] = (item, item2 + num2);
							break;
						}
					}
				}
				else
				{
					rewardList.Add((num, num2));
				}
			}
		}), 0);
	}

	public void TryOpenAwardUiViewPending()
	{
		if (TutorialModel.Instance.RewardList.Count > 0)
		{
			ItemHintController.Instance.AddItemRewardInfoList(TutorialModel.Instance.RewardList);
			TutorialModel.Instance.RewardList.Clear();
		}
	}

	public void TryUnlockAndOpenTutorialTip(int tutorialId, Action<bool>? finishCallback = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		Nullable tutorialCfg = GuideConfig.Instance.GetGuideTutorial(tutorialId);
		ref Nullable reference = ref tutorialCfg;
		GuideTutorial val;
		int num;
		if (reference.HasValue)
		{
			val = reference.GetValueOrDefault();
			if (val.CopiedFrom != 0)
			{
				val = tutorialCfg.Value;
				num = val.CopiedFrom;
				goto IL_0057;
			}
		}
		num = tutorialId;
		goto IL_0057;
		IL_0057:
		int num2 = num;
		Nullable guideTutorial = GuideConfig.Instance.GetGuideTutorial(num2);
		ref Nullable reference2 = ref tutorialCfg;
		int? num3;
		if (!reference2.HasValue)
		{
			num3 = null;
		}
		else
		{
			val = reference2.GetValueOrDefault();
			num3 = val.PageId().Length;
		}
		int? num4 = num3;
		int? num5;
		if (!guideTutorial.HasValue)
		{
			num5 = null;
		}
		else
		{
			val = guideTutorial.GetValueOrDefault();
			num5 = val.PageId()?.Length;
		}
		if (num4 != num5)
		{
			Log.Instance.Error((ELogModule)164, (ELogAuthor)75, "复制图文引导和源图文引导内容不一致", new ReadOnlySpan<(string, object)>(("Id", (object)tutorialId)));
			finishCallback?.Invoke(obj: false);
			return;
		}
		ref Nullable reference3 = ref tutorialCfg;
		int? num6;
		if (!reference3.HasValue)
		{
			num6 = null;
		}
		else
		{
			val = reference3.GetValueOrDefault();
			num6 = val.PageId().Length;
		}
		int? num7 = num6;
		for (int i = 0; i < num7; i++)
		{
			ref Nullable reference4 = ref tutorialCfg;
			int? num8;
			if (!reference4.HasValue)
			{
				num8 = null;
			}
			else
			{
				val = reference4.GetValueOrDefault();
				num8 = val.PageId()[i];
			}
			int? num9 = num8;
			int? num10;
			if (!guideTutorial.HasValue)
			{
				num10 = null;
			}
			else
			{
				val = guideTutorial.GetValueOrDefault();
				num10 = val.PageId()[i];
			}
			if (num9 != num10)
			{
				Log.Instance.Error((ELogModule)164, (ELogAuthor)75, "复制图文引导和源图文引导内容不一致", new ReadOnlySpan<(string, object)>(("Id", (object)tutorialId)));
				finishCallback?.Invoke(obj: false);
				return;
			}
		}
		if (TutorialModel.Instance.GetSavedDataById(num2) != null)
		{
			ref Nullable reference5 = ref tutorialCfg;
			if (reference5.HasValue)
			{
				val = reference5.GetValueOrDefault();
				if (val.DefaultUnlock)
				{
					goto IL_02a0;
				}
			}
			finishCallback?.Invoke(obj: true);
			return;
		}
		goto IL_02a0;
		IL_02a0:
		TutorialUnlockRequest val2 = TutorialUnlockRequest.Create();
		val2.Id = num2;
		Net.Instance.Call((ERequestMessageId)29752, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			TutorialUnlockResponse val3 = (TutorialUnlockResponse)msg;
			if (val3 == null)
			{
				finishCallback?.Invoke(obj: false);
				return;
			}
			if ((int)val3.ErrorCode != 0)
			{
				finishCallback?.Invoke(obj: false);
				return;
			}
			ref Nullable reference6 = ref tutorialCfg;
			if (reference6.HasValue)
			{
				GuideTutorial valueOrDefault = reference6.GetValueOrDefault();
				if (valueOrDefault.DefaultUnlock)
				{
					goto IL_006a;
				}
			}
			TutorialModel.Instance.UpdateUnlockTutorials(val3.UnLockInfo);
			goto IL_006a;
			IL_006a:
			finishCallback?.Invoke(obj: true);
		}), 0);
	}

	public static TutorialController GetOrCreateInstance()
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
		_Instance = new TutorialController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TutorialController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
