using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SubPackageDownLoadView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int TitleItem = 0;

		public const int LogoTexture = 1;

		public const int TabVerticalLayout = 2;

		public const int MobileDataToggle = 3;

		public const int SubPackageDyncScrollView = 4;

		public const int StartBtn = 5;

		public const int LeftMemoryText = 6;

		public const int VersionTipsParentItem = 7;

		public const int SubPackageItem = 8;

		public const int StartBtnText = 9;

		public const int ContentItem = 10;

		public const int MobileDataText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageDownLoadView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageDownLoadView subPackageDownLoadView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					subPackageDownLoadView.LevelSequenceBannadHandle = LevelSequencePlayer.GetBanned();
					LevelSequencePlayer.SetBanned(value: false);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = subPackageDownLoadView.GetItem(0);
					subPackageDownLoadView.CaptionItem = new PopupCaptionItem();
					list.Add(subPackageDownLoadView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					subPackageDownLoadView.CaptionItem.SetCloseCallBack(subPackageDownLoadView.CloseSelf);
					subPackageDownLoadView.SubPackageDownLoadItem = new SubPackageDownLoadDynamicItem();
					subPackageDownLoadView.SubPackageDownLoadScrollView = new DynamicScrollView<SubPackageDownLoadItem, SubPackageDownLoadDynamicItem, SubPackageDownLoadDynamicData>(subPackageDownLoadView.GetUIDynScrollViewComponent(4), subPackageDownLoadView.GetItem(8), subPackageDownLoadView.SubPackageDownLoadItem, subPackageDownLoadView.CreateNodeGrid);
					list.Add(subPackageDownLoadView.SubPackageDownLoadScrollView.Init());
					subPackageDownLoadView.TabScrollview = new GenericLayout<SubPackageTab, int>((UUILayoutBase)(object)subPackageDownLoadView.GetVerticalLayout(2), subPackageDownLoadView.InitTabItem);
					subPackageDownLoadView.VersionTipsView = new SubPackageDownLoadVersionTipsView();
					list.Add(subPackageDownLoadView.VersionTipsView.CreateByResourceIdAsync("UiItem_TipsInfo1", subPackageDownLoadView.GetItem(7)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	private static readonly FName StartTag = new FName("Start");

	private static readonly FName CloseTag = new FName("Close");

	private PopupCaptionItem? CaptionItem;

	private DynamicScrollView<SubPackageDownLoadItem, SubPackageDownLoadDynamicItem, SubPackageDownLoadDynamicData>? SubPackageDownLoadScrollView;

	private SubPackageDownLoadVersionTipsView? VersionTipsView;

	private GenericLayout<SubPackageTab, int>? TabScrollview;

	private UUIExtendToggle? CurrentTabToggle;

	private SubPackageDownLoadDynamicItem? SubPackageDownLoadItem;

	private readonly List<SubPackageDownLoadItem> SubPackageDownLoadItemList = new List<SubPackageDownLoadItem>();

	private int CurrentTabType;

	private List<SubPackageDownLoadDynamicData> KeySubPackageDataList = new List<SubPackageDownLoadDynamicData>();

	private List<SubPackageDownLoadDynamicData> ExpendSubPackageDataList = new List<SubPackageDownLoadDynamicData>();

	private TimerHandle? TimerHandle;

	private bool LevelSequenceBannadHandle;

	private SubPackageDownLoadDynamicData? TargetData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIDynScrollViewComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnStartBtnClick)),
			(3, new Action<EToggleState>(OnClickMobileDataToggle))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadState);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackUseCellData, (Action)OnRefreshSubPackUseCellData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)OnRefreshSubPackDownLoadState);
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackUseCellData, (Action)OnRefreshSubPackUseCellData);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		SubPackageDownLoadModel.Instance.UpdaterDownLoadSize();
		SubPackageDownLoadModel.Instance.UpdaterFinishState();
		ResourceManagerController.Instance.ChangeHttpTickFrequency();
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (Platform.Instance.IsPcPlatform())
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
			UUIText? text = GetText(11);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, defaultValue: false);
		extendToggle.SetToggleState((EToggleState)(player ? 1 : 0), false, false, false);
		SubPackageDownLoadViewOpenData param = OpenParam as SubPackageDownLoadViewOpenData;
		List<int> subPackageList = new List<int>();
		if (param?.SubPackageIdList != null)
		{
			for (int i = 0; i < param.SubPackageIdList.Length; i++)
			{
				int num = param.SubPackageIdList[i];
				if (num != 0)
				{
					subPackageList.Add(num);
				}
			}
		}
		List<int> data = new List<int> { 0, 1 };
		TabScrollview?.RefreshByData(data, () =>
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (param != null && subPackageList.Count > 0)
			{
				for (int j = 0; j < subPackageList.Count; j++)
				{
					int num3 = subPackageList[j];
					if (num3 != 0)
					{
						Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(num3);
						if (downLoadSubPackageById.HasValue)
						{
							DownLoadSubPackage value = downLoadSubPackageById.Value;
							if (value.Type == 4)
							{
								TabScrollview?.GetLayoutItemByIndex(1)?.SelectToggle();
								return;
							}
						}
					}
				}
			}
			TabScrollview?.GetLayoutItemByIndex(0)?.SelectToggle();
		});
		string logoPathByLanguage = UiResourceConfig.Instance.GetLogoPathByLanguage("LoginLogo");
		SetTextureByPath(logoPathByLanguage, GetTexture(1));
		if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingNone())
		{
			SubPackageController.Instance.AutoDownLoadKeySubPackage();
		}
		else if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish() && subPackageList.Count > 0)
		{
			UniTaskExtensions.Forget(SubPackageController.Instance.PrioritySubPackageDownLoading(subPackageList));
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshDownLoadState();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		if (param != null)
		{
			CaptionItem?.SetCloseBtnActive(param.IsShowCloseBtn);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!param.IsShowCloseBtn);
			((UUIItem)GetText(9)).SetUIActive(!param.IsShowCloseBtn);
		}
		else
		{
			CaptionItem?.SetCloseBtnActive(state: true);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			((UUIItem)GetText(9)).SetUIActive(false);
		}
		RefreshFreeSpace();
		RefreshStartBtn();
		var (flag, notFinishedList) = SubPackageDownLoadModel.Instance.CheckGuideQuestNeedDownLoad();
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageRecommendConfirm);
			long num2 = 0L;
			foreach (int item in notFinishedList)
			{
				num2 += SubPackageDownLoadModel.Instance.GetSubPackageSpace(item);
			}
			confirmBoxDataNew.SetTextArgs(SubPackageDownLoadModel.Instance.ByteConverter(num2));
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(SubPackageController.Instance.PrioritySubPackageDownLoading(notFinishedList));
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		}
		AniPlay(StartTag);
	}

	private void RefreshDownLoadState()
	{
		for (int i = 0; i < SubPackageDownLoadItemList.Count; i++)
		{
			SubPackageDownLoadItemList[i].RefreshDownLoadState();
		}
	}

	private void RefreshFreeSpace()
	{
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "SubPackageDownLoad_FreeSpace", new _003C_003Ez__ReadOnlySingleElementList<object>(SubPackageDownLoadModel.Instance.ByteConverter(freeSpace)));
	}

	protected override void OnBeforeHide()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AniPlay(CloseTag);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.SetBanned(LevelSequenceBannadHandle);
		ResourceManagerController.Instance.RestoreHttpTickFrequency();
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private SubPackageDownLoadItem CreateNodeGrid(SubPackageDownLoadDynamicData data, UUIItem uiItem, int index)
	{
		SubPackageDownLoadItem subPackageDownLoadItem = new SubPackageDownLoadItem();
		subPackageDownLoadItem.OnClickCallBack = OnClickSubPackageDownLoadVersionCallBack;
		subPackageDownLoadItem.OnClickHelpBtnCallBack = OnClickSubPackageDownLoadVersionTipsCallBack;
		subPackageDownLoadItem.OnClickBtnCallBack = OnClickChileItemBtn;
		SubPackageDownLoadItemList.Add(subPackageDownLoadItem);
		return subPackageDownLoadItem;
	}

	private SubPackageTab InitTabItem()
	{
		return new SubPackageTab
		{
			OnClickCallBack = OnClickTabCallBack
		};
	}

	private void OnClickSubPackageDownLoadVersionCallBack(int versionId, bool isShowSubItem)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		List<SubPackageDownLoadDynamicData> list = ((CurrentTabType == 0) ? KeySubPackageDataList : ExpendSubPackageDataList);
		DownLoadSubPackage val;
		if (isShowSubItem)
		{
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].VersionId == versionId)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return;
			}
			list[num].IsShowItem = true;
			IReadOnlyList<DownLoadSubPackage> readOnlyList = SubPackageConfig.Instance.GetDownLoadSubPackageListByVersion(versionId) ?? new List<DownLoadSubPackage>();
			List<SubPackageDownLoadDynamicData> list2 = new List<SubPackageDownLoadDynamicData>();
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				SubPackageDownLoadDynamicData subPackageDownLoadDynamicData = new SubPackageDownLoadDynamicData();
				val = readOnlyList[j];
				subPackageDownLoadDynamicData.SubPackageId = val.Id;
				list2.Add(subPackageDownLoadDynamicData);
			}
			foreach (int item in SubPackageDownLoadModel.Instance.GetDynamicRecallItemsByVersion(versionId))
			{
				SubPackageDownLoadDynamicData subPackageDownLoadDynamicData2 = new SubPackageDownLoadDynamicData();
				subPackageDownLoadDynamicData2.SubPackageId = item;
				subPackageDownLoadDynamicData2.IsDynamicRecall = true;
				list2.Add(subPackageDownLoadDynamicData2);
			}
			list2.Sort(SortSubPackage);
			list.InsertRange(num + 1, list2);
		}
		else
		{
			HashSet<int> hashSet = new HashSet<int>(SubPackageDownLoadModel.Instance.GetDynamicRecallItemsByVersion(versionId));
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].VersionId == versionId)
				{
					list[k].IsShowItem = false;
				}
				int? subPackageId = list[k].SubPackageId;
				if (!subPackageId.HasValue || subPackageId.Value == 0)
				{
					continue;
				}
				if (list[k].IsDynamicRecall)
				{
					if (hashSet.Contains(subPackageId.Value))
					{
						list.RemoveAt(k);
						k--;
					}
					continue;
				}
				Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(subPackageId.Value);
				if (downLoadSubPackageById.HasValue)
				{
					val = downLoadSubPackageById.Value;
					if (val.Version == versionId)
					{
						list.RemoveAt(k);
						k--;
					}
				}
			}
		}
		SubPackageDownLoadScrollView?.RefreshByData(list.ToArray(), keepContentPosition: true, skipGridAnim: true);
		SubPackageDownLoadScrollView?.BindLateUpdate((float _) =>
		{
			for (int l = 0; l < SubPackageDownLoadItemList.Count; l++)
			{
				SubPackageDownLoadItem subPackageDownLoadItem = SubPackageDownLoadItemList[l];
				SubPackageDownLoadDynamicData? data = subPackageDownLoadItem.GetData();
				if (data != null && data.VersionId == versionId)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(subPackageDownLoadItem.GetInteractItem(), checkDirty: true, waitListenerActive: true);
					break;
				}
			}
			SubPackageDownLoadScrollView?.UnBindLateUpdate();
		});
	}

	private void OnRefreshSubPackageDownLoadByPriority()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		List<SubPackageDownLoadDynamicData> list = new List<SubPackageDownLoadDynamicData>();
		List<SubPackageDownLoadDynamicData> list2 = ((CurrentTabType == 0) ? KeySubPackageDataList : ExpendSubPackageDataList);
		for (int i = 0; i < list2.Count; i++)
		{
			SubPackageDownLoadDynamicData subPackageDownLoadDynamicData = list2[i];
			if (subPackageDownLoadDynamicData.SubPackageId.HasValue && subPackageDownLoadDynamicData.SubPackageId.Value != 0)
			{
				continue;
			}
			list.Add(subPackageDownLoadDynamicData);
			if (!subPackageDownLoadDynamicData.IsShowItem)
			{
				continue;
			}
			IReadOnlyList<DownLoadSubPackage> readOnlyList = SubPackageConfig.Instance.GetDownLoadSubPackageListByVersion(subPackageDownLoadDynamicData.VersionId.Value) ?? new List<DownLoadSubPackage>();
			List<SubPackageDownLoadDynamicData> list3 = new List<SubPackageDownLoadDynamicData>();
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				SubPackageDownLoadDynamicData subPackageDownLoadDynamicData2 = new SubPackageDownLoadDynamicData();
				DownLoadSubPackage val = readOnlyList[j];
				subPackageDownLoadDynamicData2.SubPackageId = val.Id;
				list3.Add(subPackageDownLoadDynamicData2);
			}
			foreach (int item in SubPackageDownLoadModel.Instance.GetDynamicRecallItemsByVersion(subPackageDownLoadDynamicData.VersionId.Value))
			{
				SubPackageDownLoadDynamicData subPackageDownLoadDynamicData3 = new SubPackageDownLoadDynamicData();
				subPackageDownLoadDynamicData3.SubPackageId = item;
				subPackageDownLoadDynamicData3.IsDynamicRecall = true;
				list3.Add(subPackageDownLoadDynamicData3);
			}
			list3.Sort(SortSubPackage);
			list.AddRange(list3);
		}
		if (CurrentTabType == 0)
		{
			KeySubPackageDataList = list;
			SubPackageDownLoadScrollView?.RefreshByData(KeySubPackageDataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
		}
		else
		{
			ExpendSubPackageDataList = list;
			SubPackageDownLoadScrollView?.RefreshByData(ExpendSubPackageDataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
		}
		SubPackageDownLoadScrollView?.BindLateUpdate((float _) =>
		{
			for (int k = 0; k < SubPackageDownLoadItemList.Count; k++)
			{
				SubPackageDownLoadItem subPackageDownLoadItem = SubPackageDownLoadItemList[k];
				SubPackageDownLoadDynamicData data = subPackageDownLoadItem.GetData();
				if ((data != null && data.VersionId.HasValue && data.VersionId.Value != 0 && data.VersionId == TargetData?.VersionId) || (data != null && data.SubPackageId.HasValue && data.SubPackageId.Value != 0 && data.SubPackageId == TargetData?.SubPackageId))
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(subPackageDownLoadItem.GetInteractItem(), checkDirty: true, waitListenerActive: true);
					break;
				}
			}
			TargetData = null;
			SubPackageDownLoadScrollView?.UnBindLateUpdate();
		});
		RefreshStartBtn();
	}

	private void OnRefreshSubPackUseCellData()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState((EToggleState)1, true, false, false);
	}

	private int SortSubPackage(SubPackageDownLoadDynamicData a, SubPackageDownLoadDynamicData b)
	{
		ESubPackageDownLoadState subPackageDownLoadItemStateById = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(a.SubPackageId.Value);
		ESubPackageDownLoadState subPackageDownLoadItemStateById2 = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(b.SubPackageId.Value);
		if (subPackageDownLoadItemStateById != subPackageDownLoadItemStateById2)
		{
			return subPackageDownLoadItemStateById - subPackageDownLoadItemStateById2;
		}
		int num = SubPackageDownLoadModel.Instance.SubPackageDownLoadList.IndexOf(a.SubPackageId.Value);
		int num2 = SubPackageDownLoadModel.Instance.SubPackageDownLoadList.IndexOf(b.SubPackageId.Value);
		if (num == num2 && num == -1)
		{
			return CompareBySortId(a, b);
		}
		if (num != num2 && (num == -1 || num2 == -1))
		{
			return num2 - num;
		}
		if (num != num2)
		{
			return num - num2;
		}
		return CompareBySortId(a, b);
	}

	private int CompareBySortId(SubPackageDownLoadDynamicData a, SubPackageDownLoadDynamicData b)
	{
		int subPackageSortId = GetSubPackageSortId(a.SubPackageId.Value);
		int subPackageSortId2 = GetSubPackageSortId(b.SubPackageId.Value);
		if (subPackageSortId != subPackageSortId2)
		{
			return subPackageSortId2 - subPackageSortId;
		}
		return a.SubPackageId.Value - b.SubPackageId.Value;
	}

	private int GetSubPackageSortId(int subPackageId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (SubPackageDefine.IsDynamicRecallId(subPackageId))
		{
			return 0;
		}
		Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(subPackageId);
		if (!downLoadSubPackageById.HasValue)
		{
			return 0;
		}
		DownLoadSubPackage valueOrDefault = downLoadSubPackageById.GetValueOrDefault();
		return valueOrDefault.SortId;
	}

	private void OnRefreshSubPackDownLoadState()
	{
		RefreshFreeSpace();
		RefreshStartBtn();
	}

	private void OnClickSubPackageDownLoadVersionTipsCallBack(int versionId, UUIItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)item).D_K2_GetComponentLocation();
		FVectorDouble val2 = new FVectorDouble();
		val2.X = val.X;
		val2.Z = val.Z;
		FVectorDouble vector = val2;
		VersionTipsView?.RefreshItem(versionId, vector);
		VersionTipsView?.SetUiActive(visibility: true);
	}

	private void OnClickTabCallBack(UUIExtendToggle toggle, int type)
	{
		UUIExtendToggle? currentTabToggle = CurrentTabToggle;
		if (currentTabToggle != null)
		{
			currentTabToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentTabToggle = toggle;
		CurrentTabType = type;
		RefreshSubPackageDownLoadScrollView(type);
	}

	private void RefreshSubPackageDownLoadScrollView(int type)
	{
		switch (type)
		{
		case 0:
			if (KeySubPackageDataList.Count <= 0)
			{
				KeySubPackageDataList = new List<SubPackageDownLoadDynamicData>(SubPackageDownLoadModel.Instance.GetKeySubPackageData());
			}
			SubPackageDownLoadScrollView?.RefreshByData(KeySubPackageDataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
			break;
		case 1:
			if (ExpendSubPackageDataList.Count <= 0)
			{
				ExpendSubPackageDataList = new List<SubPackageDownLoadDynamicData>(SubPackageDownLoadModel.Instance.GetExpendSubPackageData());
			}
			SubPackageDownLoadScrollView?.RefreshByData(ExpendSubPackageDataList.ToArray(), keepContentPosition: true, skipGridAnim: true);
			break;
		}
	}

	private void OnStartBtnClick()
	{
		if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish())
		{
			CloseMe();
			CustomPromise? loginPrepareResCheckPromise = ResourceManagerController.Instance.LoginPrepareResCheckPromise;
			if (loginPrepareResCheckPromise != null)
			{
				loginPrepareResCheckPromise.SetResult();
			}
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KeySubPackageDownLoadConfirm);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(SubPackageController.Instance.RestartSubPackageDownLoading(1));
		};
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
	}

	private void OnClickMobileDataToggle(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, flag);
		int currentDownLoadId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
		if (!flag && SubPackageDownLoadModel.Instance.NetworkListener.GetNetworkType() == 3 && currentDownLoadId > 0)
		{
			SubPackageController.Instance.StopSubPackageDownLoading(currentDownLoadId);
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageDownloadCellNetworkConfirm);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				ConfirmBoxController.Instance.CloseConfirmBoxView();
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				OnRefreshSubPackUseCellData();
				UniTaskExtensions.Forget(SubPackageController.Instance.RestartSubPackageDownLoading(currentDownLoadId));
			};
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		}
	}

	private void RefreshStartBtn()
	{
		bool selfInteractive = SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish();
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}

	public void AniPlay(FName tag)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(10);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()), tag) : null);
		}
		TArray<UActorComponent> val = (TArray<UActorComponent>)obj;
		if (val != null && val.Num() > 0)
		{
			UActorComponent val2 = val.Get(0);
			UActorComponent obj2 = ((val2 is UUIInturnAnimController) ? val2 : null);
			if (obj2 != null)
			{
				((UUIInturnAnimController)obj2).Play("", -1, false);
			}
		}
	}

	private void OnClickChileItemBtn(SubPackageDownLoadDynamicData data)
	{
		TargetData = data;
	}

	static SubPackageDownLoadView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
