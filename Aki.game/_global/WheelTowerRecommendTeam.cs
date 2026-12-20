using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRecommendTeam : GridProxyAbstract<NewTowerRecommendTeam>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRecommendTeam _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRecommendTeam wheelTowerRecommendTeam = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerRecommendTeam.RoleLayout = new GenericLayout<WheelTowerRecommendRoleGridItem, RoleDataWithBranch>((UUILayoutBase)(object)wheelTowerRecommendTeam.GetHorizontalLayout(2), () => new WheelTowerRecommendRoleGridItem());
					wheelTowerRecommendTeam.BuffItem = new WheelTowerBuffGridItem();
					UniTask val = wheelTowerRecommendTeam.BuffItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecommendTeam.GetItem(4)).GetOwner());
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

	private NewTowerRecommendTeam? Data;

	private GenericLayout<WheelTowerRecommendRoleGridItem, RoleDataWithBranch>? RoleLayout;

	private WheelTowerBuffGridItem? BuffItem;

	public Action<NewTowerRecommendTeam>? OnApplyBtnClick { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, (Action)(() =>
		{
			if (Data != null)
			{
				OnApplyBtnClick?.Invoke(Data);
			}
		}));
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

	public override void Refresh(NewTowerRecommendTeam data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{gridIndex + 1}", true);
		}
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		for (int i = 0; i < data.RoleIds.Count; i++)
		{
			int roleId = data.RoleIds[i];
			int skillBranchId = ((i < data.SkillBranchIds.Count) ? data.SkillBranchIds[i] : 0);
			list.Add(new RoleDataWithBranch(roleId, skillBranchId));
		}
		RoleLayout?.RefreshByData(list);
		if (data.BuffIds.Count > 0)
		{
			int num = data.BuffIds[0];
			BuffItem?.Refresh(num, isSelected: false, 0);
			bool uIActive = WheelTowerModel.Instance.IsSpecialBuff(num);
			UUISprite? sprite = GetSprite(7);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(uIActive);
			}
		}
		else
		{
			UUISprite? sprite2 = GetSprite(7);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
		double value = Math.Floor((double)data.UsageRate) / 100.0;
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{value:F2}%", true);
		}
		bool interactable = true;
		foreach (int roleId2 in data.RoleIds)
		{
			if (!RoleModel.Instance.IsHasRole(roleId2))
			{
				interactable = false;
				break;
			}
		}
		UUIInteractionGroup? interactionGroup = GetInteractionGroup(6);
		if (interactionGroup != null)
		{
			interactionGroup.SetInteractable(interactable);
		}
	}
}
