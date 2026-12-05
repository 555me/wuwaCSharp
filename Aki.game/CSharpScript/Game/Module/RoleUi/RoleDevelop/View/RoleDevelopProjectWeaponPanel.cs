using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectWeaponPanel : RoleDevelopProjectBasePanel
{
	private enum EComponentType
	{
		PlanWeaponDevelop,
		PlanWeaponRecommend
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectWeaponPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectWeaponPanel roleDevelopProjectWeaponPanel = _003C_003E4__this;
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
						goto IL_011d;
					}
					roleDevelopProjectWeaponPanel.WeaponDevItem = new RoleDevelopProjectWeaponDevItem();
					val2 = roleDevelopProjectWeaponPanel.WeaponDevItem.CreateByActorAsync(((UActorComponent)roleDevelopProjectWeaponPanel.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				roleDevelopProjectWeaponPanel.WeaponDevItem.SetClickSwitchCallback(roleDevelopProjectWeaponPanel.OnClickSwitchButton);
				roleDevelopProjectWeaponPanel.WeaponRecommendItem = new RoleDevelopProjectWeaponRecommendItem();
				val2 = roleDevelopProjectWeaponPanel.WeaponRecommendItem.CreateByActorAsync(((UActorComponent)roleDevelopProjectWeaponPanel.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_011d;
				IL_011d:
				val.GetResult();
				roleDevelopProjectWeaponPanel.WeaponRecommendItem.SetClickSwitchCallback(roleDevelopProjectWeaponPanel.OnClickSwitchButton);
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

	private ERoleDevelopWeaponType? CurSelectWeaponType;

	private RoleDevelopProjectWeaponDevItem WeaponDevItem;

	private RoleDevelopProjectWeaponRecommendItem WeaponRecommendItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnCommonItemCountAnyChange(int configId)
	{
		WeaponDevItem.OnCommonItemCountAnyChange(configId);
	}

	protected override void OnRefreshView(bool forceRefresh)
	{
		InitSelectWeaponType(forceRefresh);
		RefreshWeaponView();
	}

	private void InitSelectWeaponType(bool reset = false)
	{
		if (!CurSelectWeaponType.HasValue || reset)
		{
			WeaponInstance weaponInstance = Data.GetDevelopRoleData().GetWeaponInstance();
			if (weaponInstance != null && !WeaponModel.Instance.IsWeaponHighQuality(weaponInstance))
			{
				CurSelectWeaponType = ERoleDevelopWeaponType.Recommend;
			}
			else
			{
				CurSelectWeaponType = ERoleDevelopWeaponType.Develop;
			}
		}
	}

	private void RefreshWeaponView()
	{
		RoleDevelopData data = Data;
		WeaponDevItem.SetUiActive(CurSelectWeaponType == ERoleDevelopWeaponType.Develop);
		WeaponRecommendItem.SetUiActive(CurSelectWeaponType == ERoleDevelopWeaponType.Recommend);
		if (CurSelectWeaponType == ERoleDevelopWeaponType.Develop)
		{
			WeaponDevItem.RefreshByData(data);
		}
		else
		{
			WeaponRecommendItem.RefreshByData(data);
		}
	}

	private void OnClickSwitchButton()
	{
		CurSelectWeaponType = ((CurSelectWeaponType != ERoleDevelopWeaponType.Develop) ? ERoleDevelopWeaponType.Develop : ERoleDevelopWeaponType.Recommend);
		RefreshWeaponView();
	}
}
