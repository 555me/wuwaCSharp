using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class EditTeamItem : GridProxyAbstract<EditTeamData>
{
	private static class EEditTeamItem
	{
		public const int Toggle = 0;

		public const int RoleIcon = 1;

		public const int RoleLockIcon = 2;

		public const int RoleLevel = 3;

		public const int RoleName = 4;

		public const int FirstCharacterItem = 5;

		public const int SecondCharacterItem = 6;

		public const int ThirdCharacterItem = 7;

		public const int LockItem = 8;

		public const int LockText = 9;

		public const int UnlockItem = 10;

		public const int RedDot = 11;

		public const int TaskTipItem = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCharacterItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EditTeamItem _003C_003E4__this;

		public UUIItem uiItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditTeamItem editTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CharacterItem characterItem = new CharacterItem();
					editTeamItem.CharacterList.Add(characterItem);
					UniTask val = characterItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCharacterItem_003Ed__8>(ref val2, ref this);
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

		public EditTeamItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EditTeamItem editTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					editTeamItem.GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)editTeamItem.OnCanExecuteChange);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						editTeamItem.InitCharacterItem(editTeamItem.GetItem(5)),
						editTeamItem.InitCharacterItem(editTeamItem.GetItem(6)),
						editTeamItem.InitCharacterItem(editTeamItem.GetItem(7))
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
				editTeamItem.GetItem(11).SetUIActive(false);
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

	protected List<CharacterItem> CharacterList = new List<CharacterItem>();

	protected TEditTeamClick OnClickEvent;

	protected TEditTeamCanExecuteChange? CanExecuteChange;

	protected TEditTeamItemSelected? IsItemSelected;

	protected EditTeamData Data;

	protected bool RedDotState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggle)) };
	}

	[AsyncStateMachine(typeof(_003CInitCharacterItem_003Ed__8))]
	private UniTask InitCharacterItem(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCharacterItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCharacterItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	public override void Refresh(EditTeamData data, bool isSelected, int gridIndex)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(8).SetUIActive(!data.IsOwn);
		GetItem(10).SetUIActive(data.IsOwn);
		((UUIItem)GetTexture(2)).SetUIActive(!data.IsOwn);
		((UUIItem)GetTexture(1)).SetUIActive(data.IsOwn);
		EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(Data.Id);
		EEditTeamDataUnLockState teamDataUnLockState = data.GetTeamDataUnLockState();
		GetItem(12).SetUIActive(teamDataUnLockState == EEditTeamDataUnLockState.TaskUnFinish);
		if (!data.IsOwn)
		{
			SetToggleState(isSelected: false);
			string unLockConditionDesc = data.GetUnLockConditionDesc();
			GetText(9).SetText(unLockConditionDesc, true);
			SetTextureByPath(entrustRoleById.Icon, GetTexture(2));
			return;
		}
		bool isSelected2 = IsItemSelected?.Invoke(Data.Id) ?? isSelected;
		SetToggleState(isSelected2);
		List<CharacterData> characterDataList = data.GetCharacterDataList();
		for (int i = 0; i < characterDataList.Count; i++)
		{
			CharacterList[i].Refresh(characterDataList[i], isSelected: false, 0);
		}
		SetTextureByPath(entrustRoleById.Icon, GetTexture(1));
		GetText(3).SetText(Data.Level.ToString(), true);
		GetText(4).SetText(Data.Name, true);
		RefreshRedDot(Data.Id);
	}

	public void RefreshRedDot(int roleId)
	{
		bool flag = MoonChasingModel.Instance.CheckRoleIdRedDotState(roleId);
		if (RedDotState != flag)
		{
			RedDotState = flag;
			GetItem(11).SetUIActive(RedDotState);
		}
	}

	private void ReadRedDot()
	{
		if (RedDotState && Data.IsOwn)
		{
			MoonChasingModel.Instance.ReadRoleIdUnlockFlag(Data.Id);
			RefreshRedDot(Data.Id);
		}
	}

	private void OnToggle(EToggleState state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ReadRedDot();
		OnClickEvent(Data.Id, (int)state == 1, GridIndex);
	}

	private bool OnCanExecuteChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		if (CanExecuteChange == null)
		{
			return true;
		}
		return CanExecuteChange(Data.Id, toggleState);
	}

	public void SetClickEvent(TEditTeamClick onClickEvent)
	{
		OnClickEvent = onClickEvent;
	}

	public void SetCanExecuteChange(TEditTeamCanExecuteChange? canExecuteChange)
	{
		CanExecuteChange = canExecuteChange;
	}

	public void SetIsItemSelected(TEditTeamItemSelected? isItemSelected)
	{
		IsItemSelected = isItemSelected;
	}

	public void SetToggleState(bool isSelected, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), bFireEvent, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false);
	}
}
