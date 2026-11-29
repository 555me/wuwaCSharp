using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeModeTipsView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class EChildType
	{
		public const int CaptionItem = 0;

		public const int GroupNameText = 1;

		public const int LeftButton = 2;

		public const int LeftButtonInteractionGroup = 3;

		public const int RightButton = 4;

		public const int RightButtonInteractionGroup = 5;

		public const int RowVerticalItem = 6;

		public const int ChangeModeRowItem = 7;

		public const int ConfirmButton = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChangeModeTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChangeModeTipsView changeModeTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IChangeKeyMode changeKeyMode = changeModeTipsView.OpenParam as IChangeKeyMode;
					changeModeTipsView.ChangeKeyModeData = new ChangeKeyModeData(changeKeyMode);
					changeModeTipsView.GroupIndex = changeModeTipsView.ChangeKeyModeData.DefaultGroupIndex;
					IChangeKeyModeGroup[] changeKeyModeGroupList = changeKeyMode.ChangeKeyModeGroupList;
					for (int i = 0; i < changeKeyModeGroupList.Length; i++)
					{
						int defaultKeyModeRowIndex = changeKeyModeGroupList[i].DefaultKeyModeRowIndex;
						changeModeTipsView.EditRowIndexMap.Add(i, defaultKeyModeRowIndex);
					}
					changeModeTipsView.OnConfirmCallback = changeKeyMode.OnConfirmCallback;
					changeModeTipsView.CaptionItem = new PopupCaptionItem(changeModeTipsView.GetItem(0));
					changeModeTipsView.CaptionItem?.SetTitleByTextIdAndArgNew(changeModeTipsView.ChangeKeyModeData.TitleName);
					changeModeTipsView.CaptionItem?.SetCloseCallBack(changeModeTipsView.OnCloseButtonClicked);
					UUIItem? item = changeModeTipsView.GetItem(7);
					item.SetUIActive(false);
					AActor owner = ((UActorComponent)item).GetOwner();
					UUIItem item2 = changeModeTipsView.GetItem(6);
					ChangeKeyModeGroupData changeKeyModeGroupData = changeModeTipsView.ChangeKeyModeData.GetChangeKeyModeGroupDataList()[changeModeTipsView.GroupIndex];
					List<UniTask> list = new List<UniTask>();
					IEnumerator<ChangeKeyModeRowData> enumerator = changeKeyModeGroupData.GetChangeKeyModeRowDataList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ChangeKeyModeRowData current = enumerator.Current;
							AActor actor = LguiUtil.Instance.DuplicateActor((owner is AUIBaseActor) ? owner : null, (USceneComponent?)(object)item2);
							ChangeModeRowView changeModeRowView = new ChangeModeRowView();
							changeModeRowView.BindOnSelected(changeModeTipsView.OnSelectedRowView);
							UniTask item3 = changeModeRowView.CreateThenShowByActorAsync(actor, current);
							changeModeTipsView.ChangeModeRowViewList.Add(changeModeRowView);
							list.Add(item3);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				bool flag = Info.Instance.IsHomeConsolePlatform();
				bool flag2 = Platform.Instance.IsAndroidPlatform();
				bool flag3 = Platform.Instance.IsIOSPlatform();
				bool flag4 = flag | flag2 | flag3;
				UUIButtonComponent? button = changeModeTipsView.GetButton(2);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag4);
				}
				UUIButtonComponent? button2 = changeModeTipsView.GetButton(4);
				if (button2 != null)
				{
					((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!flag4);
				}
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

	private ChangeKeyModeData? ChangeKeyModeData;

	private PopupCaptionItem? CaptionItem;

	private int GroupIndex;

	private readonly Dictionary<int, int> EditRowIndexMap = new Dictionary<int, int>();

	private readonly List<ChangeModeRowView> ChangeModeRowViewList = new List<ChangeModeRowView>();

	private ChangeModeRowView? SelectedRowView;

	private Action<Dictionary<int, int>>? OnConfirmCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIInteractionGroup)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIInteractionGroup)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnConfirmButtonClicked)),
			(2, new Action(OnLeftButtonClicked)),
			(4, new Action(OnRightButtonClicked))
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
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		SelectedRowView = null;
		ChangeModeRowViewList.Clear();
	}

	private void Refresh()
	{
		RefreshGroupName();
		RefreshDefaultSelected();
		RefreshLeftAndRightButtonEnable();
		RefreshRowView();
	}

	private void RefreshGroupName()
	{
		if (ChangeKeyModeData != null)
		{
			ChangeKeyModeGroupData changeKeyModeGroupData = ChangeKeyModeData.GetChangeKeyModeGroupDataList()[GroupIndex];
			if (changeKeyModeGroupData != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), changeKeyModeGroupData.GroupName);
			}
		}
	}

	private void RefreshDefaultSelected()
	{
		SelectedRowView?.SetSelected(bSelected: false);
		if (ChangeKeyModeData != null && ChangeKeyModeData.GetChangeKeyModeGroupDataList()[GroupIndex] != null)
		{
			int valueOrDefault = EditRowIndexMap.GetValueOrDefault(GroupIndex, 0);
			(SelectedRowView = ChangeModeRowViewList[valueOrDefault])?.SetSelected(bSelected: true);
		}
	}

	public void RefreshLeftAndRightButtonEnable()
	{
		if (ChangeKeyModeData != null)
		{
			int maxGroupIndex = ChangeKeyModeData.GetMaxGroupIndex();
			UUIInteractionGroup interactionGroup = GetInteractionGroup(3);
			UUIInteractionGroup interactionGroup2 = GetInteractionGroup(5);
			bool flag = GroupIndex > 0;
			bool flag2 = GroupIndex < maxGroupIndex;
			if (interactionGroup.GetInteractable() != flag)
			{
				interactionGroup.SetInteractable(flag);
			}
			if (interactionGroup2.GetInteractable() != flag2)
			{
				interactionGroup2.SetInteractable(flag2);
			}
		}
	}

	public void RefreshRowView()
	{
		if (ChangeKeyModeData == null)
		{
			return;
		}
		ChangeKeyModeGroupData changeKeyModeGroupData = ChangeKeyModeData.GetChangeKeyModeGroupDataList()[GroupIndex];
		if (changeKeyModeGroupData != null)
		{
			IReadOnlyList<ChangeKeyModeRowData> changeKeyModeRowDataList = changeKeyModeGroupData.GetChangeKeyModeRowDataList();
			for (int i = 0; i < ChangeModeRowViewList.Count; i++)
			{
				ChangeModeRowView changeModeRowView = ChangeModeRowViewList[i];
				ChangeKeyModeRowData changeKeyModeRowData = changeKeyModeRowDataList[i];
				changeModeRowView.Refresh(changeKeyModeRowData);
			}
		}
	}

	private void OnCloseButtonClicked()
	{
		CloseMe();
	}

	private void OnConfirmButtonClicked()
	{
		if (SelectedRowView?.ChangeKeyModeRowData == null)
		{
			CloseMe();
			return;
		}
		if (OnConfirmCallback != null)
		{
			OnConfirmCallback(EditRowIndexMap);
		}
		CloseMe();
	}

	private void OnLeftButtonClicked()
	{
		int num = Math.Max(GroupIndex - 1, 0);
		if (num != GroupIndex)
		{
			GroupIndex = num;
			Refresh();
		}
	}

	private void OnRightButtonClicked()
	{
		int maxGroupIndex = ChangeKeyModeData.GetMaxGroupIndex();
		int num = Math.Min(GroupIndex + 1, maxGroupIndex);
		if (num != GroupIndex)
		{
			GroupIndex = num;
			Refresh();
		}
	}

	private void OnSelectedRowView(ChangeModeRowView changeModeRowView)
	{
		ChangeKeyModeRowData changeKeyModeRowData = changeModeRowView.ChangeKeyModeRowData;
		if (changeKeyModeRowData != null)
		{
			SelectedRowView?.SetSelected(bSelected: false);
			SelectedRowView = changeModeRowView;
			EditRowIndexMap[GroupIndex] = changeKeyModeRowData.Index;
		}
	}
}
