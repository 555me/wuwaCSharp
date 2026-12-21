using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class RoleTeachingView : UiTabViewBase
{
	private enum EComponent
	{
		TabLayout,
		TabItem,
		RolePanel,
		BasicTrainingPanel
	}

	private class RoleTeachingTabItem : GridProxyAbstract<ERoleTeachingTab>
	{
		private enum EComponent
		{
			Toggle = 0,
			NameText = 2,
			CompleteTag = 3
		}

		public Action<ERoleTeachingTab>? OnClickToggle;

		public ERoleTeachingTab TabType { get; private set; }

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggle));
			BtnBindInfo = list2;
		}

		public override void Refresh(ERoleTeachingTab data, bool isSelected, int gridIndex)
		{
			TabType = data;
			SetSelected(isSelected, immediate: true);
			GetItem(3).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), (data == ERoleTeachingTab.RoleTeaching) ? "DetectionText_6_Text" : "DetectionText_62_Text");
		}

		public void SetSelected(bool selected, bool immediate)
		{
			GetExtendToggle(0).SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, immediate);
		}

		public void SyncToggleGroupSelection()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}

		private void OnToggle(EToggleState state)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				OnClickToggle?.Invoke(TabType);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTeachingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTeachingView roleTeachingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0174;
					}
					roleTeachingView.TabLayout = new GenericLayout<RoleTeachingTabItem, ERoleTeachingTab>((UUILayoutBase)(object)roleTeachingView.GetHorizontalLayout(0), roleTeachingView.CreateTabItem);
					roleTeachingView.RolePanel = new RoleTeachingRolePanel();
					roleTeachingView.BasicTrainingPanel = new RoleTeachingBasicTrainingPanel();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						roleTeachingView.RolePanel.CreateByActorAsync(((UActorComponent)roleTeachingView.GetItem(2)).GetOwner()),
						roleTeachingView.BasicTrainingPanel.CreateByActorAsync(((UActorComponent)roleTeachingView.GetItem(3)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				roleTeachingView.BasicTrainingPanel.SetActive(visibility: false);
				val2 = roleTeachingView.TabLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<ERoleTeachingTab>(new ERoleTeachingTab[2]
				{
					ERoleTeachingTab.RoleTeaching,
					ERoleTeachingTab.BasicTraining
				}));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_0174;
				IL_0174:
				val.GetResult();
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

	private const int TEACHING_HELP_GROUP_ID = 844;

	private GenericLayout<RoleTeachingTabItem, ERoleTeachingTab>? TabLayout;

	private RoleTeachingRolePanel? RolePanel;

	private RoleTeachingBasicTrainingPanel? BasicTrainingPanel;

	private int? PendingRoleId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, 844);
		ERoleTeachingTab type = ERoleTeachingTab.RoleTeaching;
		PendingRoleId = null;
		if (ExtraParams is AdventureGuideViewOpenData { OpenTabViewName: var openTabViewName } adventureGuideViewOpenData && openTabViewName == EUiTabViewName.RoleTeachingView)
		{
			type = adventureGuideViewOpenData.RoleTeachingTab;
			int? openParam = adventureGuideViewOpenData.OpenParam;
			if (openParam.HasValue && openParam.GetValueOrDefault() > 0)
			{
				PendingRoleId = adventureGuideViewOpenData.OpenParam;
			}
			adventureGuideViewOpenData.OpenParam = null;
			adventureGuideViewOpenData.RoleTeachingTab = ERoleTeachingTab.RoleTeaching;
		}
		SelectTab(type, immediate: true);
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Start");
	}

	protected override void OnBeforeHide()
	{
		UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
	}

	protected override void OnBeforeDestroy()
	{
		TabLayout?.ClearChildren();
		TabLayout = null;
		RolePanel = null;
		BasicTrainingPanel = null;
		PendingRoleId = null;
	}

	private RoleTeachingTabItem CreateTabItem()
	{
		return new RoleTeachingTabItem
		{
			OnClickToggle = (ERoleTeachingTab type) =>
			{
				SelectTab(type);
			}
		};
	}

	private void SelectTab(ERoleTeachingTab type, bool immediate = false)
	{
		List<RoleTeachingTabItem> layoutItemList = TabLayout.GetLayoutItemList();
		foreach (RoleTeachingTabItem item in layoutItemList)
		{
			item.SetSelected(item.TabType == type, immediate);
		}
		layoutItemList.Find((RoleTeachingTabItem item) => item.TabType == type).SyncToggleGroupSelection();
		bool flag = type == ERoleTeachingTab.RoleTeaching;
		RolePanel?.SetActive(flag);
		BasicTrainingPanel?.SetActive(!flag);
		if (flag)
		{
			int? pendingRoleId = PendingRoleId;
			PendingRoleId = null;
			RolePanel?.Refresh(pendingRoleId);
		}
		else
		{
			BasicTrainingPanel?.Refresh();
		}
		if (!immediate)
		{
			UiViewSequence.PlaySequence("Switch");
		}
	}
}
