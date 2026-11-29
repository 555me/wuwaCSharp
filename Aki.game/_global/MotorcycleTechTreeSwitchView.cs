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

public class MotorcycleTechTreeSwitchView : UiViewBase
{
	private class EMotorTechTreeSwitchComponent
	{
		public const int ItemCaption = 0;

		public const int Layout = 1;

		public const int LayoutItem = 2;

		public const int BtnConfirm = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeSwitchView _003C_003E4__this;

		private int _003CcurTreeType_003E5__2;

		private List<int> _003CtreeTypeList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeSwitchView motorcycleTechTreeSwitchView = _003C_003E4__this;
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
						goto IL_01c5;
					}
					string stringConfig = ConfigCommonParamById.GetStringConfig("MotorTechTreeSwitchIcon");
					motorcycleTechTreeSwitchView.CaptionItem = new PopupCaptionItem(motorcycleTechTreeSwitchView.GetItem(0));
					motorcycleTechTreeSwitchView.CaptionItem.SetCloseCallBack(motorcycleTechTreeSwitchView.OnBackButtonClick);
					motorcycleTechTreeSwitchView.CaptionItem.SetHelpBtnActive(state: false);
					if (!string.IsNullOrEmpty(stringConfig))
					{
						motorcycleTechTreeSwitchView.CaptionItem.SetTitleIcon(stringConfig);
					}
					motorcycleTechTreeSwitchView.SwitchBtnItem = new ButtonItem();
					val2 = motorcycleTechTreeSwitchView.SwitchBtnItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeSwitchView.GetButton(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				motorcycleTechTreeSwitchView.SwitchBtnItem.SetFunction(motorcycleTechTreeSwitchView.OnBtnSwitchClick);
				motorcycleTechTreeSwitchView.TechTreeLayout = new GenericLayout<MotorcycleTechTreeSwitchItem, int>((UUILayoutBase)(object)motorcycleTechTreeSwitchView.GetHorizontalLayout(1), motorcycleTechTreeSwitchView.InitItem);
				_003CcurTreeType_003E5__2 = MotorcycleDevelopModel.Instance.GetCurTreeType();
				_003CtreeTypeList_003E5__3 = MotorcycleDevelopModel.Instance.GetActivatedTreeTypeList();
				motorcycleTechTreeSwitchView.CacheCurTreeType = _003CcurTreeType_003E5__2;
				val2 = motorcycleTechTreeSwitchView.TechTreeLayout.RefreshByDataAsync(_003CtreeTypeList_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_01c5;
				IL_01c5:
				val.GetResult();
				int num2 = Array.IndexOf(_003CtreeTypeList_003E5__3.ToArray(), _003CcurTreeType_003E5__2);
				motorcycleTechTreeSwitchView.TechTreeLayout.SelectGridProxy((num2 >= 0) ? num2 : 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtreeTypeList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtreeTypeList_003E5__3 = null;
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

	private ButtonItem? SwitchBtnItem;

	private GenericLayout<MotorcycleTechTreeSwitchItem, int>? TechTreeLayout;

	private UUIExtendToggle? CurrentSelectToggle;

	private int SelectedTechTreeType;

	private int CacheCurTreeType;

	private bool IsLockByTime => MotorcycleDevelopModel.Instance.IsSwitchTechTreeTimeLocked();

	private bool IsLockByPlayerStatus => MotorcycleDevelopModel.Instance.IsSwitchTechTreePlayerLocked();

	public MotorcycleTechTreeSwitchView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent))
		};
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

	protected override void OnBeforeShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetHorizontalLayout(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem?.Destroy();
	}

	private MotorcycleTechTreeSwitchItem InitItem()
	{
		return new MotorcycleTechTreeSwitchItem
		{
			OnClickToggleBack = OnClickItem
		};
	}

	private void OnClickItem(int treeType, UUIExtendToggle toggle)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		SelectedTechTreeType = treeType;
		bool enableClick = SelectedTechTreeType != CacheCurTreeType;
		SwitchBtnItem.SetEnableClick(enableClick);
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}

	private void OnBtnSwitchClick(int _)
	{
		if (IsLockByTime)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorBike_TechTree_ChangeFail_Time");
		}
		else
		{
			if (IsLockByPlayerStatus)
			{
				return;
			}
			int curTreeType = MotorcycleDevelopModel.Instance.GetCurTreeType();
			if (SelectedTechTreeType == curTreeType)
			{
				CloseMe();
				return;
			}
			MotorcycleDevelopController.Instance.RequestMotorTechTreeSwitch(SelectedTechTreeType, () =>
			{
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				int? intConfig = ConfigCommonParamById.GetIntConfig("SwitchMotorTechTreeCD");
				if (intConfig.HasValue)
				{
					MotorcycleDevelopModel.Instance.StartSwitchTechTreeLockTimer(intConfig.Value);
				}
				MotorTechTree value = MotorConfig.Instance.GetMotorTechTreeConfig(SelectedTechTreeType).Value;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorBike_TechTree_ChangeSuccess", localTextNew);
				CloseMe();
			});
		}
	}
}
