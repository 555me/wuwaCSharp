using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoTabMainView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		CaptionList,
		Content,
		BtnArchive
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateArchiveButton_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoTabMainView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals5.ArchiveButton = new ButtonItem();
					CS_0024_003C_003E8__locals5.ArchiveButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals5.OnBtnArchiveClick();
					});
					UniTask val = CS_0024_003C_003E8__locals5.ArchiveButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateArchiveButton_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoTabMainView kurotatoTabMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoTabMainView.TabDataList = new List<TabData>
					{
						new TabData
						{
							ViewName = EUiTabViewName.KurotatoRoleOverviewTabView,
							IconResourceId = "SP_IconKurotatoTab1",
							TitleId = "PrefabTextItem_47335725_Text"
						},
						new TabData
						{
							ViewName = EUiTabViewName.KurotatoWeaponOverviewTabView,
							IconResourceId = "SP_IconKurotatoTab2",
							TitleId = "KurotatoHandBookWeaponTabView_Name"
						}
					};
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(kurotatoTabMainView.TabItemProxyCreate, kurotatoTabMainView.ToggleCallBack, kurotatoTabMainView.GetCommonData);
					kurotatoTabMainView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(kurotatoTabMainView.GetItem(0), data, kurotatoTabMainView.OnClickBackBtn);
					kurotatoTabMainView.TabComponent.SetHelpButtonCallBack(() =>
					{
						int helpIdRoleInfo = KurotatoConfig.Instance.GetHelpIdRoleInfo();
						HelpController.Instance.OpenHelpById(helpIdRoleInfo);
					});
					kurotatoTabMainView.TabViewComponent = new TabViewComponent<TabData>(kurotatoTabMainView.GetItem(1));
					UniTask val = kurotatoTabMainView.TabComponent.RefreshTabItemByLengthAsync(kurotatoTabMainView.TabDataList.Count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionItem_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoTabMainView kurotatoTabMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoTabMainView.SaveParam = kurotatoTabMainView.OpenParam as IKurotatoSaveViewOpenParam;
					if (kurotatoTabMainView.SaveParam != null)
					{
						kurotatoTabMainView.CurrentSaveIndex = kurotatoTabMainView.SaveParam.DefaultIndex;
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						kurotatoTabMainView.CreateCaptionItem(),
						kurotatoTabMainView.CreateArchiveButton()
					});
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

	private List<TabData> TabDataList = new List<TabData>();

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected TabViewComponent<TabData>? TabViewComponent;

	private IKurotatoSaveViewOpenParam? SaveParam;

	private int CurrentSaveIndex;

	private int CurrentTabIndex;

	private ButtonItem? ArchiveButton;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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

	[AsyncStateMachine(typeof(_003CCreateCaptionItem_003Ed__11))]
	private UniTask CreateCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateArchiveButton_003Ed__12))]
	private UniTask CreateArchiveButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateArchiveButton_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateArchiveButton_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new KurotatoTabItem();
	}

	private void ToggleCallBack(int index)
	{
		CurrentTabIndex = index;
		TabData tabData = TabDataList[index];
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		KurotatoInstInfo currentSaveInstInfo = GetCurrentSaveInstInfo();
		TabViewComponent.ToggleCallBack(tabData, tabData.ViewName, tabItemByIndex, currentSaveInstInfo);
	}

	private CommonTabData GetCommonData(int index)
	{
		TabData tabData = TabDataList[index];
		return new CommonTabData(UiResourceConfig.Instance.GetResourcePath(tabData.IconResourceId), new CommonTabTitleData(tabData.TitleId));
	}

	protected override void OnBeforeShow()
	{
		bool flag = SaveParam != null && SaveParam.InstInfos.Count > 1;
		ArchiveButton?.SetActive(flag);
		if (flag)
		{
			RefreshArchiveButtonText();
		}
		TabComponent?.SelectToggleByIndex(0, bIgnored: true);
	}

	private void RefreshArchiveButtonText()
	{
		ArchiveButton?.SetLocalTextNew((CurrentSaveIndex == 0) ? "Kurotato_Save_Old" : "Kurotato_Save_New");
	}

	private KurotatoInstInfo? GetCurrentSaveInstInfo()
	{
		if (SaveParam == null)
		{
			return null;
		}
		return SaveParam.InstInfos[CurrentSaveIndex];
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnBtnArchiveClick()
	{
		if (SaveParam != null)
		{
			CurrentSaveIndex = ((CurrentSaveIndex == 0) ? 1 : 0);
			RefreshArchiveButtonText();
			ToggleCallBack(CurrentTabIndex);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "DetailTab")
		{
			return null;
		}
		if (!int.TryParse(configParams[1], out var result))
		{
			return null;
		}
		int num = result - 1;
		if (num < 0)
		{
			return null;
		}
		UUIItem val = (TabComponent?.GetTabItemByIndex(num))?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
