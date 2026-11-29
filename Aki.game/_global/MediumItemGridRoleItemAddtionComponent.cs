using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MediumItemGridRoleItemAddtionComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int Trial = 0;

		public const int CostAnchor = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MediumItemGridRoleItemAddtionComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MediumItemGridRoleItemAddtionComponent mediumItemGridRoleItemAddtionComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mediumItemGridRoleItemAddtionComponent.CostComponent = new MediumItemGridCostComponent();
					UniTask val = mediumItemGridRoleItemAddtionComponent.CostComponent.CreateByActorAsync(((UActorComponent)mediumItemGridRoleItemAddtionComponent.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private MediumItemGridCostComponent? CostComponent;

	private static FColor ZeroCostColor
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return FColor.FromHex("E2524C");
		}
	}

	protected override string GetResourceId()
	{
		return "PnlRoleItemAddtion";
	}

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is RoleItemAddtionData roleItemAddtionData))
		{
			SetActive(visibility: false);
			return;
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(roleItemAddtionData.IsTrial);
		}
		if (roleItemAddtionData.CostData != null)
		{
			CostComponent?.Refresh(BuildCostData(roleItemAddtionData.CostData));
		}
		else
		{
			CostComponent?.SetActive(visibility: false);
		}
		SetActive(visibility: true);
	}

	private static MediumItemGridCostComponentData BuildCostData(MediumItemGridCostComponentData data)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (data.Cost != 0)
		{
			return data;
		}
		return new MediumItemGridCostComponentData
		{
			Cost = data.Cost,
			Color = ZeroCostColor,
			Text = data.Text,
			BeforeCost = data.BeforeCost,
			BeforeColor = data.BeforeColor
		};
	}
}
