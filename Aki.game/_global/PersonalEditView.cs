using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalEditView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalEditView _003C_003E4__this;

		private List<EPersonalEditDefine> _003CtabData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalEditView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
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
						goto IL_01cc;
					}
					CS_0024_003C_003E8__locals13.EditType = CS_0024_003C_003E8__locals13.OpenParam;
					CS_0024_003C_003E8__locals13.PersonalInfoData = PersonalModel.Instance.GetPersonalInfoData();
					CS_0024_003C_003E8__locals13.ConfirmBtn = new ButtonItem(((ULGUIBehaviour)CS_0024_003C_003E8__locals13.GetButton(3)).RootUIComp.Get());
					CS_0024_003C_003E8__locals13.TabLayout = new GenericLayout<PersonalEditTabItem, EPersonalEditDefine>((UUILayoutBase)(object)CS_0024_003C_003E8__locals13.GetHorizontalLayout(0), CS_0024_003C_003E8__locals13.CreatePersonalEditTabItem);
					_003CtabData_003E5__2 = new List<EPersonalEditDefine>();
					_003CtabData_003E5__2.Add(EPersonalEditDefine.HeadPhoto);
					if (FunctionModel.Instance.IsOpen(10061))
					{
						_003CtabData_003E5__2.Add(EPersonalEditDefine.Card);
					}
					if (FunctionModel.Instance.IsOpen(10082))
					{
						_003CtabData_003E5__2.Add(EPersonalEditDefine.PlayerTitle);
					}
					val2 = CS_0024_003C_003E8__locals13.TabLayout.RefreshByDataAsync(_003CtabData_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				int num2 = _003CtabData_003E5__2.FindIndex((EPersonalEditDefine personalEditType) => personalEditType == CS_0024_003C_003E8__locals13.EditType);
				num2 = ((num2 >= 0) ? num2 : 0);
				CS_0024_003C_003E8__locals13.TabLayout.SelectGridProxy(num2);
				val2 = CS_0024_003C_003E8__locals13.ShowContent(CS_0024_003C_003E8__locals13.EditType);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_01cc;
				IL_01cc:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabData_003E5__2 = null;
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
	private struct _003CShowContent_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalEditView _003C_003E4__this;

		public EPersonalEditDefine personalEditType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalEditView personalEditView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					personalEditView.EditType = personalEditType;
					personalEditView.PersonalHeadPhotoComponent?.SetActive(visibility: false);
					personalEditView.PersonalCardComponent?.SetActive(visibility: false);
					personalEditView.PersonalTitleComponent?.SetActive(visibility: false);
					switch (personalEditType)
					{
					case EPersonalEditDefine.HeadPhoto:
						break;
					case EPersonalEditDefine.Card:
						goto IL_0156;
					case EPersonalEditDefine.PlayerTitle:
						goto IL_0234;
					default:
						goto end_IL_000f;
					}
					if (personalEditView.PersonalHeadPhotoComponent == null)
					{
						personalEditView.PersonalHeadPhotoComponent = new PersonalHeadPhotoComponent();
						personalEditView.PersonalHeadPhotoComponent.SetRefreshConfirmBtn(personalEditView.RefreshBtnConfirm);
						val2 = personalEditView.PersonalHeadPhotoComponent.CreateThenShowByResourceIdAsync("UiItem_EditHead", personalEditView.GetItem(4));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0117;
					}
					personalEditView.PersonalHeadPhotoComponent.SetActive(visibility: true);
					goto IL_012c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f5;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02dc;
					}
					IL_02dc:
					val.GetResult();
					goto IL_02f1;
					IL_0117:
					val.GetResult();
					goto IL_012c;
					IL_02f1:
					personalEditView.ConfirmBtn?.SetFunction(personalEditView.PersonalTitleComponent.OnClickConfirm);
					break;
					IL_01f5:
					val.GetResult();
					goto IL_020a;
					IL_0156:
					if (personalEditView.PersonalCardComponent == null)
					{
						personalEditView.PersonalCardComponent = new PersonalCardComponent(null, isPreview: false, personalEditView.PersonalInfoData);
						personalEditView.PersonalCardComponent.SetRefreshConfirmBtn(personalEditView.RefreshBtnConfirm);
						val2 = personalEditView.PersonalCardComponent.CreateThenShowByResourceIdAsync("UiItem_EditCard", personalEditView.GetItem(4));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_01f5;
					}
					personalEditView.PersonalCardComponent.SetActive(visibility: true);
					goto IL_020a;
					IL_012c:
					personalEditView.ConfirmBtn?.SetFunction(personalEditView.PersonalHeadPhotoComponent.OnClickConfirm);
					break;
					IL_0234:
					if (personalEditView.PersonalTitleComponent == null)
					{
						personalEditView.PersonalTitleComponent = new PersonalPlayerTitleComponent();
						personalEditView.PersonalTitleComponent.SetPersonalInfoData(personalEditView.PersonalInfoData);
						personalEditView.PersonalTitleComponent.SetRefreshConfirmBtn(personalEditView.RefreshBtnConfirm);
						val2 = personalEditView.PersonalTitleComponent.CreateThenShowByResourceIdAsync("UiItem_EditTitles", personalEditView.GetItem(4));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowContent_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_02dc;
					}
					personalEditView.PersonalTitleComponent.SetActive(visibility: true);
					goto IL_02f1;
					IL_020a:
					personalEditView.ConfirmBtn?.SetFunction(personalEditView.PersonalCardComponent.OnClickConfirm);
					break;
					end_IL_000f:
					break;
				}
				personalEditView.UpdateCollectNum();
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

	private EPersonalEditDefine EditType;

	private GenericLayout<PersonalEditTabItem, EPersonalEditDefine>? TabLayout;

	private PersonalCardComponent? PersonalCardComponent;

	private PersonalHeadPhotoComponent? PersonalHeadPhotoComponent;

	private PersonalPlayerTitleComponent? PersonalTitleComponent;

	private PersonalInfoData? PersonalInfoData;

	private ButtonItem? ConfirmBtn;

	private new EPersonalEditDefine OpenParam => (EPersonalEditDefine)base.OpenParam;

	public PersonalEditView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIInteractionGroup))
		};
	}

	private PersonalEditTabItem CreatePersonalEditTabItem()
	{
		PersonalEditTabItem personalEditTabItem = new PersonalEditTabItem();
		personalEditTabItem.SetToggleCallBack(TabItemToggleClick);
		return personalEditTabItem;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
	}

	public void TabItemToggleClick(int gridIndex, EPersonalEditDefine personalEditType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		TabLayout.SelectGridProxy(gridIndex);
		UniTaskExtensions.Forget(ShowContent(personalEditType));
	}

	[AsyncStateMachine(typeof(_003CShowContent_003Ed__15))]
	public UniTask ShowContent(EPersonalEditDefine personalEditType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowContent_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.personalEditType = personalEditType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowContent_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateCollectNum()
	{
		int num = 0;
		switch (EditType)
		{
		case EPersonalEditDefine.HeadPhoto:
			num = PersonalModel.Instance.GetUnlockHeadNum();
			break;
		case EPersonalEditDefine.Card:
			num = PersonalInfoData.GetUnlockCardDataCount();
			break;
		case EPersonalEditDefine.PlayerTitle:
			num = PersonalModel.Instance.GetUnlockTitleDataCount();
			break;
		}
		LguiUtil.Instance.SetLocalText(GetText(2), "Collected", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	public void OnClickedConfirm()
	{
	}

	protected override void OnBeforeDestroy()
	{
		PersonalHeadPhotoComponent?.Destroy();
		PersonalHeadPhotoComponent = null;
		PersonalCardComponent?.Destroy();
		PersonalCardComponent = null;
		PersonalTitleComponent?.Destroy();
		PersonalTitleComponent = null;
	}

	public void RefreshBtnConfirm(bool isInteractive, bool isBeUsed)
	{
		ConfirmBtn.SetEnableClick(isInteractive);
		GetInteractionGroup(5).SetInteractable(isInteractive);
		string text = "";
		if (EditType != EPersonalEditDefine.PlayerTitle)
		{
			text = (isBeUsed ? "Text_InUse_Text" : "ConfirmBox_173_ButtonText_1");
		}
		else
		{
			text = (isBeUsed ? "Text_PhantomTakeOff_Text" : "ConfirmBox_173_ButtonText_1");
		}
		ConfirmBtn.SetLocalTextNew(text);
	}

	private void OnClose()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PersonalOptionView))
		{
			UiManager.Instance.CloseView(EUiViewName.PersonalOptionView);
		}
		UiManager.Instance.CloseView(EUiViewName.PersonalEditView);
	}
}
