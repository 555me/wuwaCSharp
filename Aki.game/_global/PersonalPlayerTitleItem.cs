using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalPlayerTitleItem : GridProxyAbstract<PersonalPlayerTitleData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PersonalPlayerTitleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PersonalPlayerTitleItem personalPlayerTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = personalPlayerTitleItem.GetItem(4);
					personalPlayerTitleItem.PlayerTitleItem = new PlayerTitleItem();
					personalPlayerTitleItem.PlayerTitleItem.SetIsPreview(isPreview: true);
					UniTask val = personalPlayerTitleItem.PlayerTitleItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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

	private PersonalPlayerTitleData? PersonalPlayerTitleData;

	private PlayerTitleItem? PlayerTitleItem;

	private Action<int, PersonalPlayerTitleData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickToggle)) };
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

	public override void Refresh(PersonalPlayerTitleData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			PersonalPlayerTitleData = data;
			GridIndex = gridIndex;
			RefreshRedDot(data);
			SetToggleState(isSelected);
			RefreshState(data);
			if (PlayerTitleItem != null)
			{
				int sex = PersonalModel.Instance.GetSex();
				PlayerTitleItem.Refresh(data.PlayerTitleId, data.StarLevel, sex);
			}
		}
	}

	private void RefreshRedDot(PersonalPlayerTitleData data)
	{
		GetItem(0).SetUIActive(data.GetIsShowRedDot());
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(GridIndex, PersonalPlayerTitleData);
		}
	}

	public void SetToggleCallBack(Action<int, PersonalPlayerTitleData> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
		if (PersonalPlayerTitleData.GetIsShowRedDot())
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.PlayerTitleRecord) ?? new Dictionary<int, bool>();
			dictionary[PersonalPlayerTitleData.PlayerTitleId] = false;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PlayerTitleRecord, dictionary);
			GetItem(0).SetUIActive(false);
			EventSystem.Instance.Emit(EEventName.OnPlayerTitleRefreshRedDot);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	public void RefreshState(PersonalPlayerTitleData personalTitle)
	{
		UUIItem? item = GetItem(3);
		UUIItem item2 = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!personalTitle.IsEffective());
		}
		PersonalInfoData personalInfoData = PersonalModel.Instance.GetPersonalInfoData();
		if (item2 != null)
		{
			item2.SetUIActive(personalTitle.PlayerTitleId == personalInfoData?.CurPlayerTitleId);
		}
		bool flag = personalTitle.IsTimeLimitTitle();
		UUIItem item3 = GetItem(5);
		UUIText text = GetText(6);
		if (item3 != null)
		{
			bool uIActive = flag && !personalTitle.IsExpired();
			item3.SetUIActive(uIActive);
		}
		if (flag && !personalTitle.IsExpired() && text != null)
		{
			int remainingDays = personalTitle.GetRemainingDays();
			LguiUtil.Instance.SetLocalTextNew(text, "LimitTimeTitleShowTime", new _003C_003Ez__ReadOnlySingleElementList<object>(remainingDays));
		}
	}
}
