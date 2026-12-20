using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SubPackageDownLoadMobileClearPopView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int ConfirmBtn = 0;

		public const int AutoClearToggle = 1;

		public const int ScrollView = 2;

		public const int ConfirmBoxText = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageDownLoadMobileClearPopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageDownLoadMobileClearPopView subPackageDownLoadMobileClearPopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					subPackageDownLoadMobileClearPopView.VersionTipsView = new SubPackageDownLoadVersionTipsView();
					UniTask val = subPackageDownLoadMobileClearPopView.VersionTipsView.CreateByResourceIdAsync("UiItem_TipsInfo1", subPackageDownLoadMobileClearPopView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private GenericScrollViewNew<SubPackageDownLoadMobileClearItem, ISubPackageDownLoadMobileClearData>? SubPackageScrollView;

	private readonly HashSet<int> CurrentSelectInfoIdSet = new HashSet<int>();

	private bool HaveSelectVideo;

	private readonly HashSet<string> SelectVoiceCodeSet = new HashSet<string>();

	private SubPackageDownLoadVersionTipsView? VersionTipsView;

	private long AllCanClearSpace;

	private const long MB_SIZE = 1048576L;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickConfirmBtn)),
			(1, new Action<EToggleState>(OnClickAutoClearToggle))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SubPackageScrollView = new GenericScrollViewNew<SubPackageDownLoadMobileClearItem, ISubPackageDownLoadMobileClearData>(GetScrollViewWithScrollbar(2), InitSubPackageDownLoadMobileClearItem);
		SubPackageScrollView.RefreshByData(GetScrollViewDataList(), RefreshButton);
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, defaultValue: false);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(player ? 1 : 0), true, false, false);
		}
		SubPackageController.Instance.MobileResCleanUpTraceId = new Random().Next(0, 1000000);
		SubPackageController.Instance.ReportInitialMobileResCleanUpViewLogEvent((int)(AllCanClearSpace / 1048576), 3);
	}

	private List<ISubPackageDownLoadMobileClearData> GetScrollViewDataList()
	{
		List<ISubPackageDownLoadMobileClearData> list = new List<ISubPackageDownLoadMobileClearData>();
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData = new SubPackageDownLoadMobileClearData
		{
			TitleId = 3
		};
		subPackageDownLoadMobileClearData.HaveVideoCanClear = GetPlotData();
		list.Add(subPackageDownLoadMobileClearData);
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData2 = new SubPackageDownLoadMobileClearData
		{
			TitleId = 2
		};
		subPackageDownLoadMobileClearData2.SceneIdList = GetSceneData();
		list.Add(subPackageDownLoadMobileClearData2);
		if (!ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceClearEnable())
		{
			return list;
		}
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData3 = new SubPackageDownLoadMobileClearData
		{
			TitleId = 5
		};
		subPackageDownLoadMobileClearData3.VoiceLanguageCodeList = GetVoiceData();
		list.Add(subPackageDownLoadMobileClearData3);
		return list;
	}

	private List<int> GetSceneData()
	{
		List<int> list = new List<int>();
		foreach (int canCleanSceneId in SubPackageDownLoadModel.Instance.GetCanCleanSceneIdList())
		{
			long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(canCleanSceneId);
			if (subPackageHaveDownLoadSpace > 0)
			{
				list.Add(canCleanSceneId);
				AllCanClearSpace += subPackageHaveDownLoadSpace;
			}
		}
		if (list.Count <= 0)
		{
			list.Add(-1);
		}
		return list;
	}

	private bool GetPlotData()
	{
		long canCleanVideoSpace = SubPackageDownLoadModel.Instance.GetCanCleanVideoSpace();
		AllCanClearSpace += canCleanVideoSpace;
		return canCleanVideoSpace > 0;
	}

	private List<string> GetVoiceData()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		List<string> list = new List<string>();
		if (!ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceClearEnable())
		{
			list.Add("");
			return list;
		}
		string packageAudio = LanguageSystem.Instance.PackageAudio;
		IReadOnlyList<LaunchLangDefine> allLanguageDefines = LauncherLanguageLib.Instance.GetAllLanguageDefines();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (LaunchLangDefine item in allLanguageDefines)
		{
			string audioCode = item.AudioCode;
			if (hashSet.Contains(audioCode))
			{
				continue;
			}
			hashSet.Add(audioCode);
			if (audioCode == packageAudio)
			{
				continue;
			}
			LanguageUpdater updater = LanguageUpdateManager.Instance.GetUpdater(audioCode);
			if (updater != null)
			{
				updater.CalculateDownloadStatus("SubPackageDownLoadMobileClearPopView GetVoiceData");
				if ((int)updater.Status == 2 && ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(audioCode) > 0)
				{
					list.Add(audioCode);
					AllCanClearSpace += updater.TotalDiskSize;
				}
			}
		}
		if (list.Count <= 0)
		{
			list.Add("");
		}
		return list;
	}

	private void DealRoleLangCustom()
	{
		if (LocalStorage.HasPlayerId())
		{
			RoleLangCustomModel.Instance?.CheckAndApplyPlayerVoiceAll();
		}
	}

	private SubPackageDownLoadMobileClearItem InitSubPackageDownLoadMobileClearItem()
	{
		return new SubPackageDownLoadMobileClearItem
		{
			OnClickToggleCallBack = OnSelectSubItem,
			OnClickHelpBtnCallBack = OnClickHelpBtn
		};
	}

	private void OnClickAutoClearToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: true);
		}
		else if ((int)state == 0)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: false);
		}
	}

	private void OnClickConfirmBtn()
	{
		if (CurrentSelectInfoIdSet.Count > 0)
		{
			if (GameModeModel.Instance.IsMulti)
			{
				SubPackageDownLoadModel.Instance.OpenMultiBanCleanConfirm();
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ClearBlockSubPackageConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				SubPackageController.Instance.ClearSubPackage(new List<int>(CurrentSelectInfoIdSet), HaveSelectVideo);
				if (SelectVoiceCodeSet.Count > 0)
				{
					foreach (string item in SelectVoiceCodeSet)
					{
						ResourceDiffUpdaterManager.Instance.VoiceModule.DeleteByAudioCode(item);
					}
					DealRoleLangCustom();
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("ClearBlockFinishTips");
				ReConnectController.Instance.Logout(ELogoutReason.ClearBlockReLogin);
				CloseMe();
				if (UiManager.Instance.IsViewShow(EUiViewName.SubPackageDownLoadFreeSpaceTipsView))
				{
					UiManager.Instance.CloseView(EUiViewName.SubPackageDownLoadFreeSpaceTipsView);
				}
				if (UiManager.Instance.IsViewShow(EUiViewName.SubPackageDownLoadView))
				{
					UiManager.Instance.CloseView(EUiViewName.SubPackageDownLoadView);
				}
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			return;
		}
		if (HaveSelectVideo)
		{
			SubPackageController.Instance.ClearSubPackage(new List<int>(), HaveSelectVideo);
		}
		if (SelectVoiceCodeSet.Count > 0)
		{
			foreach (string item2 in SelectVoiceCodeSet)
			{
				ResourceDiffUpdaterManager.Instance.VoiceModule.DeleteByAudioCode(item2);
			}
			DealRoleLangCustom();
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("ClearBlockFinishTips");
		CloseMe();
	}

	private void OnSelectSubItem(int? sceneId, bool isVideo, EToggleState state, string? voiceCode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (sceneId.HasValue && sceneId.Value != 0)
			{
				CurrentSelectInfoIdSet.Add(sceneId.Value);
			}
			else if (isVideo)
			{
				HaveSelectVideo = true;
			}
			else if (!string.IsNullOrEmpty(voiceCode))
			{
				SelectVoiceCodeSet.Add(voiceCode);
			}
		}
		else if (sceneId.HasValue && sceneId.Value != 0)
		{
			CurrentSelectInfoIdSet.Remove(sceneId.Value);
		}
		else if (isVideo)
		{
			HaveSelectVideo = false;
		}
		else if (!string.IsNullOrEmpty(voiceCode))
		{
			SelectVoiceCodeSet.Remove(voiceCode);
		}
		RefreshButton();
	}

	private void RefreshButton()
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(CurrentSelectInfoIdSet.Count > 0 || HaveSelectVideo || SelectVoiceCodeSet.Count > 0);
		long num = (HaveSelectVideo ? SubPackageDownLoadModel.Instance.GetCanCleanVideoSpace() : 0);
		foreach (int item in CurrentSelectInfoIdSet)
		{
			num += SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(item);
		}
		foreach (string item2 in SelectVoiceCodeSet)
		{
			long localSizeByAudioCode = ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(item2);
			num += localSizeByAudioCode;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "SubPackageClearButton", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			SubPackageDownLoadModel.Instance.ByteConverter(num),
			SubPackageDownLoadModel.Instance.ByteConverter(AllCanClearSpace)
		}));
	}

	private void OnClickHelpBtn(int type, UUIItem item)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		VersionTipsView?.RefreshItemByClearType((ESubPackageDownLoadPackageType)type, ((USceneComponent)item).D_K2_GetComponentLocation());
		VersionTipsView?.SetUiActive(visibility: true);
	}
}
