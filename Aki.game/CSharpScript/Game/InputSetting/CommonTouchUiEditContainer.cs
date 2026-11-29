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

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditContainer : ITouchUiEditContainer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPanel_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonTouchUiEditContainer _003C_003E4__this;

		public UUIItem parent;

		public CommonTouchUiEditGroup groupConfig;

		public string[] resIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonTouchUiEditContainer commonTouchUiEditContainer = _003C_003E4__this;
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
						goto IL_015f;
					}
					commonTouchUiEditContainer.RootPanel = new CommonTouchUiEditRootPanel();
					val2 = commonTouchUiEditContainer.RootPanel.CreateThenShowByResourceIdAsync("UiView_DynFightEdit", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadPanel_003Ed__2>(ref val, ref this);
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
				UUIItem itemAttachRoot = commonTouchUiEditContainer.RootPanel.GetItemAttachRoot();
				commonTouchUiEditContainer.RootPanel.SetBackgroundTexture(groupConfig.BgTexturePath);
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < resIdList.Length; i++)
				{
					string text = resIdList[i];
					UiPanelBase uiPanelBase = new UiPanelBase();
					commonTouchUiEditContainer.PanelMap[text] = uiPanelBase;
					list.Add(uiPanelBase.CreateThenShowByResourceIdAsync(text, itemAttachRoot));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadPanel_003Ed__2>(ref val, ref this);
					return;
				}
				goto IL_015f;
				IL_015f:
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

	private CommonTouchUiEditRootPanel? RootPanel;

	private readonly Dictionary<string, UiPanelBase> PanelMap = new Dictionary<string, UiPanelBase>();

	[AsyncStateMachine(typeof(_003CLoadPanel_003Ed__2))]
	public UniTask LoadPanel(UUIItem parent, string[] resIdList, CommonTouchUiEditGroup groupConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPanel_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj.resIdList = resIdList;
		obj.groupConfig = groupConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPanel_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetItem(string resId, int index, int subPanelIndex)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!PanelMap.TryGetValue(resId, out UiPanelBase value))
		{
			return null;
		}
		AActor val = value.GetRootActor();
		ULGUIComponentsRegistry val2 = GetLguiComponentsRegistry(value);
		if (val2 == null)
		{
			return null;
		}
		if (subPanelIndex > -1)
		{
			AActor val3 = val2.Components.Get(subPanelIndex);
			if (val3 == null)
			{
				return null;
			}
			UActorComponent componentByClass = val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
			ULGUIComponentsRegistry val4 = (ULGUIComponentsRegistry)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
			if (val4 == null)
			{
				return null;
			}
			val2 = val4;
			val = val3;
		}
		if (index == -1)
		{
			UActorComponent obj = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
			return (UUIItem?)(object)((obj is UUIItem) ? obj : null);
		}
		AActor val5 = val2.Components.Get(index);
		if (val5 == null)
		{
			return null;
		}
		UActorComponent componentByClass2 = val5.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (UUIItem?)(object)((componentByClass2 is UUIItem) ? componentByClass2 : null);
	}

	public UUIItem[] GetRegistryItemList(string resId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!PanelMap.TryGetValue(resId, out UiPanelBase value))
		{
			return new UUIItem[0];
		}
		ULGUIComponentsRegistry lguiComponentsRegistry = GetLguiComponentsRegistry(value);
		if (lguiComponentsRegistry == null)
		{
			return new UUIItem[0];
		}
		List<UUIItem> list = new List<UUIItem>();
		for (int i = 0; i < lguiComponentsRegistry.Components.Num(); i++)
		{
			AActor val = lguiComponentsRegistry.Components.Get(i);
			if (val != null)
			{
				UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem val2 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
				if (val2 != null)
				{
					list.Add(val2);
				}
			}
		}
		return list.ToArray();
	}

	public UUIItem GetRootItem()
	{
		return RootPanel.GetRootItem();
	}

	public void OnViewDestroy()
	{
		foreach (UiPanelBase value in PanelMap.Values)
		{
			value.Destroy();
		}
		PanelMap.Clear();
		if (RootPanel != null)
		{
			RootPanel.Destroy();
		}
	}

	private ULGUIComponentsRegistry? GetLguiComponentsRegistry(UiPanelBase panel)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor rootActor = panel.GetRootActor();
		if (rootActor == null)
		{
			return null;
		}
		UActorComponent componentByClass = rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
		return (ULGUIComponentsRegistry?)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
	}
}
