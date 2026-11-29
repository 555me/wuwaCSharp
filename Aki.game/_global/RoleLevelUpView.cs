using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleLevelUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ExpItem,
		ConsumeItem,
		AttributeItem,
		MaskItem,
		CaptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpView roleLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleLevelUpView.InitDataList();
					UniTask val = roleLevelUpView.InitAttribute();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__36>(ref val2, ref this);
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
				roleLevelUpView.InitExp();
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
	private struct _003CInitAttribute_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpView roleLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay3");
					List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
					RoleAttributeData attributeData = roleLevelUpView.RoleInstance.GetAttributeData();
					int count = intArrayConfig.Count;
					for (int i = 0; i < count; i++)
					{
						int id = intArrayConfig[i];
						CSharpScript.Game.Module.Common.AttributeData item = new CSharpScript.Game.Module.Common.AttributeData
						{
							Id = id,
							IsRatio = false,
							CurValue = attributeData.GetAttrValueById(id),
							BgActive = (count > 2 && i % 2 == 0),
							UseAnotherName = true
						};
						list.Add(item);
					}
					UniTask val = roleLevelUpView.AttributeLayout.RefreshByDataAsync(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAttribute_003Ed__37>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpView roleLevelUpView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!(roleLevelUpView.OpenParam is RoleViewViewModel viewModel))
					{
						Log.Instance.Error((ELogModule)65, (ELogAuthor)89, "进入角色升级界面未传参", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						roleLevelUpView.ViewModel = viewModel;
						int roleId = roleLevelUpView.ViewModel.RoleId;
						roleLevelUpView.RoleInstance = RoleModel.Instance.GetRoleInstanceById(roleId);
						if (roleLevelUpView.RoleInstance != null)
						{
							roleLevelUpView.AttributeLayout = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)roleLevelUpView.GetGridLayout(2), roleLevelUpView.InitAttributeItem);
							roleLevelUpView.RoleExpItemGridComponent = new RoleExpItemGridComponent(roleLevelUpView.LevelUpClick, roleLevelUpView.OnClickAutoFunction, roleLevelUpView.OnClickItemAdd, roleLevelUpView.OnClickItemReduce, roleLevelUpView.CanItemLongPress, roleLevelUpView.CanItemReduceLongPress, EUiViewName.RoleLevelUpView);
							val2 = roleLevelUpView.RoleExpItemGridComponent.CreateThenShowByActorAsync(((UActorComponent)roleLevelUpView.GetItem(1)).GetOwner());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_0199;
						}
						Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "无效的roleId", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleLevelUpView")));
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a6;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02a6:
					val.GetResult();
					roleLevelUpView.Update();
					val2 = roleLevelUpView.ViewModel.InitRoleActor();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_0199:
					val.GetResult();
					roleLevelUpView.RoleExpItemGridComponent.SetButtonItemText("RoleLevelUp");
					roleLevelUpView.CurrentExpData.SetMaxExpFunction(roleLevelUpView.MaxExpFunction);
					roleLevelUpView.ExpComponent = new ExpComponent(roleLevelUpView.GetItem(0));
					roleLevelUpView.ExpComponent.Init();
					roleLevelUpView.ExpComponent.BindPlayCompleteCallBack(roleLevelUpView.OnExpTweenComplete);
					roleLevelUpView.ExpComponent.SetLevelFormatText("LevelNumber");
					roleLevelUpView.CaptionItem = new PopupCaptionItem(roleLevelUpView.GetItem(4));
					roleLevelUpView.CaptionItem.SetCurrencyItemList(new int[1] { 2 });
					roleLevelUpView.CaptionItem.SetCloseCallBack(roleLevelUpView.CloseClick);
					val2 = roleLevelUpView.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_02a6;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpView roleLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = roleLevelUpView.ViewModel;
					if (viewModel != null && viewModel.NeedHideOnViewPlayingCloseSequence)
					{
						roleLevelUpView.ViewModel.HideActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__15>(ref val, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLevelUpView roleLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = roleLevelUpView.ViewModel;
					if (viewModel != null && viewModel.NeedShowOnViewPlayingStartSequence)
					{
						roleLevelUpView.ViewModel.ShowActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__14>(ref val, ref this);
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

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	protected RoleDataBase? RoleInstance;

	private RoleExpItemGridComponent? RoleExpItemGridComponent;

	private ISelectedData[]? DataList;

	private readonly SelectableExpData CurrentExpData = new SelectableExpData();

	private ExpComponent? ExpComponent;

	private TItem[]? ReceiveItemList;

	private PopupCaptionItem? CaptionItem;

	private RoleViewViewModel? ViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIGridLayout)),
			(4, typeof(UUIItem))
		};
	}

	protected void CloseClick()
	{
		UiManager.Instance.CloseView(EUiViewName.RoleLevelUpView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__14))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__15))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		ViewModel.HandleLoadScene(() =>
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, reLoopFromLoopToStart: true);
		});
	}

	protected override void OnHandleReleaseScene()
	{
		ViewModel.HandleReleaseScene();
	}

	private void InitDataList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		DataList = new List<ISelectedData>().ToArray();
		ItemInfo[] roleCostExpList = RoleModel.Instance.GetRoleCostExpList();
		List<ISelectedData> list = new List<ISelectedData>();
		ItemInfo[] array = roleCostExpList;
		for (int i = 0; i < array.Length; i++)
		{
			ItemInfo val = array[i];
			SelectedData item = new SelectedData
			{
				IncId = 0,
				ItemId = val.Id,
				Count = InventoryModel.Instance.GetCommonItemCount(val.Id),
				SelectedCount = 0
			};
			list.Add(item);
		}
		DataList = list.ToArray();
		RoleExpItemGridComponent.Update(ArrayToList(DataList), 2, 0);
	}

	protected void OnClickItemAdd(int configId)
	{
		ISelectedData[] dataList = DataList;
		for (int num = dataList.Length - 1; num >= 0; num--)
		{
			ISelectedData selectedData = dataList[num];
			if (selectedData.ItemId == configId)
			{
				if (selectedData.Count == 0)
				{
					ItemController.Instance.OpenItemTipsByItemId(configId);
				}
				else if (CheckIsMaxLevel())
				{
					ScrollingTipsController.Instance.ShowTipsById("WeaponAddExpTipsText");
				}
				else if (selectedData.Count > selectedData.SelectedCount)
				{
					selectedData.SelectedCount++;
					RefreshItemAndExp();
				}
				break;
			}
		}
	}

	protected void OnClickItemReduce(int configId)
	{
		ISelectedData[] dataList = DataList;
		for (int num = dataList.Length - 1; num >= 0; num--)
		{
			ISelectedData selectedData = dataList[num];
			if (selectedData.ItemId == configId)
			{
				if (selectedData.SelectedCount > 0)
				{
					selectedData.SelectedCount--;
				}
				break;
			}
		}
		RefreshItemAndExp();
	}

	private void OnClickAutoFunction()
	{
		EAutoButtonState autoButtonState = RoleExpItemGridComponent.GetAutoButtonState();
		ISelectedData[] dataList = DataList;
		switch (autoButtonState)
		{
		case EAutoButtonState.AutoAdd:
		{
			bool flag = false;
			ISelectedData[] array = dataList;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Count > 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ScrollingTipsController.Instance.ShowTipsById("RoleNoMaterial");
				return;
			}
			int expDistanceToMax = CurrentExpData.GetExpDistanceToMax();
			WeaponModel.Instance.AutoAddExpItemEx(expDistanceToMax, dataList, GetItemExp);
			RefreshItemAndExp();
			break;
		}
		case EAutoButtonState.Clear:
		{
			ISelectedData[] array = dataList;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SelectedCount = 0;
			}
			break;
		}
		}
		RefreshItemAndExp();
	}

	private bool CanItemLongPress(int configId)
	{
		ISelectedData[] dataList = DataList;
		for (int num = dataList.Length - 1; num >= 0; num--)
		{
			ISelectedData selectedData = dataList[num];
			if (selectedData.ItemId == configId && selectedData.Count > 0 && selectedData.SelectedCount < selectedData.Count && !CheckIsMaxLevel())
			{
				return true;
			}
		}
		return false;
	}

	private bool CanItemReduceLongPress(int configId)
	{
		ISelectedData[] dataList = DataList;
		for (int num = dataList.Length - 1; num >= 0; num--)
		{
			ISelectedData selectedData = dataList[num];
			if (selectedData.ItemId == configId && selectedData.SelectedCount <= 0)
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshItemAndExp()
	{
		int num = 0;
		ISelectedData[] dataList = DataList;
		ISelectedData[] array = dataList;
		foreach (ISelectedData selectedData in array)
		{
			selectedData.Count = InventoryModel.Instance.GetCommonItemCount(selectedData.ItemId);
		}
		RoleExpItemGridComponent.UpdateByDataList(ArrayToList(dataList));
		array = dataList;
		foreach (ISelectedData selectedData2 in array)
		{
			num += GetItemExp(selectedData2) * selectedData2.SelectedCount;
		}
		CurrentExpData.UpdateExp(num);
		ExpComponent.Update(CurrentExpData);
		int expDistanceToMax = CurrentExpData.GetExpDistanceToMax();
		int moneyToLevelUp = RoleModel.Instance.GetMoneyToLevelUp(Math.Min(expDistanceToMax, num));
		RoleExpItemGridComponent.UpdateMoney(2, moneyToLevelUp);
		if (num > 0)
		{
			RoleExpItemGridComponent.SetAutoButtonText("PrefabTextItem_3035508725_Text");
		}
		else
		{
			RoleExpItemGridComponent.SetAutoButtonText("PrefabTextItem_744293929_Text");
		}
		UpdateAttribute();
	}

	private int GetItemExp(ISelectedData data)
	{
		return RoleModel.Instance.GetRoleExpItemExp(data.ItemId).Value;
	}

	private AttributeItem InitAttributeItem()
	{
		return new AttributeItem();
	}

	private void OnExpTweenComplete(bool _)
	{
		InitExp();
		ResetDataList();
		RefreshItemAndExp();
	}

	private IAttributeInfo[] GetLevelUpAttributeDataList(int currentLevel, int arrivedLevel)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		List<AttributeItem> layoutItemList = AttributeLayout.GetLayoutItemList();
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		RoleLevelData levelData = RoleInstance.GetLevelData();
		int roleId = RoleInstance.GetRoleId();
		int breachLevel = levelData.GetBreachLevel();
		foreach (AttributeItem item in layoutItemList)
		{
			int attributeId = item.GetAttributeId();
			int attributeByLevel = RoleModel.Instance.GetAttributeByLevel(roleId, (EAttributeType)attributeId, currentLevel, breachLevel);
			int attributeByLevel2 = RoleModel.Instance.GetAttributeByLevel(roleId, (EAttributeType)attributeId, arrivedLevel, breachLevel);
			if (attributeByLevel != attributeByLevel2)
			{
				IAttributeInfo attributeInfo = RoleLevelUpSuccessController.ConvertsAttrListScrollDataToAttributeInfo(new AttrListScrollData(attributeId, attributeByLevel, attributeByLevel2, 0, isRatio: false, CommonComponentDefine.EAttributeType.NormalType));
				PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attributeId).Value;
				attributeInfo.Name = value.AnotherName;
				list.Add(attributeInfo);
			}
		}
		return list.ToArray();
	}

	private void ShowReturnRootReward()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.RoleLevelUp);
		List<RewardItemData> list = new List<RewardItemData>();
		TItem[] receiveItemList = ReceiveItemList;
		for (int i = 0; i < receiveItemList.Length; i++)
		{
			TItem tItem = receiveItemList[i];
			InventoryDefine.IGetItemData itemData = tItem.ItemData;
			int count = tItem.Count;
			RewardItemData item = new RewardItemData(itemData.ItemId, count, itemData.IncId);
			list.Add(item);
		}
		ItemRewardController.Instance.OpenCommonRewardView(1010, list, ReturnRootViewFromReward);
	}

	private void ShowToBreachReward()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.RoleBreach);
		List<RewardItemData> list = new List<RewardItemData>();
		TItem[] receiveItemList = ReceiveItemList;
		for (int i = 0; i < receiveItemList.Length; i++)
		{
			TItem tItem = receiveItemList[i];
			InventoryDefine.IGetItemData itemData = tItem.ItemData;
			int count = tItem.Count;
			RewardItemData item = new RewardItemData(itemData.ItemId, count, itemData.IncId);
			list.Add(item);
		}
		ItemRewardController.Instance.OpenCommonRewardView(1010, list, TurnToBreachViewFromReward);
	}

	private int MaxExpFunction(int level)
	{
		return RoleModel.Instance.GetRoleLevelUpExp(RoleInstance.GetRoleId(), level + 1);
	}

	private void ReturnRootViewFromReward()
	{
		UiManager.Instance.CloseView(EUiViewName.RoleLevelUpView);
	}

	private void ReturnRootView()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.RoleLevelUp);
		UiManager.Instance.CloseView(EUiViewName.RoleLevelUpView);
	}

	private void TurnToBreachViewFromReward()
	{
		RoleViewViewModel roleViewViewModel = new RoleViewViewModel(RoleInstance.GetRoleId(), isNeedLoadRole: false);
		roleViewViewModel.FadeInCurveId = ViewModel.FadeInCurveId;
		roleViewViewModel.NeedHideOnViewPlayingCloseSequence = ViewModel.NeedHideOnViewPlayingCloseSequence;
		ViewModel.NeedHideOnViewPlayingCloseSequence = false;
		RoleController.Instance.CloseAndOpenRoleViewByViewModel(EUiViewName.RoleLevelUpView, EUiViewName.RoleBreachView, roleViewViewModel);
	}

	private void TurnToBreachView()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.RoleBreach);
		RoleViewViewModel roleViewViewModel = new RoleViewViewModel(RoleInstance.GetRoleId(), isNeedLoadRole: false);
		roleViewViewModel.FadeInCurveId = ViewModel.FadeInCurveId;
		roleViewViewModel.NeedHideOnViewPlayingCloseSequence = ViewModel.NeedHideOnViewPlayingCloseSequence;
		ViewModel.NeedHideOnViewPlayingCloseSequence = false;
		RoleController.Instance.CloseAndOpenRoleViewByViewModel(EUiViewName.RoleLevelUpView, EUiViewName.RoleBreachView, roleViewViewModel);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__36))]
	private UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitAttribute_003Ed__37))]
	private UniTask InitAttribute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAttribute_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAttribute_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitExp()
	{
		UpdateExpData();
		ExpComponent.UpdateInitState(CurrentExpData);
	}

	private void Update()
	{
		UpdateAttribute();
		UpdateButtonState();
		RefreshItemAndExp();
	}

	public void ResetDataList()
	{
		ISelectedData[] dataList = DataList;
		foreach (ISelectedData selectedData in dataList)
		{
			selectedData.SelectedCount = 0;
			selectedData.Count = InventoryModel.Instance.GetItemCountByConfigId(selectedData.ItemId);
		}
	}

	private void UpdateAttribute()
	{
		foreach (AttributeItem layoutItem in AttributeLayout.GetLayoutItemList())
		{
			UpdateAttributeItemValue(layoutItem);
		}
	}

	protected void UpdateExpData()
	{
		RoleLevelData levelData = RoleInstance.GetLevelData();
		int level = levelData.GetLevel();
		int currentMaxLevel = levelData.GetCurrentMaxLevel();
		int exp = levelData.GetExp();
		int roleMaxLevel = levelData.GetRoleMaxLevel();
		CurrentExpData.UpdateComponent(level, currentMaxLevel, exp, roleMaxLevel);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleInfoUpdate, RoleInfoUpdate);
		EventSystem.Instance.Add<IReadOnlyList<TItem>>(EEventName.RoleLevelUpReceiveItem, RoleLevelUpReceiveItem);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleInfoUpdate, (Delegate)new Action<int>(RoleInfoUpdate));
		EventSystem.Instance.Remove(EEventName.RoleLevelUpReceiveItem, (Delegate)new Action<IReadOnlyList<TItem>>(RoleLevelUpReceiveItem));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private void RoleInfoUpdate(int roleId)
	{
		OnLevelUpSuccess();
		ExpComponent.PlayExpTween(CurrentExpData);
	}

	private void OnLevelUpSuccess()
	{
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		int currentLevel = CurrentExpData.GetCurrentLevel();
		RoleLevelData levelData = RoleInstance.GetLevelData();
		int level = levelData.GetLevel();
		if (level == currentLevel)
		{
			return;
		}
		UpdateAttribute();
		bool flag = ReceiveItemList != null && ReceiveItemList.Length != 0;
		IAttributeInfo[] levelUpAttributeDataList = GetLevelUpAttributeDataList(currentLevel, level);
		ILevelUpSuccessAttributeData data = null;
		if (levelData.GetRoleIsMaxLevel())
		{
			data = new LevelUpSuccessAttributeData
			{
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = currentLevel,
					UpgradeLv = level,
					FormatStringId = "Text_LevelShow_Text",
					IsMaxLevel = true
				},
				AttributeInfo = ArrayToList(levelUpAttributeDataList)
			};
			if (!flag)
			{
				data.ClickFunction = ReturnRootView;
			}
			else
			{
				data.ClickFunction = ShowReturnRootReward;
			}
		}
		else if (levelData.GetRoleNeedBreakUp())
		{
			data = new LevelUpSuccessAttributeData
			{
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = currentLevel,
					UpgradeLv = level,
					FormatStringId = "Text_LevelShow_Text",
					IsMaxLevel = true
				},
				ClickText = "Text_TurnToRoleBreach_Text",
				AttributeInfo = ArrayToList(levelUpAttributeDataList)
			};
			if (!flag)
			{
				data.ClickFunction = TurnToBreachView;
			}
			else
			{
				data.ClickFunction = ShowToBreachReward;
			}
		}
		else
		{
			data = new LevelUpSuccessAttributeData
			{
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = currentLevel,
					UpgradeLv = level,
					FormatStringId = "Text_LevelShow_Text"
				},
				AttributeInfo = ArrayToList(levelUpAttributeDataList)
			};
		}
		if (data != null)
		{
			int? roleLevelUpSuccessDelayTime = RoleConfig.Instance.GetRoleLevelUpSuccessDelayTime();
			UiLayer.Instance.SetShowMaskLayer("OpenLevelUpSuccessView", show: true);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
				UiLayer.Instance.SetShowMaskLayer("OpenLevelUpSuccessView", show: false);
			}), (float)roleLevelUpSuccessDelayTime.Value, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RoleLevelUpReceiveItem(IReadOnlyList<TItem> itemList)
	{
		ReceiveItemList = NoLinq.ToArray<TItem>((IEnumerable<TItem>)itemList);
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		Update();
	}

	private static List<T> ArrayToList<T>(T[] source)
	{
		List<T> list = new List<T>(source.Length);
		for (int i = 0; i < source.Length; i++)
		{
			list.Add(source[i]);
		}
		return list;
	}

	private bool CheckIsMaxLevel()
	{
		int arrivedLevel = CurrentExpData.GetArrivedLevel();
		int currentMaxLevel = RoleInstance.GetLevelData().GetCurrentMaxLevel();
		return arrivedLevel >= currentMaxLevel;
	}

	private void LevelUpClick()
	{
		ISelectedData[] dataList = DataList;
		bool flag = false;
		ISelectedData[] array = dataList;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].SelectedCount > 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponSelectMaterialTipsText");
			return;
		}
		if (!RoleExpItemGridComponent.GetIsMoneyEnough())
		{
			ScrollingTipsController.Instance.ShowTipsById("RoleNoMoney");
			return;
		}
		List<ArrayIntInt> itemList = new List<ArrayIntInt>();
		array = dataList;
		foreach (ISelectedData selectedData in array)
		{
			if (selectedData.SelectedCount > 0)
			{
				ArrayIntInt val = ArrayIntInt.Create();
				val.Key = selectedData.ItemId;
				val.Value = selectedData.SelectedCount;
				itemList.Add(val);
			}
		}
		int overExp = CurrentExpData.GetOverExp();
		if (overExp > 0)
		{
			Dictionary<int, int> dictionary = RoleModel.Instance.CalculateExpBackItem(overExp);
			if (dictionary.Count > 0)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeaponOverflowExpTip);
				confirmBoxDataNew.ItemIdMap = dictionary;
				Action value = () =>
				{
					RoleController.Instance.SendPbUpLevelRoleRequest(RoleInstance.GetRoleId(), itemList.ToArray(), () =>
					{
						UiRoleUtils.PlayRoleLevelUpEffect(ViewModel.TsUiSceneRoleActor);
					});
				};
				confirmBoxDataNew.FunctionMap.Add(2, value);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				RoleController.Instance.SendPbUpLevelRoleRequest(RoleInstance.GetRoleId(), itemList.ToArray(), () =>
				{
					UiRoleUtils.PlayRoleLevelUpEffect(ViewModel.TsUiSceneRoleActor);
				});
			}
		}
		else
		{
			RoleController.Instance.SendPbUpLevelRoleRequest(RoleInstance.GetRoleId(), itemList.ToArray(), () =>
			{
				UiRoleUtils.PlayRoleLevelUpEffect(ViewModel.TsUiSceneRoleActor);
			});
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		GenericLayout<RoleLevelUpCostMediumItemGrid, ISelectedData> genericLayout = RoleExpItemGridComponent?.GetGenericScrollView()?.GetGenericLayout();
		if (genericLayout == null)
		{
			return null;
		}
		RoleLevelUpCostMediumItemGrid layoutItemByIndex = genericLayout.GetLayoutItemByIndex(int.Parse(configParams[1]));
		if (layoutItemByIndex == null)
		{
			return null;
		}
		UUIItem uiItemForGuide = layoutItemByIndex.GetUiItemForGuide();
		if (uiItemForGuide == null)
		{
			return null;
		}
		return new UUIItem[2] { uiItemForGuide, uiItemForGuide };
	}

	protected void OnAttributeChangeSequenceFinished(AttributeItem attributeItem)
	{
		UpdateAttributeItemValue(attributeItem);
	}

	protected void UpdateAttributeItemValue(AttributeItem attributeItem)
	{
		int attributeId = attributeItem.GetAttributeId();
		int arrivedLevel = CurrentExpData.GetArrivedLevel();
		int currentLevel = CurrentExpData.GetCurrentLevel();
		int breachLevel = RoleInstance.GetLevelData().GetBreachLevel();
		int attributeByLevel = RoleModel.Instance.GetAttributeByLevel(RoleInstance.GetRoleId(), (EAttributeType)attributeId, currentLevel, breachLevel);
		attributeItem.SetCurrentValue(attributeByLevel);
		bool flag = false;
		int num = 0;
		if (arrivedLevel > currentLevel)
		{
			int addAttrLevelUp = RoleModel.Instance.GetAddAttrLevelUp(RoleInstance.GetRoleId(), currentLevel, breachLevel, arrivedLevel, breachLevel, attributeId);
			if (addAttrLevelUp > 0)
			{
				num = attributeByLevel + addAttrLevelUp;
				flag = true;
			}
		}
		else
		{
			flag = false;
		}
		attributeItem.SetNextItemActive(flag);
		if (flag)
		{
			attributeItem.SetNextValue(num);
		}
	}

	protected void UpdateButtonState()
	{
		bool roleIsMaxLevel = RoleInstance.GetLevelData().GetRoleIsMaxLevel();
		RoleExpItemGridComponent.SetMaxItemActive(roleIsMaxLevel);
		RoleExpItemGridComponent.SetButtonItemActive(!roleIsMaxLevel);
	}
}
