using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.SubView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class DirectTrainDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EDetailComponents
	{
		ItemCaption,
		ItemBg,
		TxtTitle,
		SpriteBg,
		TxtTag,
		TxtSubTitle,
		ItemContent,
		TxtDescription,
		LayoutHighlightTab,
		HighlightTabPrefab,
		BtnConfirm,
		ItemFinish,
		ItemBanned
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBgPrefabAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DirectTrainDetailView _003C_003E4__this;

		public string resourceId;

		public UUIItem root;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DirectTrainDetailView directTrainDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010a;
					}
					if (directTrainDetailView.BgPanel == null)
					{
						goto IL_008c;
					}
					val2 = directTrainDetailView.BgPanel.CloseMeAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadBgPrefabAsync_003Ed__18>(ref val2, ref this);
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
				directTrainDetailView.BgPanel = null;
				goto IL_008c;
				IL_010a:
				val.GetResult();
				goto end_IL_000e;
				IL_008c:
				DirectTrainDetailBgPanel directTrainDetailBgPanel = (directTrainDetailView.BgPanel = new DirectTrainDetailBgPanel());
				directTrainDetailView.LoadedBgResourceId = resourceId;
				UniTask val3 = directTrainDetailBgPanel.CreateThenShowByResourceIdAsync(resourceId, root);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadBgPrefabAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_010a;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DirectTrainDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DirectTrainDetailView directTrainDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					directTrainDetailView.VmData = directTrainDetailView.OpenParam as DirectTrainSubActivityViewModel;
					directTrainDetailView.CaptionItem = new PopupCaptionItem();
					UUIItem item = directTrainDetailView.GetItem(12);
					List<UniTask> list = new List<UniTask> { directTrainDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)directTrainDetailView.GetItem(0)).GetOwner()) };
					if (item != null)
					{
						directTrainDetailView.BannedPanel = new FunctionalPanelConditionLock();
						list.Add(directTrainDetailView.BannedPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					}
					list.Add(directTrainDetailView.RefreshBgPrefabAsync());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				directTrainDetailView.CaptionItem.SetCloseCallBack(directTrainDetailView.OnCloseView);
				directTrainDetailView.CaptionItem.SetHelpCallBack(directTrainDetailView.OnClickHelp);
				directTrainDetailView.BannedPanel?.SetUiActive(visibility: false);
				directTrainDetailView.BtnConfirmItem = new ButtonItem(((ULGUIBehaviour)directTrainDetailView.GetButton(10)).RootUIComp.Get());
				directTrainDetailView.BtnConfirmItem.SetFunction(directTrainDetailView.OnBtnConfirmClick);
				UUIHorizontalLayout horizontalLayout = directTrainDetailView.GetHorizontalLayout(8);
				if (horizontalLayout != null)
				{
					directTrainDetailView.TabLayout = new GenericLayout<DirectTrainHighlightTabItem, IHighlightTabData>((UUILayoutBase)(object)horizontalLayout, directTrainDetailView.CreateHighlightTabItem);
				}
				directTrainDetailView.LevelSequencePlayer = new LevelSequencePlayer(directTrainDetailView.RootItem);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBgPrefabAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DirectTrainDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DirectTrainDetailView directTrainDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (!string.IsNullOrEmpty(directTrainDetailView.VmData?.BgPrefabResourceId))
				{
					UUIItem item = directTrainDetailView.GetItem(1);
					if (item != null)
					{
						string bgPrefabResourceId = directTrainDetailView.VmData.BgPrefabResourceId;
						if (directTrainDetailView.BgPanel == null || !(directTrainDetailView.LoadedBgResourceId == bgPrefabResourceId))
						{
							UniTask val2 = directTrainDetailView.LoadBgPrefabAsync(bgPrefabResourceId, item);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgPrefabAsync_003Ed__17>(ref val, ref this);
								return;
							}
							goto IL_00c0;
						}
					}
				}
				goto end_IL_000e;
				IL_00c0:
				val.GetResult();
				end_IL_000e:;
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DirectTrainHighlightTabItem, IHighlightTabData>? TabLayout;

	private DirectTrainSubActivityViewModel? VmData;

	private DirectTrainDetailBgPanel? BgPanel;

	private FunctionalPanelConditionLock? BannedPanel;

	private ButtonItem? BtnConfirmItem;

	private string LoadedBgResourceId = "";

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	private void OnRefreshSubPackageDownLoadByPriority()
	{
		if (VmData != null)
		{
			RefreshButtonState();
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (VmData != null)
		{
			UniTaskExtensions.Forget(ActivityDirectTrainHelper.RequestThroughTrainFinishViewAsync(VmData.SubActivityId));
			ActivityDirectTrainModel.Instance.AlreadyStartView = true;
			SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.DirectTrain);
			DirectTrainModel.Instance?.MarkSubActivityAsRead(VmData.SubActivityId);
			CaptionItem?.SetTitle(VmData.Name);
			GetText(2).SetText(VmData.Name, true);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), VmData.VersionTitle);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), VmData.SubTitle);
			if (!string.IsNullOrEmpty(VmData.ButtonText))
			{
				BtnConfirmItem?.SetLocalTextNew(VmData.ButtonText);
			}
			RefreshButtonState();
			RefreshHighlightTabs();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshBgPrefabAsync_003Ed__17))]
	private UniTask RefreshBgPrefabAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBgPrefabAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBgPrefabAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadBgPrefabAsync_003Ed__18))]
	private UniTask LoadBgPrefabAsync(string resourceId, UUIItem root)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBgPrefabAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.root = root;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBgPrefabAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshButtonState()
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		if (VmData == null)
		{
			return;
		}
		DirectTrainSubActivityViewModel vm = VmData;
		UUIItem item = GetItem(11);
		UUIButtonComponent button = GetButton(10);
		if (!vm.IsUnLock)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(vm.ConditionGroupId);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				BannedPanel?.SetTextByTextId(conditionGroupHintText);
			}
			BannedPanel?.SetButtonVisible(bVisible: true);
			if (BannedPanel != null)
			{
				BannedPanel.ButtonCallBack = () =>
				{
					vm.OpenConditionView();
				};
			}
			BannedPanel?.SetUiActive(visibility: true);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(false);
				}
			}
			return;
		}
		if (vm.IsFinish)
		{
			BannedPanel?.SetUiActive(visibility: false);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (button != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
			return;
		}
		if (!vm.HasSubPackage())
		{
			BannedPanel?.SetTextByTextId("SubPackageDownLoad_ActivityLock_Des");
			BannedPanel?.SetButtonVisible(bVisible: true);
			if (BannedPanel != null)
			{
				BannedPanel.ButtonCallBack = () =>
				{
					vm.OpenSubPackageDownLoadConfirm();
				};
			}
			BannedPanel?.SetUiActive(visibility: true);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (button != null)
			{
				UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val3 != null)
				{
					val3.SetUIActive(false);
				}
			}
			return;
		}
		BannedPanel?.SetUiActive(visibility: false);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (button != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
	}

	private void RefreshHighlightTabs()
	{
		if (VmData == null || TabLayout == null)
		{
			return;
		}
		TabLayout.RefreshByData(VmData.HighlightList, () =>
		{
			if (VmData.HighlightList.Count > 0)
			{
				TabLayout.SelectGridProxy(0, fireEvent: true);
			}
		});
	}

	private void OnHighlightTabSelected(IHighlightTabData selectedData)
	{
		for (int i = 0; i < VmData.HighlightList.Count; i++)
		{
			IHighlightTabData highlightTabData = VmData.HighlightList[i];
			TabLayout.GetLayoutItemByIndex(i)?.RefreshToggleState(highlightTabData.Id == selectedData.Id);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), selectedData.FeatureDesc);
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private DirectTrainHighlightTabItem CreateHighlightTabItem()
	{
		DirectTrainHighlightTabItem directTrainHighlightTabItem = new DirectTrainHighlightTabItem();
		directTrainHighlightTabItem.SetOnSelectCallback(OnHighlightTabSelected);
		return directTrainHighlightTabItem;
	}

	private void OnBtnConfirmClick(int _)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (VmData == null)
		{
			return;
		}
		DirectTrainSubActivityViewModel vm = VmData;
		vm.ReportGotoQuest();
		vm.MarkGotoRedDotDisplayed();
		int skipQuestId = vm.GetSkipQuestId();
		if ((int)vm.GetSkipQuestState() != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, skipQuestId);
			return;
		}
		var (flag, text) = vm.CheckDoubleConfirm();
		if (!flag)
		{
			if (!string.IsNullOrEmpty(text))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(text);
			}
		}
		else
		{
			ISkipMainQuestWindowParam param = new ISkipMainQuestWindowParam
			{
				SkipCallBack = skipCallBack,
				ActivityId = vm.SubActivityId
			};
			UiManager.Instance.OpenView(EUiViewName.SkipMainQuestWindowView, param);
		}
		void skipCallBack()
		{
			vm.RequestThroughTrain(() =>
			{
				if (vm.OpenQuestViewOnConfirm)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, skipQuestId);
				}
				else
				{
					UiManager.Instance.ResetToBattleView();
				}
			});
		}
	}

	private void OnCloseView()
	{
		UiManager.Instance.CloseView(EUiViewName.DirectTrainDetailView);
	}

	private void OnClickHelp()
	{
		int num = VmData?.HelpId ?? 0;
		if (num > 0)
		{
			HelpController.Instance.OpenHelpById(num);
		}
	}
}
