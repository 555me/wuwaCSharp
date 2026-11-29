using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTaskTabView : UiTabViewBase
{
	private class EMotorTaskComponent
	{
		public const int LoopScrollView = 0;

		public const int PnlItem = 1;

		public const int TxtProgress = 2;

		public const int TxtCurFree = 3;

		public const int BtnAsk = 4;

		public const int SprProgress = 5;

		public const int TabLayout = 6;

		public const int TabItem = 7;

		public const int TexIcon = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnTaskUpdate_003Eb__9_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTaskTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTaskTabView motorcycleTaskTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = motorcycleTaskTabView.OnTabUpdateAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnTaskUpdate_003Eb__9_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshTaskList_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.TaskLoopScroll.RefreshByDataAsync(obj.taskList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshTaskList_003Eb__0_003Ed>(ref val2, ref this);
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

		public MotorcycleTaskTabView _003C_003E4__this;

		public List<MotorTechTaskNode> taskList;

		[AsyncStateMachine(typeof(_003C_003CRefreshTaskList_003Eb__0_003Ed))]
		internal UniTask _003CRefreshTaskList_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshTaskList_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshTaskList_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnTabUpdateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTaskTabView _003C_003E4__this;

		private List<MotorcycleTreeTypeTabItemData> _003CtabDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTaskTabView motorcycleTaskTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> activatedTreeTypeList = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
					_003CtabDataList_003E5__2 = new List<MotorcycleTreeTypeTabItemData>();
					List<int>.Enumerator enumerator = activatedTreeTypeList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							MotorcycleTreeTypeTabItemData item = new MotorcycleTreeTypeTabItemData
							{
								IsFinish = false,
								TreeType = current
							};
							_003CtabDataList_003E5__2.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<CommonTabItemData> list = new List<CommonTabItemData>(_003CtabDataList_003E5__2.Count);
					List<MotorcycleTreeTypeTabItemData>.Enumerator enumerator2 = _003CtabDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							MotorcycleTreeTypeTabItemData current2 = enumerator2.Current;
							list.Add(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = motorcycleTaskTabView.TabComponent.RefreshTabItemAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnTabUpdateAsync_003Ed__10>(ref val2, ref this);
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
				Dictionary<int, MotorcycleTreeTypeTabItem> tabItemMap = motorcycleTaskTabView.TabComponent.GetTabItemMap();
				for (int i = 0; i < _003CtabDataList_003E5__2.Count; i++)
				{
					tabItemMap[i].BindRedDot(ERedDotName.MotorcycleTreeTypeTaskTab, _003CtabDataList_003E5__2[i].TreeType);
				}
				int index = 0;
				for (int j = 0; j < _003CtabDataList_003E5__2.Count; j++)
				{
					if (_003CtabDataList_003E5__2[j].TreeType == motorcycleTaskTabView.TreeType)
					{
						index = j;
						break;
					}
				}
				motorcycleTaskTabView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabDataList_003E5__2 = null;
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

	private TabComponent<MotorcycleTreeTypeTabItem>? TabComponent;

	private LoopScrollView<MotorcycleTaskItem, MotorTechTaskNode>? TaskLoopScroll;

	private int TreeType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnBtnAskClick)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TabComponent = new TabComponent<MotorcycleTreeTypeTabItem>(((ULGUIBehaviour)GetHorizontalLayout(6)).RootUIComp.Get(), InitTreeTabItem, ToggleCallBack, GetItem(7));
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		TaskLoopScroll = new LoopScrollView<MotorcycleTaskItem, MotorTechTaskNode>(loopScrollViewComponent, gridActor, InitTaskItem, isAsync: true);
	}

	protected override void OnBeforeShow()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(0)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
		TreeType = MotorcycleDevelopModel.Instance.GetSelectedTreeType();
		if (TreeType == 0)
		{
			TreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
		}
		OnTabUpdateAsync();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDevelopTaskUpdate, (Action)OnTaskUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopTaskUpdate, (Action)OnTaskUpdate);
	}

	private void OnTaskUpdate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		new UiAsyncTask("TabUpdate", [AsyncStateMachine(typeof(_003C_003COnTaskUpdate_003Eb__9_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnTaskUpdate_003Eb__9_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnTaskUpdate_003Eb__9_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	[AsyncStateMachine(typeof(_003COnTabUpdateAsync_003Ed__10))]
	private UniTask OnTabUpdateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnTabUpdateAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTabUpdateAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ToggleCallBack(int index)
	{
		List<int> activatedTreeTypeList = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
		TreeType = activatedTreeTypeList[index];
		MotorcycleDevelopModel.Instance.UpdateSelectedTreeType(TreeType);
		RefreshTaskList();
		RefreshOther();
		if (MotorcycleDevelopModel.Instance.RedDotHasNewTechTree(TreeType))
		{
			MotorcycleDevelopModel.Instance.UpdateTechTreeNewUnlocked(TreeType, isNew: false);
			EventSystem.Instance.Emit(EEventName.MotorDevelopTreeTypeRedDotUpdate);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	private void RefreshTaskList()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.taskList = MotorcycleDevelopModel.Instance.GetTaskListByTree(TreeType);
		new UiAsyncTask("TaskListUpdate", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CRefreshTaskList_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass12_0._003C_003CRefreshTaskList_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CRefreshTaskList_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run();
	}

	private void RefreshOther()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(TreeType);
		if (motorTechTreeConfig.HasValue)
		{
			int costPointByTree = MotorcycleDevelopModel.Instance.GetCostPointByTree(TreeType);
			int freePointByTree = MotorcycleDevelopModel.Instance.GetFreePointByTree(TreeType);
			int totalPointByTree = MotorcycleDevelopModel.Instance.GetTotalPointByTree(TreeType);
			int num = costPointByTree + freePointByTree;
			float fillAmount = (float)num / (float)totalPointByTree;
			ItemConfig instance = ItemConfig.Instance;
			MotorTechTree value = motorTechTreeConfig.Value;
			ItemInfo value2 = instance.GetConfig(value.TpItemId).Value;
			string icon = value2.Icon;
			GetSprite(5).SetFillAmount(fillAmount);
			GetText(2).SetText(num + "/" + totalPointByTree, true);
			SetTextureByPath(icon, GetTexture(8));
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "MotorBike_TechCube_CurrentAvailable", new _003C_003Ez__ReadOnlySingleElementList<object>(freePointByTree));
		}
	}

	private MotorcycleTreeTypeTabItem InitTreeTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleTreeTypeTabItem();
	}

	private MotorcycleTaskItem InitTaskItem()
	{
		return new MotorcycleTaskItem();
	}

	private void OnBtnAskClick()
	{
		HelpController.Instance.OpenHelpById(471);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "Tab")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = (TabComponent?.GetTabItemByIndex(index))?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (text.Contains("Reward"))
		{
			int gridIndex = int.Parse(configParams[1]);
			MotorcycleTaskItem? motorcycleTaskItem = TaskLoopScroll?.UnsafeGetGridProxy(gridIndex);
			UUIItem val2 = motorcycleTaskItem?.GetBtnGet();
			UUIItem val3 = motorcycleTaskItem?.GetNavigationItem();
			if (motorcycleTaskItem == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val3 };
		}
		return null;
	}
}
