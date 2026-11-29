using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Ui.HotFix;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.SdkView;

public class SdkProtocolView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int EnterButton = 0;

		public const int CancelButton = 1;

		public const int ButtonL1 = 2;

		public const int DescText = 3;

		public const int VerticalLayout = 4;

		public const int TitleText = 5;

		public const int ButtonR1 = 6;

		public const int ButtonTriangle = 7;

		public const int ButtonL2 = 8;

		public const int ButtonR2 = 9;

		public const int LeftButtonText = 10;

		public const int RightButtonText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UObject worldContext;

		public USceneComponent root;

		public SdkProtocolView _003C_003E4__this;

		private Awaiter<AActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SdkProtocolView sdkProtocolView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LaunchUtil.LoadResourceAsync("/Game/Aki/UI/Module/HotFix/Prefab/UiView_PSProtocol.UiView_PSProtocol", worldContext, root, sdkProtocolView.OnViewLoadCallback, "Launch.Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInit_003Ed__14>(ref val, ref this);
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
				PlatformReportAgreementShow eventData = new PlatformReportAgreementShow();
				PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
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

	private SdkProtocolViewData? ViewData;

	private UUIText? DescText;

	private UUIText? TitleText;

	private UUIButtonComponent? EnterButton;

	private UUIButtonComponent? CancelButton;

	private UUIButtonComponent? ButtonL1;

	private UUIButtonComponent? ButtonR1;

	private UUIButtonComponent? ButtonTriangle;

	private UUIButtonComponent? ButtonL2;

	private UUIButtonComponent? ButtonR2;

	private readonly List<UUIButtonComponent> LayoutButtonList = new List<UUIButtonComponent>();

	private readonly List<ProtocolItem> CurrentCopyProtocolArray = new List<ProtocolItem>();

	public void SetViewData(SdkProtocolViewData data)
	{
		ViewData = data;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__14))]
	public UniTask Init(UObject worldContext, USceneComponent? root)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj.root = root;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnViewLoadCallback(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		DescText = GetText(3);
		TitleText = GetText(5);
		EnterButton = GetButton(0);
		CancelButton = GetButton(1);
		UUIButtonComponent? enterButton = EnterButton;
		if (enterButton != null)
		{
			enterButton.OnClickCallBack.Bind((Action)OnClickEnterButton);
		}
		UUIButtonComponent? cancelButton = CancelButton;
		if (cancelButton != null)
		{
			cancelButton.OnClickCallBack.Bind((Action)OnClickCancelButton);
		}
		ButtonL1 = GetButton(2);
		ButtonR1 = GetButton(6);
		ButtonTriangle = GetButton(7);
		ButtonL2 = GetButton(8);
		ButtonR2 = GetButton(9);
		LayoutButtonList.Add(ButtonL1);
		LayoutButtonList.Add(ButtonR1);
		LayoutButtonList.Add(ButtonTriangle);
		LayoutButtonList.Add(ButtonL2);
		LayoutButtonList.Add(ButtonR2);
		for (int i = 0; i < LayoutButtonList.Count; i++)
		{
			((ULGUIBehaviour)LayoutButtonList[i]).RootUIComp.Get().SetUIActive(false);
		}
		HotFixManager.SetLocalText(GetText(10), "SdkProtocolRefuse");
		HotFixManager.SetLocalText(GetText(11), "SdkProtocolConfirm");
		RefreshView();
	}

	public void RefreshView()
	{
		RefreshDesc();
		RefreshTitle();
		RefreshLayout();
	}

	private void OnClickEnterButton()
	{
		ViewData?.EnterCallback?.Invoke();
	}

	private void OnClickCancelButton()
	{
		ViewData?.CancelCallback?.Invoke();
	}

	private void RefreshLayout()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (ViewData?.LayoutData != null)
		{
			int count = ViewData.LayoutData.Count;
			for (int i = 0; i < count; i++)
			{
				ProtocolItem protocolItem = new ProtocolItem(this);
				protocolItem.SetActor(((UActorComponent)((ULGUIBehaviour)LayoutButtonList[i]).RootUIComp.Get()).GetOwner());
				protocolItem.SetActive(visibility: true);
				protocolItem.Refresh(ViewData.LayoutData[i]);
				CurrentCopyProtocolArray.Add(protocolItem);
			}
		}
	}

	private void RefreshTitle()
	{
		if (ViewData != null && TitleText != null)
		{
			HotFixManager.SetLocalText(TitleText, ViewData.TitleId);
		}
	}

	private void RefreshDesc()
	{
		if (ViewData != null && DescText != null)
		{
			HotFixManager.SetLocalText(DescText, ViewData.DescTextId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CurrentCopyProtocolArray.Clear();
	}
}
