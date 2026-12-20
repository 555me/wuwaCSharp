using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.PlayerInput;
using CSharpScript.Launcher.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Launcher.Action;

public class HotFixDownSubPackageDownLoadMobileClearPopView : LaunchComponentsAction
{
	private class EComponentDefine
	{
		public const int ConfirmBtn = 0;

		public const int AutoClearToggle = 1;

		public const int ScrollLayout = 2;

		public const int ScrollItem = 3;

		public const int ConfirmBoxText = 5;

		public const int TitleText = 6;

		public const int AutoClearText = 7;

		public const int CloseBtn = 9;

		public const int ScrollBar = 10;

		public const int ClearSubPackageTipsPop = 100;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnInitTipsView_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixDownSubPackageDownLoadMobileClearPopView _003C_003E4__this;

		private Awaiter<HotFixSubPackageDownLoadVersionTipsView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixDownSubPackageDownLoadMobileClearPopView hotFixDownSubPackageDownLoadMobileClearPopView = _003C_003E4__this;
			try
			{
				Awaiter<HotFixSubPackageDownLoadVersionTipsView> val;
				if (num != 0)
				{
					val = hotFixDownSubPackageDownLoadMobileClearPopView.AttachElementAsyncFromPath<HotFixSubPackageDownLoadVersionTipsView>(100, "/Game/Aki/UI/Module/HotFix/Prefab/UiItem_TipsInfo1.UiItem_TipsInfo1").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixSubPackageDownLoadVersionTipsView>, _003COnInitTipsView_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HotFixSubPackageDownLoadVersionTipsView result = val.GetResult();
				hotFixDownSubPackageDownLoadMobileClearPopView.VersionTipsView = result;
				hotFixDownSubPackageDownLoadMobileClearPopView.VersionTipsView.SetActive(visibility: false);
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

	private HotFixLayout<SubPackageDownLoadMobileClearItem, ISubPackageDownLoadMobileClearData>? HotFixPackageLayout;

	private readonly HashSet<int> CurrentSelectInfoIdSet = new HashSet<int>();

	private bool HaveSelectVideo;

	private readonly HashSet<string> SelectVoiceCodeSet = new HashSet<string>();

	private HotFixSubPackageDownLoadVersionTipsView? VersionTipsView;

	private long AllCanClearSpace;

	public System.Action? OnCloseCallBack;

	public Action<System.Action>? ShowConfirmBox;

	private int SelectIndex;

	private int AllCanSelectItemCount;

	private int PlotAndSceneSplitIndex;

	private int SceneAndVoiceSplitIndex;

	[AsyncStateMachine(typeof(_003COnInitTipsView_003Ed__13))]
	public UniTask OnInitTipsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnInitTipsView_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInitTipsView_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		AttachElement<HotFixBtnUiItem>(0).BindClickCallback(OnClickConfirmBtn);
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			button.OnClickCallBack.Bind((System.Action)(() =>
			{
				LauncherLog.Instance.Info("HotFixDownSubPackageDownLoadMobileClearPopView CancelBtn", default(ReadOnlySpan<(string, object)>));
				SetActive(visibility: false);
				if (OnCloseCallBack != null)
				{
					OnCloseCallBack();
				}
				OnCloseCallBack = null;
			}));
		}
		((ULGUIBehaviour)GetExtendToggle(1)).RootUIComp.Get().SetUIActive(false);
		GetExtendToggle(1).OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			LauncherLog.Instance.Info("HotFixDownSubPackageDownLoadMobileClearPopView AutoClearToggle", ("state:", (object)state));
			HotFixManager.HandleAutoClear = (int)state == 1;
		}));
		UUILayoutBase layout = GetLayout(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		HotFixPackageLayout = new HotFixLayout<SubPackageDownLoadMobileClearItem, ISubPackageDownLoadMobileClearData>(layout, () => new SubPackageDownLoadMobileClearItem
		{
			OnClickToggleCallBack = OnSelectSubItem,
			OnClickHelpBtnCallBack = OnClickHelpBtn
		}, gridActor);
		HotFixManager.SetLocalText(GetText(6), "HotFixSubPackageClearTipsTitle");
		HotFixManager.SetLocalText(GetText(7), "HotFixSubPackageClearTipsTitle_AutoClear");
	}

	protected override void OnHide()
	{
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆上", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆下", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边上键", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边下键", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄右边下键", OnGamePadClick);
		InputDevice.Instance.UnRegisterInputChangeDelegate(OnInputChange);
	}

	protected override void OnShow()
	{
		RefreshView();
		RefreshButton();
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆上", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆下", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边上键", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边下键", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄右边下键", OnGamePadClick);
		InputDevice.Instance.RegisterInputChangeDelegate(OnInputChange);
	}

	private void OnClickConfirmBtn()
	{
		LauncherLog.Instance.Info("HotFixDownSubPackageDownLoadMobileClearPopView ConfirmBtn", default(ReadOnlySpan<(string, object)>));
		if (CurrentSelectInfoIdSet.Count > 0)
		{
			if (ShowConfirmBox != null)
			{
				ShowConfirmBox(() =>
				{
					HotFixManager.ClearSubPackage(new List<int>(CurrentSelectInfoIdSet), HaveSelectVideo);
					ResourceDiffUpdaterManager.Instance.UpdateDecision();
					if (SelectVoiceCodeSet.Count > 0)
					{
						foreach (string item in SelectVoiceCodeSet)
						{
							ResourceDiffUpdaterManager.Instance.VoiceModule.DeleteByAudioCode(item);
						}
					}
					if (OnCloseCallBack != null)
					{
						OnCloseCallBack();
					}
				});
			}
		}
		else
		{
			if (HaveSelectVideo)
			{
				HotFixManager.ClearSubPackage(new List<int>(), HaveSelectVideo);
			}
			ResourceDiffUpdaterManager.Instance.UpdateDecision();
			if (SelectVoiceCodeSet.Count > 0)
			{
				foreach (string item2 in SelectVoiceCodeSet)
				{
					ResourceDiffUpdaterManager.Instance.VoiceModule.DeleteByAudioCode(item2);
				}
			}
			if (OnCloseCallBack != null)
			{
				OnCloseCallBack();
			}
		}
		SetActive(visibility: false);
	}

	private List<ISubPackageDownLoadMobileClearData> GetScrollViewDataList()
	{
		AllCanClearSpace = 0L;
		AllCanSelectItemCount = 0;
		SelectIndex = 0;
		CurrentSelectInfoIdSet.Clear();
		HaveSelectVideo = false;
		SelectVoiceCodeSet.Clear();
		List<ISubPackageDownLoadMobileClearData> list = new List<ISubPackageDownLoadMobileClearData>();
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData = new SubPackageDownLoadMobileClearData
		{
			TitleId = 3
		};
		subPackageDownLoadMobileClearData.HaveVideoCanClear = GetPlotData();
		list.Add(subPackageDownLoadMobileClearData);
		AllCanSelectItemCount++;
		PlotAndSceneSplitIndex = AllCanSelectItemCount - 1;
		ISubPackageDownLoadMobileClearData subPackageDownLoadMobileClearData2 = new SubPackageDownLoadMobileClearData
		{
			TitleId = 2
		};
		subPackageDownLoadMobileClearData2.SceneIdList = GetSceneData();
		list.Add(subPackageDownLoadMobileClearData2);
		AllCanSelectItemCount++;
		SceneAndVoiceSplitIndex = AllCanSelectItemCount - 1;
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
		AllCanSelectItemCount++;
		return list;
	}

	private List<int> GetSceneData()
	{
		List<int> list = new List<int>();
		foreach (int canCleanSceneId in HotFixManager.GetCanCleanSceneIdList())
		{
			long subPackageSpace = HotFixManager.GetSubPackageSpace(canCleanSceneId);
			if (subPackageSpace != 0L)
			{
				list.Add(canCleanSceneId);
				CurrentSelectInfoIdSet.Add(canCleanSceneId);
				AllCanSelectItemCount++;
				AllCanClearSpace += subPackageSpace;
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
		long canCleanVideoSpace = HotFixManager.GetCanCleanVideoSpace();
		HaveSelectVideo = canCleanVideoSpace > 0;
		AllCanClearSpace += canCleanVideoSpace;
		if (canCleanVideoSpace > 0)
		{
			AllCanSelectItemCount++;
		}
		return canCleanVideoSpace > 0;
	}

	private List<string> GetVoiceData()
	{
		List<string> list = new List<string>();
		if (!ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceClearEnable())
		{
			list.Add("");
			return list;
		}
		string packageAudioLanguage = LauncherLanguageLib.Instance.GetPackageAudioLanguage();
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
			if (!(audioCode == packageAudioLanguage))
			{
				LanguageUpdater updater = LanguageUpdateManager.Instance.GetUpdater(audioCode);
				if (updater != null && updater.Status == ELanguageDownloadStatus.Done && ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(audioCode) > 0)
				{
					list.Add(audioCode);
					SelectVoiceCodeSet.Add(audioCode);
					AllCanSelectItemCount++;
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

	private void RefreshView()
	{
		HotFixPackageLayout?.RefreshByData(GetScrollViewDataList());
		SubPackageDownLoadMobileClearItem subPackageDownLoadMobileClearItem = HotFixPackageLayout?.GetLayoutItemByIndex(0) as SubPackageDownLoadMobileClearItem;
		if (InputDevice.Instance.IsInGamepad())
		{
			subPackageDownLoadMobileClearItem?.SelectItem(0);
		}
		else
		{
			subPackageDownLoadMobileClearItem?.UnSelectItem();
		}
		(HotFixPackageLayout?.GetLayoutItemByIndex(1) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
		(HotFixPackageLayout?.GetLayoutItemByIndex(2) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
	}

	private void OnSelectSubItem(int? sceneId, bool isVideo, EToggleState state, string? voiceCode = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (sceneId.HasValue)
			{
				CurrentSelectInfoIdSet.Add(sceneId.Value);
			}
			else if (isVideo)
			{
				HaveSelectVideo = true;
			}
			else if (voiceCode != null)
			{
				SelectVoiceCodeSet.Add(voiceCode);
			}
		}
		else if (sceneId.HasValue)
		{
			CurrentSelectInfoIdSet.Remove(sceneId.Value);
		}
		else if (isVideo)
		{
			HaveSelectVideo = false;
		}
		else if (voiceCode != null)
		{
			SelectVoiceCodeSet.Remove(voiceCode);
		}
		RefreshButton();
	}

	private void RefreshButton()
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(CurrentSelectInfoIdSet.Count > 0 || HaveSelectVideo || SelectVoiceCodeSet.Count > 0);
		long num = (HaveSelectVideo ? HotFixManager.GetCanCleanVideoSpace() : 0);
		foreach (int item in CurrentSelectInfoIdSet)
		{
			num += HotFixManager.GetSubPackageSpace(item);
		}
		foreach (string item2 in SelectVoiceCodeSet)
		{
			long localSizeByAudioCode = ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(item2);
			num += localSizeByAudioCode;
		}
		HotFixManager.SetLocalText(GetText(5), "HotFixSubPackageClearButton", HotFixManager.ByteConverter(num), HotFixManager.ByteConverter(AllCanClearSpace));
	}

	private void OnClickHelpBtn(int type, UUIItem item)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		HotFixSubPackageDownLoadVersionTipsView? versionTipsView = VersionTipsView;
		if (versionTipsView != null)
		{
			UUIItem? rootItem = versionTipsView.GetRootItem();
			if (((rootItem != null) ? new bool?(rootItem.IsUIActiveSelf()) : ((bool?)null)) == true)
			{
				return;
			}
		}
		HotFixSubPackageDownLoadVersionTipsView? versionTipsView2 = VersionTipsView;
		if (versionTipsView2 != null)
		{
			FVectorDouble val = ((USceneComponent)item).D_K2_GetComponentLocation();
			versionTipsView2.RefreshItemByClearType(type, FVectorDouble.op_Implicit(ref val));
		}
		VersionTipsView?.SetActive(visibility: true);
	}

	private void InputAction(bool bPress, string actionName)
	{
		if (bPress)
		{
			if ("手柄左边上键" == actionName || "手柄左摇杆上" == actionName)
			{
				FocusPrev();
			}
			if ("手柄左边下键" == actionName || "手柄左摇杆下" == actionName)
			{
				FocusNext();
			}
		}
	}

	private void FocusPrev()
	{
		SelectCanSelectIndex(Math.Max(0, SelectIndex - 1));
	}

	private void FocusNext()
	{
		SelectCanSelectIndex(Math.Min(AllCanSelectItemCount - 1, SelectIndex + 1));
	}

	private int GetLayoutIndex(int selectIndex)
	{
		if (selectIndex <= PlotAndSceneSplitIndex)
		{
			return 0;
		}
		if (selectIndex <= SceneAndVoiceSplitIndex)
		{
			return 1;
		}
		return 2;
	}

	private int GetSubIndex(int selectIndex)
	{
		if (selectIndex <= PlotAndSceneSplitIndex)
		{
			return selectIndex;
		}
		if (selectIndex <= SceneAndVoiceSplitIndex)
		{
			return selectIndex - (PlotAndSceneSplitIndex + 1);
		}
		return selectIndex - (SceneAndVoiceSplitIndex + 1);
	}

	private void SelectCanSelectIndex(int index)
	{
		if (SelectIndex != index)
		{
			if (SelectIndex >= 0)
			{
				(HotFixPackageLayout?.GetLayoutItemByIndex(GetLayoutIndex(SelectIndex)) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("this.SelectIndex", SelectIndex);
			buffer[1] = ("newIndex", index);
			instance.Info("HotFixDownSubPackageDownLoadMobileClearPopView SelectCanSelectIndex", buffer);
			SelectIndex = index;
			(HotFixPackageLayout?.GetLayoutItemByIndex(GetLayoutIndex(SelectIndex)) as SubPackageDownLoadMobileClearItem)?.SelectItem(GetSubIndex(SelectIndex));
			float num = ((AllCanSelectItemCount > 0) ? ((float)SelectIndex / (float)(AllCanSelectItemCount - 1)) : 0f);
			UUIScrollbarComponent? uiScrollbarComponent = GetUiScrollbarComponent(10);
			if (uiScrollbarComponent != null)
			{
				uiScrollbarComponent.SetValue(num, true);
			}
		}
	}

	private void OnGamePadClick(bool bPress, string actionName)
	{
		if (!bPress)
		{
			return;
		}
		HotFixSubPackageDownLoadVersionTipsView? versionTipsView = VersionTipsView;
		if (versionTipsView != null)
		{
			UUIItem? rootItem = versionTipsView.GetRootItem();
			if (((rootItem != null) ? new bool?(rootItem.IsUIActiveSelf()) : ((bool?)null)) == true)
			{
				return;
			}
		}
		(HotFixPackageLayout?.GetLayoutItemByIndex(GetLayoutIndex(SelectIndex)) as SubPackageDownLoadMobileClearItem)?.OnClickItem(GetSubIndex(SelectIndex));
	}

	private void OnInputChange(EInputControllerType oldControllerType, EInputControllerType newControllerType)
	{
		if (!InputDevice.Instance.IsInGamepad())
		{
			(HotFixPackageLayout?.GetLayoutItemByIndex(0) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
			(HotFixPackageLayout?.GetLayoutItemByIndex(1) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
			(HotFixPackageLayout?.GetLayoutItemByIndex(2) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
		}
		else
		{
			(HotFixPackageLayout?.GetLayoutItemByIndex(0) as SubPackageDownLoadMobileClearItem)?.SelectItem(0);
			(HotFixPackageLayout?.GetLayoutItemByIndex(1) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
			(HotFixPackageLayout?.GetLayoutItemByIndex(2) as SubPackageDownLoadMobileClearItem)?.UnSelectItem();
			SelectIndex = 0;
		}
	}
}
