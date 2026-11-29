using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendView : UiViewBase
{
	private enum EComp
	{
		CaptionItem,
		SimpleToggle,
		PnlLeft,
		PnlRight,
		Button
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLeftPanelView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendView visionNewRecommendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendView.LeftPanelView = new VisionNewRecommendLeftPanelView(visionNewRecommendView.Proxy);
					IVisionRecommendViewOpenParam visionRecommendViewOpenParam = visionNewRecommendView.OpenParam as IVisionRecommendViewOpenParam;
					visionNewRecommendView.Proxy.CurrentSelectRoleId = visionRecommendViewOpenParam.RoleId;
					UniTask val = visionNewRecommendView.LeftPanelView.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLeftPanelView_003Ed__14>(ref val2, ref this);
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
	private struct _003CInitRightPanelView_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendView visionNewRecommendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendView.RightPanelView = new VisionNewRecommendRightPanelView(visionNewRecommendView.Proxy);
					UniTask val = visionNewRecommendView.RightPanelView.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRightPanelView_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendView visionNewRecommendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionNewRecommendView.InitProxy();
					visionNewRecommendView.InitOpenParam();
					visionNewRecommendView.InitCaptionItem();
					visionNewRecommendView.InitButton();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						visionNewRecommendView.InitLeftPanelView(),
						visionNewRecommendView.InitRightPanelView()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private VisionNewRecommendProxy? Proxy;

	private VisionNewRecommendLeftPanelView? LeftPanelView;

	private VisionNewRecommendRightPanelView? RightPanelView;

	private ButtonItem? Button;

	private Action<int, int, int?>? OnChangeFetterGroupSuccessCallBack;

	public VisionNewRecommendView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickSimpleToggle)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitProxy()
	{
		Proxy = new VisionNewRecommendProxy();
		Proxy.MainViewSequence = UiViewSequence;
	}

	private void InitButton()
	{
		Button = new ButtonItem(GetItem(4));
		if ((OpenParam as IVisionRecommendViewOpenParam).IsFromRoleDev)
		{
			Button.TrySetLocalTextNew("PhantomRecommend_Button05");
			Button.SetFunction(OnClickChangeBtn);
		}
		else
		{
			Button.TrySetLocalTextNew("PhantomRecommend_Button03");
			Button.SetFunction(OnClickPreviewBtn);
		}
	}

	private void OnClickChangeBtn(int _)
	{
		OnChangeFetterGroupSuccessCallBack?.Invoke(Proxy.CurrentSelectRoleId, Proxy.CurrentSelectFetterRecommendInfo.GetPlanId(), Proxy.CurrentSelectFirstVisionMonsterId);
		CloseMe();
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseCallBack);
		CaptionItem.SetTitleLocalText("PrefabTextItem_PhantomRecommend_Text");
	}

	[AsyncStateMachine(typeof(_003CInitLeftPanelView_003Ed__14))]
	private UniTask InitLeftPanelView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLeftPanelView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLeftPanelView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRightPanelView_003Ed__15))]
	private UniTask InitRightPanelView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRightPanelView_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRightPanelView_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseCallBack()
	{
		CloseMe();
	}

	protected override void OnHandleReleaseScene()
	{
		TryHideUiRoleModel();
	}

	private void TryHideUiRoleModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelBase model = roleSystemRoleActor.Model;
			UiModelUtil.Instance.StopFade(model);
			UiModelUtil.Instance.SetDitherEffect(model, 0f);
			UiModelUtil.Instance.SetVisible(model, visible: false);
		}
	}

	protected override void OnBeforeShow()
	{
		TryHideUiRoleModel();
	}

	protected override void OnStart()
	{
		RefreshSimpleToggleState();
	}

	private void RefreshSimpleToggleState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(Proxy.IsSimpleMode ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, true);
		}
	}

	private void InitOpenParam()
	{
		IVisionRecommendViewOpenParam visionRecommendViewOpenParam = OpenParam as IVisionRecommendViewOpenParam;
		OnChangeFetterGroupSuccessCallBack = visionRecommendViewOpenParam.SuccessCallBack;
		Proxy.GetSelectedPlanIdCallBack = visionRecommendViewOpenParam.GetSelectedPlanIdCallBack;
		Proxy.GetSelectedFirstVisionMonsterIdCallBack = visionRecommendViewOpenParam.GetSelectedFirstVisionMonsterIdCallBack;
		Proxy.IsFromRoleDev = visionRecommendViewOpenParam.IsFromRoleDev;
	}

	private void OnClickGuideBtn()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool showFastFilter = RoleModel.Instance.IsRoleOwned(Proxy.CurrentSelectRoleId);
		UniTaskExtensions.Forget(PhantomBattleController.Instance.OpenPhantomBattleFetterView(Proxy.CurrentSelectFetterRecommendInfo.GetRecommendFetterGroupId(), Proxy.CurrentSelectRoleId, showFastFilter, Proxy.CurrentSelectFetterRecommendInfo.BuildFetterList()));
	}

	private void OnClickTrackBtn()
	{
		CalabashController.Instance.JumpToCalabashCollectTabView(Proxy.CurrentSelectFirstVisionMonsterId);
	}

	private void OnClickPreviewBtn(int _)
	{
		VisionNewRecommendPreviewViewOpenParam param = new VisionNewRecommendPreviewViewOpenParam
		{
			Proxy = Proxy,
			OnApplySuccess = () =>
			{
				CloseMe();
			}
		};
		UiManager.Instance.OpenView(EUiViewName.VisionNewRecommendPreviewView, param);
	}

	private void OnClickSimpleToggle(EToggleState _)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		VisionNewRecommendProxy? proxy = Proxy;
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		proxy.IsSimpleMode = extendToggle != null && (int)extendToggle.GetToggleState() == 1;
		RightPanelView?.RefreshSimpleMode();
	}
}
