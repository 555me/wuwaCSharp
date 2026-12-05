using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassWeaponView : UiTabViewBase
{
	private enum EComponent
	{
		WeaponDetailItem,
		WeaponScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassWeaponView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassWeaponView battlePassWeaponView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battlePassWeaponView.WeaponDetailComponent = new WeaponDetailTipsComponent();
					battlePassWeaponView.WeaponListComponent = new WeaponListComponent();
					battlePassWeaponView.WeaponListComponent.Init(battlePassWeaponView.GetScrollViewWithScrollbar(1));
					battlePassWeaponView.WeaponListComponent.SetWeaponChangeCallBack(battlePassWeaponView.OnWeaponChange);
					List<WeaponDataBase> weaponDataList = BattlePassModel.Instance.GetWeaponDataList();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						battlePassWeaponView.WeaponDetailComponent.CreateThenShowByActorAsync(((UActorComponent)battlePassWeaponView.GetItem(0)).GetOwner()),
						battlePassWeaponView.WeaponListComponent.UpdateDataList(weaponDataList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				battlePassWeaponView.WeaponDetailComponent.SetCanShowEquip();
				WeaponSkeletalObserverHandles weaponSkeletalObserverHandles = (WeaponSkeletalObserverHandles)battlePassWeaponView.ExtraParams;
				battlePassWeaponView.WeaponObserver = weaponSkeletalObserverHandles.WeaponObserver;
				battlePassWeaponView.WeaponScabbardObserver = weaponSkeletalObserverHandles.WeaponScabbardObserver;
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

	private WeaponDetailTipsComponent? WeaponDetailComponent;

	private WeaponListComponent? WeaponListComponent;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private EToggleState ToggleState = (EToggleState)1;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		WeaponListComponent?.SetCurSelect(0);
	}

	protected override void OnAfterHide()
	{
		WeaponListComponent?.CancelSelect();
	}

	private void OnWeaponChange()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		WeaponTrialData weaponTrialData = (WeaponTrialData)WeaponListComponent.GetCurSelectedData();
		WeaponTrialData fullLevelWeaponData = weaponTrialData.GetFullLevelWeaponData();
		if (fullLevelWeaponData != null)
		{
			weaponTrialData = (((int)ToggleState == 1) ? fullLevelWeaponData : weaponTrialData);
		}
		WeaponDetailComponent.UpdateComponent(weaponTrialData);
		WeaponController.Instance.OnSelectedWeaponChange(weaponTrialData, WeaponObserver, WeaponScabbardObserver, -1, needMeshStreaming: true);
	}

	public void OnClickFullLevelToggle(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshToggleState(state);
	}

	public void RefreshToggleState(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (state == ToggleState)
		{
			return;
		}
		ToggleState = state;
		if (IsShowOrShowing)
		{
			WeaponTrialData weaponTrialData = (WeaponTrialData)WeaponListComponent.GetCurSelectedData();
			WeaponTrialData fullLevelWeaponData = weaponTrialData.GetFullLevelWeaponData();
			if ((int)state == 1 && fullLevelWeaponData != null)
			{
				weaponTrialData = fullLevelWeaponData;
			}
			WeaponDetailComponent.UpdateComponent(weaponTrialData);
			WeaponController.Instance.OnSelectedWeaponChange(weaponTrialData, WeaponObserver, WeaponScabbardObserver, -1, needMeshStreaming: true);
		}
	}

	public BattlePassWeaponView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
