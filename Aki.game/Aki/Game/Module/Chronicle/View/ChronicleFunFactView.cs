using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		TexBg,
		TexMask,
		TabComponent,
		BtnMapChange,
		PnlContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleFunFactView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactView chronicleFunFactView = _003C_003E4__this;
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
						goto IL_013a;
					}
					chronicleFunFactView.InitTabComponent();
					chronicleFunFactView.ChangeZoneItem = new ChronicleChangeZoneItem
					{
						BlurSourceView = chronicleFunFactView
					};
					chronicleFunFactView.ChangeZoneItem.OnChangeZoneClick = chronicleFunFactView.OnChangeZoneClick;
					val2 = chronicleFunFactView.ChangeZoneItem.CreateThenShowByActorAsync(((UActorComponent)chronicleFunFactView.GetButton(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				int count = ChronicleConfig.Instance.GetChildContents(5, 2).Count;
				val2 = chronicleFunFactView.TabComponent.TabComponent.GetLayout().LoadGrid(count, bShow: false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_013a;
				IL_013a:
				val.GetResult();
				chronicleFunFactView.OpenZoneId = ((chronicleFunFactView.OpenParam is int num2) ? num2 : 0);
				chronicleFunFactView.RefreshZoneInfo();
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
	private struct _003CRefreshTabListAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleFunFactView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactView chronicleFunFactView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				List<ChronicleFunFactTabData> funFactTabDataList = ChronicleModel.Instance.GetFunFactTabDataList(chronicleFunFactView.OpenZoneId);
				_003CisTabChanged_003E5__2 = chronicleFunFactView.TabDataList.Count != funFactTabDataList.Count;
				int num2 = 0;
				while (!_003CisTabChanged_003E5__2 && num2 < chronicleFunFactView.TabDataList.Count)
				{
					_003CisTabChanged_003E5__2 = chronicleFunFactView.TabDataList[num2].Content.Id != funFactTabDataList[num2].Content.Id;
					num2++;
				}
				chronicleFunFactView.TabDataList = funFactTabDataList;
				if (chronicleFunFactView.TabComponent != null)
				{
					List<CommonTabItemData> array = chronicleFunFactView.TabComponent.CreateTabItemDataByLength(chronicleFunFactView.TabDataList.Count);
					UniTask val2 = chronicleFunFactView.TabComponent.RefreshTabItemAsync(array, _003CisTabChanged_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
				if (chronicleFunFactView.TabComponent != null && !chronicleFunFactView.IsPendingDestroy && !chronicleFunFactView.IsDestroyOrDestroying)
				{
					bool flag = chronicleFunFactView.TabDataList.Count > 0;
					chronicleFunFactView.TabComponent.SetTabRootActive(flag);
					chronicleFunFactView.GetItem(4).SetUIActive(flag);
					if (!flag)
					{
						chronicleFunFactView.CurSelectTabView = null;
						chronicleFunFactView.TabViewComponent?.HideCurrentTabView();
					}
					else if (_003CisTabChanged_003E5__2)
					{
						int index = 0;
						for (int i = 0; i < chronicleFunFactView.TabDataList.Count; i++)
						{
							EUiTabViewName tabViewName = chronicleFunFactView.TabDataList[i].TabViewName;
							EUiTabViewName? curSelectTabView = chronicleFunFactView.CurSelectTabView;
							if (tabViewName == curSelectTabView)
							{
								index = i;
								break;
							}
						}
						chronicleFunFactView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
					}
					else
					{
						UiTabViewBase? uiTabViewBase = chronicleFunFactView.TabViewComponent?.GetCurrentTabView();
						uiTabViewBase?.SetExtraParams(chronicleFunFactView.OpenZoneId);
						uiTabViewBase?.ShowUiTabViewFromView();
					}
				}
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

	private TabComponentWithCaptionItem<ChronicleFunFactTabItem>? TabComponent;

	private TabViewComponent<ChronicleFunFactTabData>? TabViewComponent;

	private ChronicleChangeZoneItem? ChangeZoneItem;

	private List<ChronicleFunFactTabData> TabDataList = new List<ChronicleFunFactTabData>();

	private EUiTabViewName? CurSelectTabView;

	private double? LastClickTime;

	private int OpenZoneId;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshTabListAsync());
	}

	protected override void OnAfterHide()
	{
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}

	private void InitTabComponent()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		CommonTabComponentData<ChronicleFunFactTabItem> data = new CommonTabComponentData<ChronicleFunFactTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<ChronicleFunFactTabItem>(GetItem(2), data, CloseClick)
		{
			NeedCaptionSwitchWithToggle = false
		};
		Nullable contentById = ChronicleConfig.Instance.GetContentById(5);
		TabComponentWithCaptionItem<ChronicleFunFactTabItem>? tabComponent = TabComponent;
		object obj;
		WanderingTrailsContent valueOrDefault;
		if (!contentById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = contentById.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		tabComponent.SetTitleByTextIdAndArgNew((string)obj);
		object obj2;
		if (!contentById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = contentById.GetValueOrDefault();
			obj2 = valueOrDefault.Icon;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		string text = (string)obj2;
		TabComponent.SetTitleIconVisible(!string.IsNullOrEmpty(text));
		if (!string.IsNullOrEmpty(text))
		{
			TabComponent.SetTitleIcon(text);
		}
		TabComponent.SetHelpButtonShowState(state: false);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<ChronicleFunFactTabData>(GetItem(4));
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__15))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanToggleChange(int index, bool? forceSwitch)
	{
		if (forceSwitch == true || Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)intConfig.Value)
		{
			return true;
		}
		return false;
	}

	private ChronicleFunFactTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new ChronicleFunFactTabItem();
	}

	private void ToggleCallBack(int index)
	{
		if (index >= 0 && index < TabDataList.Count)
		{
			LastClickTime = Time.Instance.Now;
			ChronicleFunFactTabData chronicleFunFactTabData = TabDataList[index];
			ChronicleFunFactTabItem tabItem = TabComponent?.GetTabItemByIndex(index);
			TabViewComponent?.ToggleCallBack(chronicleFunFactTabData, chronicleFunFactTabData.TabViewName, tabItem, OpenZoneId);
			CurSelectTabView = chronicleFunFactTabData.TabViewName;
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsContent content = TabDataList[index].Content;
		return new CommonTabData(content.Icon ?? "", null, new CommonTabTitleData(content.Name ?? ""));
	}

	private void RefreshZoneInfo()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ChronicleZoneData> zoneDataList = ChronicleModel.Instance.GetZoneDataList();
		if (zoneDataList.Count != 0)
		{
			ChronicleZoneData chronicleZoneData = zoneDataList[0];
			if (OpenZoneId > 0)
			{
				chronicleZoneData = ChronicleModel.Instance.GetZoneData(OpenZoneId) ?? chronicleZoneData;
			}
			OpenZoneId = chronicleZoneData.ZoneId;
			ChangeZoneItem?.UpdateZoneList(NoLinq.ToList<ChronicleZoneData>(NoLinq.Where<ChronicleZoneData>((IEnumerable<ChronicleZoneData>)zoneDataList, (Func<ChronicleZoneData, bool>)((ChronicleZoneData zone) => zone.IsContentVisible(EChronicleContentType.FunFact)))));
			ChangeZoneItem?.Refresh(chronicleZoneData);
			WanderingTrailsZone zoneConfig = chronicleZoneData.ZoneConfig;
			SetTextureByPath(zoneConfig.BgImage, GetTexture(0));
		}
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void OnChangeZoneClick(ChronicleZoneData zoneData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		OpenZoneId = zoneData.ZoneId;
		RefreshZoneInfo();
		UniTaskExtensions.Forget(RefreshTabListAsync());
	}
}
