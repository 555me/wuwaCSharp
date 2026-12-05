using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideEnhanceTabView : RoverlikeOutsideTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDetailCardAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeOutsideEnhanceTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeOutsideEnhanceTabView roverlikeOutsideEnhanceTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeOutsideEnhanceTabView.DetailCard = new RoverlikeReinforcementCardItem();
					UniTask val = roverlikeOutsideEnhanceTabView.DetailCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeOutsideEnhanceTabView.GetSlotItem(EOutsideSlot.ItemReinforceDetail)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDetailCardAsync_003Ed__3>(ref val2, ref this);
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

	private RoverlikeReinforcementCardItem? DetailCard;

	protected override IReadOnlyList<(EOutsideSlot Slot, Type Type)> Layout => RoverlikeOutsideLayout.Compact;

	[AsyncStateMachine(typeof(_003CCreateDetailCardAsync_003Ed__3))]
	protected override UniTask CreateDetailCardAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDetailCardAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDetailCardAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UUIItem? GetDetailItemComponent()
	{
		return GetSlotItem(EOutsideSlot.ItemReinforceDetail);
	}

	protected override void RefreshDetailCard(RoverlikeGainEntry entry)
	{
		RoverlikeReinforcementItemData data = new RoverlikeReinforcementItemData
		{
			ConfigId = entry.ConfigId,
			AllowToggleInteract = false
		};
		DetailCard?.Refresh(data, isSelected: false, 0);
	}

	protected override int BuildScrollDataList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoverRogueRoleEnhance> roleEnhanceConfigList = RoverlikeConfig.Instance.GetRoleEnhanceConfigList();
		IReadOnlyList<RoverRogueRoleType> roleTypeConfigList = RoverlikeConfig.Instance.GetRoleTypeConfigList();
		int num = -1;
		foreach (RoverRogueRoleType item in roleTypeConfigList)
		{
			RoverRogueRoleType roleTypeCfg = item;
			List<RoverRogueRoleEnhance> list = NoLinq.WhereToList<RoverRogueRoleEnhance>((IEnumerable<RoverRogueRoleEnhance>)roleEnhanceConfigList, (Func<RoverRogueRoleEnhance, bool>)((RoverRogueRoleEnhance enhance) => NoLinq.Contains<int>(enhance.GetRoleTypeBytes(), roleTypeCfg.Id)));
			if (list.Count == 0)
			{
				continue;
			}
			PushTitleIconWithText(roleTypeCfg.ElementIcon, roleTypeCfg.Element);
			foreach (RoverRogueRoleEnhance item2 in list)
			{
				RoverRogueRoleEnhance current = item2;
				RoverlikeGainEntry entry = RoverlikeGainEntry.Create((RoverRogueGainDataType)2, current.Id);
				int num2 = PushGrid(entry);
				if (num < 0)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	protected override bool IsEntryLocked(RoverlikeGainEntry entry)
	{
		return false;
	}
}
