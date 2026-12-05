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

public class VulkanSetView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VulkanSetView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VulkanSetView vulkanSetView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					vulkanSetView.BtnCancel = new ButtonItem();
					list.Add(vulkanSetView.BtnCancel.CreateThenShowByActorAsync(((UActorComponent)vulkanSetView.GetItem(1)).GetOwner()));
					vulkanSetView.BtnCancel.SetFunction(vulkanSetView.OnClickCancel);
					vulkanSetView.BtnConfirm = new ButtonItem();
					list.Add(vulkanSetView.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)vulkanSetView.GetItem(2)).GetOwner()));
					vulkanSetView.BtnConfirm.SetFunction(vulkanSetView.OnClickConfirm);
					vulkanSetView.ItemTips = new TipsItem();
					list.Add(vulkanSetView.ItemTips.CreateThenShowByActorAsync(((UActorComponent)vulkanSetView.GetItem(4)).GetOwner()));
					vulkanSetView.ScrollView = new GenericScrollViewNew<SetItem, ISetItemData>(vulkanSetView.GetScrollViewWithScrollbar(3), vulkanSetView.InitSetItem);
					ISetItemData[] data = vulkanSetView.InitData();
					list.Add(vulkanSetView.ScrollView.RefreshByDataAsync(data));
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

	private const EFunction vulkanFunctionId = EFunction.Vulkan;

	private string[] mobileRhiNameList = new string[2] { "OpenGL", "Vulkan" };

	private int CurrentIndex = -1;

	private int SelectValue = -1;

	private ButtonItem? BtnCancel;

	private ButtonItem? BtnConfirm;

	private TipsItem? ItemTips;

	private GenericScrollViewNew<SetItem, ISetItemData>? ScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem))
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

	private ISetItemData[] InitData()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<ISetItemData> list = new List<ISetItemData>();
		int num = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.Vulkan);
		MenuConfig value = MenuBaseConfig.Instance.GetMenuConfigByFunctionId(20360).Value;
		string[] array = value.OptionsName();
		int[] array2 = value.OptionsValue();
		int num2 = Array.IndexOf(array2, num);
		if (num2 < 0)
		{
			num = value.OptionsDefault;
			num2 = Array.IndexOf(array2, num);
		}
		CurrentIndex = num2;
		SelectValue = num;
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(new SetItemData
			{
				Index = i,
				Value = array2[i],
				Name = ((array2[i] == 0) ? "ToolsImageSetOpenGLES_Text" : "ToolsImageSetVulkan_Text")
			});
		}
		return list.ToArray();
	}

	protected override void OnBeforeShow()
	{
		GetItem(4).SetUIActive(IsNeedTipsActive());
		ScrollView.SelectGridProxy(CurrentIndex);
	}

	private SetItem InitSetItem()
	{
		return new SetItem
		{
			CallbackClickItem = OnClickItemToggle
		};
	}

	private void OnClickItemToggle(ISetItemData data)
	{
		SelectValue = data.Value;
		ScrollView.SelectGridProxy(data.Index);
		GetItem(4).SetUIActive(IsNeedTipsActive());
	}

	private void OnClickCancel(int _)
	{
		CloseMe();
	}

	private void OnClickConfirm(int _)
	{
		if (SelectValue >= 0)
		{
			GameSettingsManager.Instance.HandleValueChange(EFunction.Vulkan, SelectValue, EGameSettingsApplyReason.WhenUi);
			CloseMe();
		}
	}

	private bool IsNeedTipsActive()
	{
		string obj = mobileRhiNameList[SelectValue];
		string rHIName = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName();
		return obj != rHIName;
	}
}
