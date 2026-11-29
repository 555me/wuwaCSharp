using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeRoleToggleItem : GridProxyAbstract<MatchThreeRoleToggleData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleHeadIcon_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeRole roleConfig;

		public MatchThreeRoleToggleItem _003C_003E4__this;

		private UUIExtendToggleTextureTransition _003Ctransition_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeRoleToggleItem matchThreeRoleToggleItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0151;
				}
				UniTask val2;
				if (!string.IsNullOrEmpty(roleConfig.RoleIcon) && !string.IsNullOrEmpty(roleConfig.RoleSelIcon))
				{
					_003Ctransition_003E5__2 = matchThreeRoleToggleItem.GetUiExtendToggleTextureTransition(1);
					if (_003Ctransition_003E5__2 != null)
					{
						val2 = matchThreeRoleToggleItem.SetExtendToggleTextureTransitionGroupByPath(roleConfig.RoleIcon, _003Ctransition_003E5__2, new EToggleTransitionState[3]
						{
							default,
							(EToggleTransitionState)1,
							(EToggleTransitionState)2
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleHeadIcon_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00d4;
					}
				}
				goto end_IL_000e;
				IL_0151:
				val.GetResult();
				goto end_IL_000e;
				IL_00d4:
				val.GetResult();
				string roleSelIcon = roleConfig.RoleSelIcon;
				UUIExtendToggleTextureTransition uiExtendToggleTextureTransition = _003Ctransition_003E5__2;
				EToggleTransitionState[] array = new EToggleTransitionState[3];
				RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
				val2 = matchThreeRoleToggleItem.SetExtendToggleTextureTransitionGroupByPath(roleSelIcon, uiExtendToggleTextureTransition, array);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleHeadIcon_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0151;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctransition_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctransition_003E5__2 = null;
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

	private MatchThreeRoleToggleData? RoleData;

	private Action<int, int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggleTextureTransition));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(MatchThreeRoleToggleData data, bool isSelected, int gridIndex)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		RoleData = data;
		RefreshLockState(data.IsUnlocked);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.ShowRedDot && data.IsUnlocked);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		Nullable roleConfig = ActivityMatchThreeConfig.Instance.GetRoleConfig(data.RoleId);
		if (roleConfig.HasValue)
		{
			UniTaskExtensions.Forget(RefreshRoleHeadIcon(roleConfig.Value));
		}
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

	private void RefreshLockState(bool isUnlocked)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!isUnlocked);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = isUnlocked;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleHeadIcon_003Ed__8))]
	private UniTask RefreshRoleHeadIcon(MatchThreeRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleHeadIcon_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleHeadIcon_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickToggle(EToggleState state)
	{
		if (RoleData != null)
		{
			ClickCallback?.Invoke(RoleData.RoleId, GridIndex);
		}
	}
}
