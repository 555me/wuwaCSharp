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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRoleItem : GridProxyAbstract<DangoBrawlRoleData>
{
	private enum EComponent
	{
		Toggle,
		SprRole,
		SprRecommend,
		NewItem,
		TexOccupationType,
		LockItem,
		SprLockRole,
		NormalItem,
		SprRoleShadow
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleSpriteTransition_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoleItem _003C_003E4__this;

		public DangoBrawlRole roleConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoleItem dangoBrawlRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = dangoBrawlRoleItem.GetUiExtendToggleSpriteTransition(1);
					UniTask[] array = new UniTask[3]
					{
						dangoBrawlRoleItem.SetExtendToggleSpriteTransitionByStateList(roleConfig.RoleIcon, uiExtendToggleSpriteTransition, new EToggleTransitionState[1]),
						default,
						default
					};
					string roleSelIcon = roleConfig.RoleSelIcon;
					EToggleTransitionState[] array2 = new EToggleTransitionState[3];
					RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._2848698AA4B3431E3DB06C343CA2CB0455F8AAF16C85CDD828C92DDF7DC134F8));
					array[1] = dangoBrawlRoleItem.SetExtendToggleSpriteTransitionByStateList(roleSelIcon, uiExtendToggleSpriteTransition, array2);
					array[2] = dangoBrawlRoleItem.SetExtendToggleSpriteTransitionByStateList(roleConfig.RoleHoldIcon, uiExtendToggleSpriteTransition, new EToggleTransitionState[2]
					{
						(EToggleTransitionState)1,
						(EToggleTransitionState)2
					});
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpriteTransition_003Ed__9>(ref val2, ref this);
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

	public Action<DangoBrawlRoleItem>? OnClickRole;

	public DangoBrawlRoleData? RoleData { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickTogItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
	}

	public override void Refresh(DangoBrawlRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		RoleData = data;
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(data.RoleId);
		if (roleConfigById.HasValue)
		{
			DangoBrawlConfig instance = DangoBrawlConfig.Instance;
			DangoBrawlRole value = roleConfigById.Value;
			Nullable occupationConfigById = instance.GetOccupationConfigById(value.OccupationId);
			bool valueOrDefault = data.IsShowShadow == true;
			bool isUnlocked = data.IsUnlocked;
			bool valueOrDefault2 = data.IsRecommend == true;
			bool flag = valueOrDefault && !isUnlocked;
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(valueOrDefault2);
			}
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(!isUnlocked);
			}
			UUISprite? sprite2 = GetSprite(8);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(flag);
			}
			SetNewVisible(data.IsNew == true);
			UniTaskExtensions.Forget(RefreshRoleSpriteTransition(roleConfigById.Value));
			value = roleConfigById.Value;
			SetSpriteByPath(value.RoleIcon, GetSprite(6), setSize: true);
			if (occupationConfigById.HasValue)
			{
				DangoBrawlOccupation value2 = occupationConfigById.Value;
				SetTextureByPath(value2.Icon, GetTexture(4));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpriteTransition_003Ed__9))]
	private UniTask RefreshRoleSpriteTransition(DangoBrawlRole roleConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpriteTransition_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleConfig = roleConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpriteTransition_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false, fireEvent);
	}

	private void SetToggleState(bool state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
		if (state)
		{
			PostRoleSelectAudio();
		}
	}

	private void PostRoleSelectAudio()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData != null)
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(RoleData.RoleId);
			object obj;
			if (!roleConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlRole valueOrDefault = roleConfigById.GetValueOrDefault();
				obj = valueOrDefault.AudioRoleSelect;
			}
			string text = (string)obj;
			if (!string.IsNullOrEmpty(text))
			{
				AudioSystem.Instance.PostEvent(text);
			}
		}
	}

	private bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			return (int)extendToggle.GetToggleState() != 1;
		}
		return true;
	}

	public void SetNewVisible(bool visible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void OnClickTogItem(EToggleState state)
	{
		if (RoleData != null)
		{
			OnClickRole?.Invoke(this);
		}
	}
}
