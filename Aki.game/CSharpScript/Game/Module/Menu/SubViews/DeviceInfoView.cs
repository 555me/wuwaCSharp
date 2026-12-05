using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class DeviceInfoView : UiViewBase
{
	public class EComponent
	{
		public const int CaptionItem = 0;

		public const int ScrollView = 1;

		public const int InfoItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaptionItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeviceInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeviceInfoView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals7.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionItem_003Ed__6>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals7.CaptionItem.SetCloseBtnActive(state: true);
				CS_0024_003C_003E8__locals7.CaptionItem.SetCloseBtnShowState(state: true);
				CS_0024_003C_003E8__locals7.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals7.CloseMe();
				});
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeviceInfoView _003C_003E4__this;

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
			DeviceInfoView deviceInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = deviceInfoView.InitCaptionItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				deviceInfoView.InitScrollView();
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

	private GenericScrollViewNew<DeviceInfoItem, DeviceInfoItemData>? ScrollView;

	private PopupCaptionItem? CaptionItem;

	public DeviceInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCaptionItem_003Ed__6))]
	private UniTask InitCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitScrollView()
	{
		ScrollView = new GenericScrollViewNew<DeviceInfoItem, DeviceInfoItemData>(GetScrollViewWithScrollbar(1), CreateDeviceInfoItem);
	}

	private DeviceInfoItem CreateDeviceInfoItem()
	{
		return new DeviceInfoItem();
	}

	protected override void OnStart()
	{
		RefreshDeviceInfo();
	}

	private void RefreshDeviceInfo()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DeviceInfo> configList = ConfigDeviceInfoAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		Dictionary<EDeviceInfo, Func<(string, bool)>> dictionary = CreateFunctionMap();
		List<DeviceInfoItemData> list = new List<DeviceInfoItemData>();
		foreach (DeviceInfo item2 in configList)
		{
			DeviceInfo current = item2;
			if (dictionary.TryGetValue((EDeviceInfo)current.Id, out var value))
			{
				DeviceInfoItemData item = new DeviceInfoItemData(current.Id, current.Name, current.LowTips, value);
				list.Add(item);
			}
		}
		ScrollView?.RefreshByData(list, null, playGridAnim: true);
	}

	private Dictionary<EDeviceInfo, Func<(string, bool)>> CreateFunctionMap()
	{
		return new Dictionary<EDeviceInfo, Func<(string, bool)>>
		{
			{
				EDeviceInfo.CPU,
				() => GameSettingsDeviceRender.Instance.GetCPUInformation()
			},
			{
				EDeviceInfo.GPU,
				() => GameSettingsDeviceRender.Instance.GetGPUInformation()
			},
			{
				EDeviceInfo.GraphicDriverVersion,
				() => GameSettingsDeviceRender.Instance.GetGraphicDriverVersion()
			},
			{
				EDeviceInfo.GraphicAPI,
				() => GameSettingsDeviceRender.Instance.GetGraphicAPI()
			},
			{
				EDeviceInfo.Memory,
				() => GameSettingsDeviceRender.Instance.GetMemoryInformation()
			},
			{
				EDeviceInfo.VideoMemory,
				() => GameSettingsDeviceRender.Instance.GetVideoMemoryInformation()
			},
			{
				EDeviceInfo.GameInstallPath,
				() => GameSettingsDeviceRender.Instance.GetGameInstallPath()
			},
			{
				EDeviceInfo.WindowsVersion,
				() => GameSettingsDeviceRender.Instance.GetWindowsVersion()
			}
		};
	}
}
