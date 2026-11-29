using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomLangFilter : UiPanelBase
{
	private enum EDefine
	{
		TogSort,
		TxtSort,
		BtnInfo,
		BtnSetting,
		ScrollView,
		ToggleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLangCustomLangFilter _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLangCustomLangFilter roleLangCustomLangFilter = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (roleLangCustomLangFilter.MaskButton != null)
					{
						goto IL_009f;
					}
					roleLangCustomLangFilter.MaskButton = new DynamicMaskButton();
					roleLangCustomLangFilter.MaskButton.SetButtonFunction(roleLangCustomLangFilter.OnClickedMask);
					UniTask val = roleLangCustomLangFilter.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__10>(ref val2, ref this);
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
				goto IL_009f;
				IL_009f:
				roleLangCustomLangFilter.MaskButton.SetAttachChildItem(roleLangCustomLangFilter.RootItem);
				roleLangCustomLangFilter.MaskButton.SetActive(visibility: true);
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

	protected GenericScrollViewNew<RoleLangCustomFilterTabItem, int> ScrollView;

	public Action<int>? OnToggleChange;

	protected int CurrentSelectedId = -1;

	private DynamicMaskButton MaskButton;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		ScrollView = new GenericScrollViewNew<RoleLangCustomFilterTabItem, int>(GetScrollViewWithScrollbar(4), CreateItem);
		List<int> roleLangCustomInfo = GetRoleLangCustomInfo();
		ScrollView.RefreshByData(roleLangCustomInfo);
		Refresh(-1);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	protected override void OnBeforeDestroy()
	{
		MaskButton?.Destroy();
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		GetExtendToggle(0).OnStateChange.Remove((Action<EToggleState>)OnToggleStateChanged);
	}

	public void Refresh(int data)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectedId = data;
		if (data < 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Btn_VoiceDIY_Filter_All");
		}
		else
		{
			Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(data);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RoleVoiceLanguage value = roleLangCustomConfigById.Value;
			instance.SetLocalTextNew(text, value.Text);
		}
		List<int> roleLangCustomInfo = GetRoleLangCustomInfo();
		ScrollView.RefreshByData(roleLangCustomInfo);
	}

	protected List<int> GetRoleLangCustomInfo()
	{
		List<int> list = new List<int> { -1 };
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		foreach (int item in allLanguageTypeForAudio)
		{
			list.Add(item);
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CShowMaskButton_003Ed__10))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private RoleLangCustomFilterTabItem CreateItem()
	{
		return new RoleLangCustomFilterTabItem
		{
			OnClickedCallback = OnClickedToggleItem,
			CheckIsSelected = CheckIsSelected
		};
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ScrollView.SetActive((int)state == 1);
		if ((int)state == 1)
		{
			ShowMaskButton();
		}
		else
		{
			HideMaskButton();
		}
	}

	private void OnClickedToggleItem(int data)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data);
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
		OnToggleChange?.Invoke(data);
	}

	private bool CheckIsSelected(int data)
	{
		return data == CurrentSelectedId;
	}

	private void OnClickedMask()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
	}
}
