using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Birthday.View;

public class BirthdayRoleSelectView : UiViewBase, IUiViewResource
{
	private class EComponents
	{
		public const int TextTip = 0;

		public const int LoopScrollViewRoleHead = 1;

		public const int ItemRoleHead = 2;

		public const int ButtonGoto = 3;

		public const int TextInvite = 4;

		public const int TxtTitle = 5;

		public const int BtnClose = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BirthdayRoleSelectView _003C_003E4__this;

		private List<int> _003CroleIdList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BirthdayRoleSelectView birthdayRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BirthdayInfo birthdayInfo = birthdayRoleSelectView.OpenParam as BirthdayInfo;
					birthdayRoleSelectView.TriggerType = birthdayInfo.TriggerType;
					birthdayRoleSelectView.Year = birthdayInfo.Year;
					birthdayRoleSelectView.SelectedRoleId = birthdayInfo.RoleId;
					UUILoopScrollViewComponent? loopScrollViewComponent = birthdayRoleSelectView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)birthdayRoleSelectView.GetItem(2)).GetOwner();
					birthdayRoleSelectView.RoleHeadScrollView = new LoopScrollView<BirthdayRoleHeadItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), birthdayRoleSelectView.CreateItem);
					_003CroleIdList_003E5__2 = BirthdayModel.Instance.GetRoleIdList();
					UniTask val = birthdayRoleSelectView.RoleHeadScrollView.RefreshByDataAsync(_003CroleIdList_003E5__2, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				if (birthdayRoleSelectView.SelectedRoleId.HasValue)
				{
					int gridIndex = _003CroleIdList_003E5__2.IndexOf(birthdayRoleSelectView.SelectedRoleId.Value);
					birthdayRoleSelectView.RoleHeadScrollView.SelectGridProxy(gridIndex);
					birthdayRoleSelectView.RoleHeadScrollView.ScrollToGridIndex(gridIndex);
				}
				DateTime birthdayDate = BirthdayModel.Instance.GetBirthdayDate(birthdayRoleSelectView.Year);
				LguiUtil.Instance.SetLocalTextNew(birthdayRoleSelectView.GetText(0), "BirthdaySelectedTip", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { birthdayRoleSelectView.Year, birthdayDate.Month, birthdayDate.Day }));
				birthdayRoleSelectView.SetButtonText();
				if (birthdayRoleSelectView.TriggerType == BirthdayDefine.ETriggerType.ReSelect)
				{
					((ULGUIBehaviour)birthdayRoleSelectView.GetButton(6)).RootUIComp.Get().SetUIActive(true);
				}
				else
				{
					((ULGUIBehaviour)birthdayRoleSelectView.GetButton(6)).RootUIComp.Get().SetUIActive(false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleIdList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleIdList_003E5__2 = null;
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

	private LoopScrollView<BirthdayRoleHeadItem, int>? RoleHeadScrollView;

	private int? SelectedRoleId;

	private int Year;

	private BirthdayDefine.ETriggerType TriggerType;

	public BirthdayRoleSelectView(UiViewInfo info)
		: base(info)
	{
	}

	public string GetExtraResourceId(object? param = null)
	{
		if (!(param is BirthdayInfo birthdayInfo))
		{
			return "";
		}
		return BirthdayModel.Instance.GetRoleSelectViewResource(birthdayInfo.Year);
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickGotoButton));
		num++;
		span2[num] = (6, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (TriggerType == BirthdayDefine.ETriggerType.ReSelect)
		{
			UiViewSequence.StartSequenceName = "ShowView";
		}
	}

	private void SetButtonText()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string item = "";
		if (SelectedRoleId.HasValue)
		{
			RoleInfo value = ConfigRoleInfoById.GetConfig(SelectedRoleId.Value, true).Value;
			item = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "BirthdaySelected_Invite", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}

	private BirthdayRoleHeadItem CreateItem()
	{
		return new BirthdayRoleHeadItem
		{
			OnToggleClickCallBack = OnToggleClickCallBack
		};
	}

	private void OnToggleClickCallBack(int index, int roleId)
	{
		if (SelectedRoleId == roleId)
		{
			SelectedRoleId = null;
			SetButtonText();
			RoleHeadScrollView.DeselectCurrentGridProxy();
		}
		else
		{
			SelectedRoleId = roleId;
			SetButtonText();
			RoleHeadScrollView.SelectGridProxy(index);
		}
	}

	private void OnClickGotoButton()
	{
		if (!SelectedRoleId.HasValue)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BirthdayUnSelectedRole");
		}
		else if (TriggerType == BirthdayDefine.ETriggerType.ReSelect)
		{
			EventSystem.Instance.Emit(EEventName.OnBirthRoleChange, SelectedRoleId.Value);
			CloseMe();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BirthdaySelectConfirmView, new BirthdayInfo(TriggerType, Year, SelectedRoleId.Value));
		}
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}
}
