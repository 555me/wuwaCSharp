using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.KeySettingsView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonKeySettingRowsPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int DynamicScrollView = 0;

		public const int TemplateItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonKeySettingRowsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonKeySettingRowsPanel commonKeySettingRowsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					commonKeySettingRowsPanel.KeySettingRowBaseItem = new KeySettingRowBaseItem();
					commonKeySettingRowsPanel.DynamicScrollView = new DynamicScrollView<CommonKeySettingRowContainerItem, KeySettingRowBaseItem, KeySettingRowData>(commonKeySettingRowsPanel.GetUIDynScrollViewComponent(0), commonKeySettingRowsPanel.GetItem(1), commonKeySettingRowsPanel.KeySettingRowBaseItem, commonKeySettingRowsPanel.OnItemCreate);
					UniTask val = commonKeySettingRowsPanel.DynamicScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private KeySettingRowBaseItem? KeySettingRowBaseItem;

	private DynamicScrollView<CommonKeySettingRowContainerItem, KeySettingRowBaseItem, KeySettingRowData>? DynamicScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDynScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(List<KeySettingRowData> dataList, EInputControllerType inputControllerType)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			dataList[i].IsExpandDetail = false;
		}
		KeySettingRowData[] array = new KeySettingRowData[dataList.Count];
		dataList.CopyTo(array, 0);
		DynamicScrollView?.RefreshByData(array);
	}

	public void StopScroll()
	{
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(0)).StopMovement();
	}

	private CommonKeySettingRowContainerItem OnItemCreate(KeySettingRowData data, UUIItem uiItem, int index)
	{
		return new CommonKeySettingRowContainerItem();
	}
}
