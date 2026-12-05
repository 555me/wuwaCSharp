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

public class FightPhotoTabItem : GridProxyAbstract<EFightPhotoTab>
{
	private enum EComponents
	{
		TogRoot,
		ToggleSpriteTransitionIcon,
		ItemRecommend
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoTabItem _003C_003E4__this;

		public EFightPhotoTab data;

		private Nullable _003Cconfig_003E5__2;

		private UUIExtendToggleSpriteTransition _003Cicon_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoTabItem fightPhotoTabItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				FightPhotoTab value;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014d;
					}
					fightPhotoTabItem.CurrentTab = data;
					_003Cconfig_003E5__2 = PhotographConfig.Instance.GetFightPhotoTabConfigById((int)data);
					_003Cicon_003E5__3 = fightPhotoTabItem.GetUiExtendToggleSpriteTransition(1);
					if (!_003Cconfig_003E5__2.HasValue)
					{
						goto IL_0154;
					}
					value = _003Cconfig_003E5__2.Value;
					val2 = fightPhotoTabItem.SetExtendToggleSpriteTransitionByStateList(value.Icon, _003Cicon_003E5__3, CheckedStates);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val, ref this);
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
				value = _003Cconfig_003E5__2.Value;
				val2 = fightPhotoTabItem.SetExtendToggleSpriteTransitionByStateList(value.UnselectedIcon, _003Cicon_003E5__3, UncheckedStates);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_014d;
				IL_0154:
				UUIItem? item = fightPhotoTabItem.GetItem(2);
				if (item != null)
				{
					item.SetUIActive(fightPhotoTabItem.IsRecommend(data));
				}
				goto end_IL_000e;
				IL_014d:
				val.GetResult();
				goto IL_0154;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003Cicon_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
			_003Cicon_003E5__3 = null;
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

	private EFightPhotoTab CurrentTab = EFightPhotoTab.Mission;

	public Action<EFightPhotoTab> OnToggleClick = (EFightPhotoTab tab) =>
	{
	};

	[StaticVariableRuleIgnore]
	private static readonly EToggleTransitionState[] CheckedStates;

	[StaticVariableRuleIgnore]
	private static readonly EToggleTransitionState[] UncheckedStates;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggleSpriteTransition)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public override UniTask RefreshAsync(EFightPhotoTab data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsRecommend(EFightPhotoTab tab)
	{
		ICameraConditionRecommend cameraConditionRecommend = FightPhotoModel.Instance.GetCameraConditionRecommend();
		return tab switch
		{
			EFightPhotoTab.Filter => cameraConditionRecommend.FilterIds.Count > 0, 
			EFightPhotoTab.Frame => cameraConditionRecommend.FrameIds.Count > 0, 
			_ => false, 
		};
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		OnToggleClick(CurrentTab);
	}

	public override object GetKey(EFightPhotoTab data, int displayIndex)
	{
		return data;
	}

	static FightPhotoTabItem()
	{
		EToggleTransitionState[] array = new EToggleTransitionState[3];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
		CheckedStates = array;
		UncheckedStates = new EToggleTransitionState[3]
		{
			default,
			(EToggleTransitionState)1,
			(EToggleTransitionState)2
		};
	}
}
