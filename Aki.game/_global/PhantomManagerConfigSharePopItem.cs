using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhantomManagerConfigSharePopItem : UiViewBase
{
	private enum EDefine
	{
		TxtCodeNum,
		BtnUpdate,
		BtnShare,
		PanelNeedUpdate,
		InputBox,
		BtnInputPaste,
		BtnImport,
		PanelInProgress,
		PanelInProgressAnim
	}

	protected LevelSequencePlayer? LevelSequence;

	private bool NeedUpdateLoginShowTmp;

	public PhantomManagerConfigSharePopItem(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedSelfUpdate));
		num++;
		span2[num] = (2, new Action(OnClickedShare));
		num++;
		span2[num] = (5, new Action(OnClickedPaste));
		num++;
		span2[num] = (6, new Action(OnClickedImport));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(PhantomBattleModel.Instance.GetSelfPhantomConfigCode(), true);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(PhantomBattleModel.Instance.GetPhantomConfigData().PhantomSelfConfigNeedUpdate);
		}
		bool flag = Info.Instance.IsHomeConsolePlatform();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!flag);
		}
		LevelSequence = new LevelSequencePlayer(GetItem(8));
		LevelSequence.PlayLevelSequenceByName("Progressing");
	}

	protected bool GetTimeValid()
	{
		long lastSharedCheckTime = PhantomBattleModel.Instance.GetPhantomConfigData().LastSharedCheckTime;
		double now = Time.Instance.Now;
		int phantomSharedCodeCd = PhantomBattleConfig.Instance.GetPhantomSharedCodeCd();
		return now - (double)lastSharedCheckTime >= (double)(phantomSharedCodeCd * 1000);
	}

	private void OnClickedSelfUpdate()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanUpdatePlan(), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				UUIItem? item = GetItem(3);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_ShareImport_Des_7");
				PhantomDiscardPlanShareReport logData = new PhantomDiscardPlanShareReport
				{
					i_type = 1,
					s_my_code = PhantomBattleModel.Instance.GetPhantomConfigData().SelfPhantomConfigCode
				};
				LogReportController.Instance.LogReport(logData);
			}
		})));
	}

	private void OnClickedShare()
	{
		PhantomManagerConfigData configData = PhantomBattleModel.Instance.GetPhantomConfigData();
		string txtContext = StringUtils.Format(PublicUtil.Instance.GetConfigTextByKey("PhantomProject_ShareContent"), new string[2]
		{
			FunctionModel.Instance.GetPlayerName() ?? string.Empty,
			configData.SelfPhantomConfigCode
		});
		LogReportController.Instance.LogReport(new PhantomDiscardPlanShareReport
		{
			i_type = 2,
			s_my_code = configData.SelfPhantomConfigCode
		});
		if (!configData.PhantomSelfConfigNeedUpdate)
		{
			CopySuccess(txtContext);
			return;
		}
		if (configData.ConfirmBoxLoginSet.Contains(EConfirmBoxConfigId.PhantomConfigCanUpdateSelf))
		{
			if (configData.ConfigViewShareUpdateSelect == EPhantomManagerEditCloseState.Right)
			{
				UpdateSelfAndReset();
			}
			else
			{
				CopySuccess(txtContext);
			}
			return;
		}
		NeedUpdateLoginShowTmp = false;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomConfigCanUpdateSelf);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = PublicUtil.Instance.GetConfigTextByKey("PhantomProject_CommonText");
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.SetToggleFunction((bool value) =>
		{
			NeedUpdateLoginShowTmp = value;
		});
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			CopySuccess(txtContext);
			if (NeedUpdateLoginShowTmp)
			{
				configData.ConfirmBoxLoginSet.Add(EConfirmBoxConfigId.PhantomConfigCanUpdateSelf);
				configData.ConfigViewShareUpdateSelect = EPhantomManagerEditCloseState.Left;
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			UpdateSelfAndReset();
			if (NeedUpdateLoginShowTmp)
			{
				configData.ConfirmBoxLoginSet.Add(EConfirmBoxConfigId.PhantomConfigCanUpdateSelf);
				configData.ConfigViewShareUpdateSelect = EPhantomManagerEditCloseState.Right;
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void CopySuccess(string txt)
	{
		ULGUIBPLibrary.ClipBoardCopy(txt);
		ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_ShareImport_Des_8");
	}

	private void UpdateSelfAndReset()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanUpdatePlan(), (Action<bool>)((bool _) =>
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			PhantomManagerConfigData phantomConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
			string txt = StringUtils.Format(PublicUtil.Instance.GetConfigTextByKey("PhantomProject_ShareContent"), new string[2]
			{
				FunctionModel.Instance.GetPlayerName() ?? string.Empty,
				phantomConfigData.SelfPhantomConfigCode
			});
			CopySuccess(txt);
		})));
	}

	private void OnClickedPaste()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		if (Platform.Instance.IsCloudGame())
		{
			string pasteTarget = string.Empty;
			UKuroCloudGameWrapper.ClipBoardPaste();
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				ULGUIBPLibrary.ClipBoardPaste(ref pasteTarget);
				if (!StringUtils.IsEmpty(pasteTarget))
				{
					UUITextInputComponent? inputText2 = GetInputText(4);
					if (inputText2 != null)
					{
						inputText2.SetText(pasteTarget, true);
					}
				}
			}), 200f, (Stat)null, (string)null, true, 1f);
			return;
		}
		string empty = string.Empty;
		ULGUIBPLibrary.ClipBoardPaste(ref empty);
		if (!StringUtils.IsEmpty(empty))
		{
			UUITextInputComponent? inputText = GetInputText(4);
			if (inputText != null)
			{
				inputText.SetText(empty, true);
			}
		}
	}

	private void OnClickedImport()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (!GetTimeValid())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_ShareImport_Des_14");
			return;
		}
		string code = GetInputText(4).GetText();
		if (!IsCodeValid(code))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_ShareImport_Des_13");
			return;
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<PhBaPlanFindPlanResponse>(PhantomBattleController.Instance.RequestPhBaPlanFindPlan(code), (Action<PhBaPlanFindPlanResponse>)((PhBaPlanFindPlanResponse response) =>
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			PhantomManagerConfigData configData = PhantomBattleModel.Instance.GetPhantomConfigData();
			UUIButtonComponent? button2 = GetButton(6);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			UUIItem? item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			configData.LastSharedCheckTime = (long)Time.Instance.Now;
			if (response == null)
			{
				GetInputText(4).SetText(string.Empty, false);
			}
			else
			{
				LogReportController.Instance.LogReport(new PhantomDiscardPlanShareReport
				{
					i_type = 3,
					s_others_code = code
				});
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomConfigUsePlayerPlant);
				confirmBoxDataNew.SetTextArgs(response.Plan.Name);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					//IL_004a: Unknown result type (might be due to invalid IL or missing references)
					//IL_004f: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
					configData.PhantomSelfConfigNeedUpdate = !response.TowPlanSame;
					List<int> fetterIdList = new List<int>();
					HashSet<int> hashSet = new HashSet<int>();
					foreach (PhantomFetterGroup phantomFetterGroup in PhantomBattleConfig.Instance.GetPhantomFetterGroupList())
					{
						PhantomFetterGroup current = phantomFetterGroup;
						fetterIdList.Add(current.Id);
						hashSet.Add(current.Id);
					}
					PhantomBattleModel.Instance.CacheShareConfigData(response.Plan);
					UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSaveUsePlan(isReset: false, hashSet), (Action<bool>)((bool value) =>
					{
						if (!value)
						{
							configData.DoCacheDataUpdate(apply: false);
						}
						else
						{
							configData.DoLogReport(fetterIdList);
							ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_ShareImport_Des_12");
							CloseMe();
							EventSystem.Instance.Emit(EEventName.OnPhantomConfigManagerDataUpdate, p1: true);
						}
					})));
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
		})));
	}

	private bool IsCodeValid(string code)
	{
		int phantomManagerShareCodeMax = PhantomBattleConfig.Instance.GetPhantomManagerShareCodeMax();
		int phantomManagerShareCodeMin = PhantomBattleConfig.Instance.GetPhantomManagerShareCodeMin();
		if (code.Length >= phantomManagerShareCodeMin && code.Length <= phantomManagerShareCodeMax)
		{
			return StringUtils.CheckIsOnlyLettersAndNumbers(code);
		}
		return false;
	}
}
