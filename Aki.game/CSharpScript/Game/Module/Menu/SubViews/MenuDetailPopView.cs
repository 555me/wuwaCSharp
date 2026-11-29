using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class MenuDetailPopView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuDetailPopView _003C_003E4__this;

		public MenuDetailPopData viewData;

		private UUIItem _003CgridPrefab_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuDetailPopView menuDetailPopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				UUIItem item = menuDetailPopView.GetItem(1);
				List<UniTask> list = new List<UniTask>();
				_003CgridPrefab_003E5__2 = menuDetailPopView.GetItem(2);
				if (_003CgridPrefab_003E5__2 != null)
				{
					for (int i = 0; i < viewData.ItemList.Count; i++)
					{
						AActor owner = ((UActorComponent)LguiUtil.Instance.CopyItem(_003CgridPrefab_003E5__2, (USceneComponent?)(object)item)).GetOwner();
						MenuDetailPopViewItemPanel menuDetailPopViewItemPanel = new MenuDetailPopViewItemPanel();
						UniTask item2 = menuDetailPopViewItemPanel.CreateThenShowByActorAsync(owner);
						menuDetailPopView.ItemList.Add(menuDetailPopViewItemPanel);
						list.Add(item2);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItems_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00f4;
				}
				goto end_IL_000e;
				IL_00f4:
				val.GetResult();
				_003CgridPrefab_003E5__2.SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridPrefab_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridPrefab_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuDetailPopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuDetailPopView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				int? num2 = CS_0024_003C_003E8__locals19.OpenParam as int?;
				if (num2.HasValue && num2.Value != 0)
				{
					int value = num2.Value;
					CS_0024_003C_003E8__locals19.Data = CS_0024_003C_003E8__locals19.LoadDataFromConfig(value);
					if (CS_0024_003C_003E8__locals19.Data != null)
					{
						CS_0024_003C_003E8__locals19.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals19.GetItem(0));
						CS_0024_003C_003E8__locals19.Caption.SetCloseCallBack(CS_0024_003C_003E8__locals19.Close);
						CS_0024_003C_003E8__locals19.Caption.SetTitleTextActive(value: false);
						CS_0024_003C_003E8__locals19.Caption.SetTitleIconVisible(bVisible: false);
						CS_0024_003C_003E8__locals19.Caption.SetHelpBtnActive(state: false);
						CS_0024_003C_003E8__locals19.SingleGridView = new MenuDetailPopViewItemView(null, CS_0024_003C_003E8__locals19.GetTexture(4), (string path, UUITexture texture) =>
						{
							CS_0024_003C_003E8__locals19.SetTextureByPath(path, texture);
						});
						CS_0024_003C_003E8__locals19.SingleWideVideoView = new MenuDetailPopViewItemView(null, CS_0024_003C_003E8__locals19.GetTexture(8), (string path, UUITexture texture) =>
						{
							CS_0024_003C_003E8__locals19.SetTextureByPath(path, texture);
						});
						UniTask val2 = UniTask.WhenAll(new UniTask[1] { CS_0024_003C_003E8__locals19.CreateItems(CS_0024_003C_003E8__locals19.Data) });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0159;
					}
				}
				goto end_IL_000e;
				IL_0159:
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

	private PopupCaptionItem? Caption;

	private MenuDetailPopData? Data;

	private MenuDetailPopViewItemView? SingleGridView;

	private MenuDetailPopViewItemView? SingleWideVideoView;

	private readonly List<MenuDetailPopViewItemPanel> ItemList = new List<MenuDetailPopViewItemPanel>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText))
		};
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

	protected override void OnStart()
	{
		Refresh(Data);
	}

	[AsyncStateMachine(typeof(_003CCreateItems_003Ed__9))]
	private UniTask CreateItems(MenuDetailPopData viewData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewData = viewData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Refresh(MenuDetailPopData viewData)
	{
		bool isMulti = viewData.IsMulti;
		bool flag = viewData.ItemList.Count > 0 && viewData.ItemList[0].ShowType == EMenuDetailItemShowType.WideVideo;
		GetItem(1).SetUIActive(isMulti);
		GetItem(3).SetUIActive(!isMulti && !flag);
		GetItem(7).SetUIActive(!isMulti & flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), viewData.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), viewData.Description);
		if (!isMulti)
		{
			if (flag)
			{
				SingleWideVideoView?.RefreshByData(viewData.ItemList[0]);
				LguiUtil.Instance.SetLocalTextNew(GetText(9), viewData.ItemList[0].Title);
			}
			else
			{
				SingleGridView?.RefreshByData(viewData.ItemList[0]);
			}
			return;
		}
		for (int i = 0; i < viewData.ItemList.Count; i++)
		{
			if (i < ItemList.Count)
			{
				ItemList[i]?.RefreshByData(viewData.ItemList[i]);
			}
		}
		GetItem(1).SetUIActive(true);
	}

	private void Close()
	{
		CloseMe();
	}

	private MenuDetailPopData? LoadDataFromConfig(int popViewId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Nullable menuDetailPopConfigById = MenuBaseConfig.Instance.GetMenuDetailPopConfigById(popViewId);
		if (!menuDetailPopConfigById.HasValue)
		{
			return null;
		}
		MenuDetailPopData menuDetailPopData = new MenuDetailPopData();
		MenuDetailPop value = menuDetailPopConfigById.Value;
		menuDetailPopData.Title = value.Title;
		value = menuDetailPopConfigById.Value;
		menuDetailPopData.Description = value.Description;
		menuDetailPopData.ItemList = new List<MenuDetailPopItemData>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = menuDetailPopConfigById.Value;
			if (num2 >= value.ItemListLength)
			{
				break;
			}
			value = menuDetailPopConfigById.Value;
			int configId = value.ItemList(num);
			MenuDetailPopItemData menuDetailPopItemData = new MenuDetailPopItemData();
			Nullable menuDetailPopItemConfigById = MenuBaseConfig.Instance.GetMenuDetailPopItemConfigById(configId);
			if (!menuDetailPopItemConfigById.HasValue)
			{
				menuDetailPopData.ItemList.Add(menuDetailPopItemData);
			}
			else
			{
				MenuDetailPopItem value2 = menuDetailPopItemConfigById.Value;
				menuDetailPopItemData.Title = value2.Title;
				value2 = menuDetailPopItemConfigById.Value;
				menuDetailPopItemData.ShowType = (EMenuDetailItemShowType)value2.ShowType;
				value2 = menuDetailPopItemConfigById.Value;
				menuDetailPopItemData.ResourcePath = value2.ResourcePath;
				menuDetailPopData.ItemList.Add(menuDetailPopItemData);
			}
			num++;
		}
		menuDetailPopData.IsMulti = menuDetailPopData.ItemList.Count > 1;
		return menuDetailPopData;
	}

	protected override void OnBeforeDestroy()
	{
		SingleGridView?.Clear();
		SingleGridView = null;
		SingleWideVideoView?.Clear();
		SingleWideVideoView = null;
	}
}
