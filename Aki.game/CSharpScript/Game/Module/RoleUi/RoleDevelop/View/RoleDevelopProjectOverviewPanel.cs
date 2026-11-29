using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewPanel : RoleDevelopProjectBasePanel
{
	private enum EComponentType
	{
		RoleInfoPanel,
		WeaponInfoPanel,
		SkillInfoPanel,
		PhantomInfoPanel,
		FormationInfoPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectOverviewPanel _003C_003E4__this;

		private RoleDevelopProjectOverviewRoleInfoPanel _003CroleInfoPanel_003E5__2;

		private RoleDevelopProjectOverviewWeaponInfoPanel _003CweaponInfoPanel_003E5__3;

		private RoleDevelopProjectOverviewSkillInfoPanel _003CskillInfoPanel_003E5__4;

		private RoleDevelopProjectOverviewPhantomInfoPanel _003CphantomInfoPanel_003E5__5;

		private RoleDevelopProjectOverviewFormationInfoPanel _003CformationInfoPanel_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectOverviewPanel roleDevelopProjectOverviewPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = roleDevelopProjectOverviewPanel.GetItem(0);
					_003CroleInfoPanel_003E5__2 = new RoleDevelopProjectOverviewRoleInfoPanel();
					val2 = _003CroleInfoPanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cd;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0263;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0263:
					val.GetResult();
					roleDevelopProjectOverviewPanel.InfoPanelMap.Add(ERoleDevelopOverviewInfoType.Phantom, _003CphantomInfoPanel_003E5__5);
					item2 = roleDevelopProjectOverviewPanel.GetItem(4);
					_003CformationInfoPanel_003E5__6 = new RoleDevelopProjectOverviewFormationInfoPanel();
					val2 = _003CformationInfoPanel_003E5__6.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					roleDevelopProjectOverviewPanel.InfoPanelMap.Add(ERoleDevelopOverviewInfoType.Role, _003CroleInfoPanel_003E5__2);
					item3 = roleDevelopProjectOverviewPanel.GetItem(1);
					_003CweaponInfoPanel_003E5__3 = new RoleDevelopProjectOverviewWeaponInfoPanel();
					val2 = _003CweaponInfoPanel_003E5__3.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0137;
					IL_01cd:
					val.GetResult();
					roleDevelopProjectOverviewPanel.InfoPanelMap.Add(ERoleDevelopOverviewInfoType.Skill, _003CskillInfoPanel_003E5__4);
					item4 = roleDevelopProjectOverviewPanel.GetItem(3);
					_003CphantomInfoPanel_003E5__5 = new RoleDevelopProjectOverviewPhantomInfoPanel();
					val2 = _003CphantomInfoPanel_003E5__5.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0263;
					IL_0137:
					val.GetResult();
					roleDevelopProjectOverviewPanel.InfoPanelMap.Add(ERoleDevelopOverviewInfoType.Weapon, _003CweaponInfoPanel_003E5__3);
					item5 = roleDevelopProjectOverviewPanel.GetItem(2);
					_003CskillInfoPanel_003E5__4 = new RoleDevelopProjectOverviewSkillInfoPanel();
					val2 = _003CskillInfoPanel_003E5__4.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01cd;
				}
				val.GetResult();
				roleDevelopProjectOverviewPanel.InfoPanelMap.Add(ERoleDevelopOverviewInfoType.Formation, _003CformationInfoPanel_003E5__6);
				if (roleDevelopProjectOverviewPanel.SwitchCategoryCallback != null)
				{
					Dictionary<ERoleDevelopOverviewInfoType, RoleDevelopProjectOverviewBaseInfoPanel>.ValueCollection.Enumerator enumerator = roleDevelopProjectOverviewPanel.InfoPanelMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetSwitchCategoryCallback(roleDevelopProjectOverviewPanel.SwitchCategoryCallback);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleInfoPanel_003E5__2 = null;
				_003CweaponInfoPanel_003E5__3 = null;
				_003CskillInfoPanel_003E5__4 = null;
				_003CphantomInfoPanel_003E5__5 = null;
				_003CformationInfoPanel_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleInfoPanel_003E5__2 = null;
			_003CweaponInfoPanel_003E5__3 = null;
			_003CskillInfoPanel_003E5__4 = null;
			_003CphantomInfoPanel_003E5__5 = null;
			_003CformationInfoPanel_003E5__6 = null;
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

	private Dictionary<ERoleDevelopOverviewInfoType, RoleDevelopProjectOverviewBaseInfoPanel> InfoPanelMap = new Dictionary<ERoleDevelopOverviewInfoType, RoleDevelopProjectOverviewBaseInfoPanel>();

	private Action<ERoleDevelopCategoryType>? SwitchCategoryCallback;

	public void SetSwitchCategoryCallback(Action<ERoleDevelopCategoryType> callback)
	{
		SwitchCategoryCallback = callback;
		foreach (RoleDevelopProjectOverviewBaseInfoPanel value in InfoPanelMap.Values)
		{
			value.SetSwitchCategoryCallback(callback);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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

	protected override void OnRefreshView(bool forceRefresh)
	{
		foreach (RoleDevelopProjectOverviewBaseInfoPanel value in InfoPanelMap.Values)
		{
			value.RefreshPanel(Data, forceRefresh);
		}
	}
}
