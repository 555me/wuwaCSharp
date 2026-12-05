using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int EndingTabItem = 1;

		public const int CgTabItem = 2;

		public const int OpTabItem = 3;

		public const int TabContentItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryView solarSchoolGalleryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolGalleryView.CaptionItem = new SolarSchoolShortCaptionItem();
					solarSchoolGalleryView.CaptionItem.SetNavCallbacks(solarSchoolGalleryView.CloseSelf, solarSchoolGalleryView.CloseSelf);
					list.Add(solarSchoolGalleryView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryView.GetItem(0)).GetOwner()));
					SolarSchoolGalleryTabItem solarSchoolGalleryTabItem = new SolarSchoolGalleryTabItem(SolarSchoolGalleryType.Ending);
					solarSchoolGalleryView.TabDict.Add(SolarSchoolGalleryType.Ending, solarSchoolGalleryTabItem);
					list.Add(solarSchoolGalleryTabItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryView.GetItem(1)).GetOwner()));
					solarSchoolGalleryTabItem.SetClickCallback(solarSchoolGalleryView.SelectTab);
					SolarSchoolGalleryTabItem solarSchoolGalleryTabItem2 = new SolarSchoolGalleryTabItem(SolarSchoolGalleryType.Cg);
					solarSchoolGalleryView.TabDict.Add(SolarSchoolGalleryType.Cg, solarSchoolGalleryTabItem2);
					list.Add(solarSchoolGalleryTabItem2.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryView.GetItem(2)).GetOwner()));
					solarSchoolGalleryTabItem2.SetClickCallback(solarSchoolGalleryView.SelectTab);
					SolarSchoolGalleryTabItem solarSchoolGalleryTabItem3 = new SolarSchoolGalleryTabItem(SolarSchoolGalleryType.Op);
					solarSchoolGalleryView.TabDict.Add(SolarSchoolGalleryType.Op, solarSchoolGalleryTabItem3);
					list.Add(solarSchoolGalleryTabItem3.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryView.GetItem(3)).GetOwner()));
					solarSchoolGalleryTabItem3.SetClickCallback(solarSchoolGalleryView.SelectTab);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private List<UiDynamicTab> TabDataList;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private readonly Dictionary<SolarSchoolGalleryType, SolarSchoolGalleryTabItem> TabDict = new Dictionary<SolarSchoolGalleryType, SolarSchoolGalleryTabItem>();

	private SolarSchoolGalleryType? CurrentTabType;

	private SolarSchoolShortCaptionItem? CaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public SolarSchoolGalleryView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(4));
		TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SolarSchoolGalleryView);
		CaptionItem?.SetHelpGroupId(703);
		SelectTab(SolarSchoolGalleryType.Ending);
	}

	protected override void OnBeforeShow()
	{
		UpdateTabRedDot();
		TabViewComponent?.SetCurrentTabViewState(bShow: true);
	}

	protected override void OnBeforeHide()
	{
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
	}

	private void SelectTab(SolarSchoolGalleryType tabType)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (tabType != CurrentTabType)
		{
			AckTabRedDot(tabType);
			if (CurrentTabType.HasValue)
			{
				TabDict[CurrentTabType.Value]?.SetSelect(isSelected: false);
			}
			TabDict[tabType]?.SetSelect(isSelected: true);
			CurrentTabType = tabType;
			UiDynamicTab data = TabDataList[(int)(tabType - 1)];
			EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
			TabViewComponent?.ToggleCallBack(data, viewName);
		}
	}

	private void AckTabRedDot(SolarSchoolGalleryType tabType)
	{
		if (tabType != SolarSchoolGalleryType.Ending)
		{
			SolarSchoolModel.Instance.GetCurrentActivityData()?.AckGalleryTab(tabType);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return (TabViewComponent?.GetCurrentTabView() as SolarSchoolGalleryEndingTabView)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void UpdateTabRedDot()
	{
		foreach (SolarSchoolGalleryTabItem value in TabDict.Values)
		{
			value.RefreshRedDot();
		}
	}

	protected override void OnAfterDestroy()
	{
		if (SolarSchoolGamePlayModel.Instance.IsInGamePlay)
		{
			SolarSchoolModel.Instance.ShowSettingView();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)UpdateTabRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)UpdateTabRedDot);
	}
}
