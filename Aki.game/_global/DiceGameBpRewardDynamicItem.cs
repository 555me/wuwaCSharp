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

internal sealed class DiceGameBpRewardDynamicItem : IDynamicScrollItem<DiceGameBpRewardData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardDynamicItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardDynamicItem diceGameBpRewardDynamicItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBpRewardDynamicItem.Root = actor;
					TArray<UUIItem> attachUIChildren = actor.GetAttachUIChildren();
					diceGameBpRewardDynamicItem.NormalActor = GetTemplateActor(attachUIChildren, 0);
					diceGameBpRewardDynamicItem.GrandActor = GetTemplateActor(attachUIChildren, 1) ?? diceGameBpRewardDynamicItem.NormalActor;
					List<UniTask> list = new List<UniTask>();
					if (diceGameBpRewardDynamicItem.NormalActor != null)
					{
						diceGameBpRewardDynamicItem.NormalItem = new DiceGameBpRewardTemplateItem(isLarge: false)
						{
							SkipDestroyActor = diceGameBpRewardDynamicItem.SkipDestroy
						};
						list.Add(diceGameBpRewardDynamicItem.NormalItem.CreateByActorAsync((AActor)(object)diceGameBpRewardDynamicItem.NormalActor, null, usePool: true));
					}
					if (diceGameBpRewardDynamicItem.GrandActor != null)
					{
						diceGameBpRewardDynamicItem.GrandItem = new DiceGameBpRewardTemplateItem(isLarge: true)
						{
							SkipDestroyActor = diceGameBpRewardDynamicItem.SkipDestroy
						};
						list.Add(diceGameBpRewardDynamicItem.GrandItem.CreateByActorAsync((AActor)(object)diceGameBpRewardDynamicItem.GrandActor, null, usePool: true));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__9>(ref val2, ref this);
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

	private const int GrandTemplateRewardCount = 2;

	private UUIItem? Root;

	private AUIBaseActor? NormalActor;

	private AUIBaseActor? GrandActor;

	private DiceGameBpRewardTemplateItem? NormalItem;

	private DiceGameBpRewardTemplateItem? GrandItem;

	private bool SkipDestroy;

	public bool SkipDestroyActor
	{
		set
		{
			SkipDestroy = value;
			if (NormalItem != null)
			{
				NormalItem.SkipDestroyActor = value;
			}
			if (GrandItem != null)
			{
				GrandItem.SkipDestroyActor = value;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__9))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor? GetUsingItem(DiceGameBpRewardData data)
	{
		AUIBaseActor? val;
		if (!ShouldUseGrandTemplate(data))
		{
			val = NormalActor;
			if (val == null)
			{
				return GrandActor;
			}
		}
		else
		{
			val = GrandActor ?? NormalActor;
		}
		return val;
	}

	public void Update(DiceGameBpRewardData data, int index)
	{
		bool flag = ShouldUseGrandTemplate(data);
		NormalItem?.SetUiActive(!flag);
		GrandItem?.SetUiActive(flag);
		(flag ? (GrandItem ?? NormalItem) : (NormalItem ?? GrandItem))?.Refresh(data);
	}

	internal static bool ShouldUseGrandTemplate(DiceGameBpRewardData data)
	{
		if (!HasMultipleRewards(data.Config.PaidDropId))
		{
			return HasMultipleRewards(data.Config.LimitDropId);
		}
		return true;
	}

	private static bool HasMultipleRewards(int dropId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (dropId > 0)
		{
			Nullable config = ConfigDropPackageById.GetConfig(dropId, true);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				DropPackage valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.DropPreviewLength;
			}
			return num >= 2;
		}
		return false;
	}

	public void ClearItem()
	{
		NormalItem?.Destroy();
		GrandItem?.Destroy();
		NormalItem = null;
		GrandItem = null;
	}

	public void SetUiActive(bool visibility)
	{
		UUIItem? root = Root;
		if (root != null)
		{
			root.SetUIActive(visibility);
		}
	}

	private static AUIBaseActor? GetTemplateActor(TArray<UUIItem> children, int index)
	{
		if (index >= children.Num())
		{
			return null;
		}
		UUIItem val = children.Get(index);
		AActor obj = ((val != null) ? ((UActorComponent)val).GetOwner() : null);
		return (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
	}
}
