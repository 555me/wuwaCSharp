using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootTipsView : UiViewBase
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int StarLayoutBefore = 1;

		public const int StarLayoutAfter = 2;

		public const int StarTemplate = 3;

		public const int IconContainer = 4;

		public const int BtnSelf = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeLootTipsView _003C_003E4__this;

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
			RoverlikeLootTipsView roverlikeLootTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeLootTipsView.IconItem = new RoverlikeLootTipsIconItem();
					UniTask val = roverlikeLootTipsView.IconItem.CreateThenShowByActorAsync(((UActorComponent)roverlikeLootTipsView.GetItem(4)).GetOwner());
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

	private GenericLayout<RoverlikeLootTipsStarItem, bool>? BeforeStarLayout;

	private GenericLayout<RoverlikeLootTipsStarItem, bool>? AfterStarLayout;

	private RoverlikeLootTipsIconItem? IconItem;

	public RoverlikeLootTipsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnBtnSelfClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		BeforeStarLayout = new GenericLayout<RoverlikeLootTipsStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateStarItem, gridActor);
		AfterStarLayout = new GenericLayout<RoverlikeLootTipsStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateStarItem, gridActor);
	}

	protected override void OnBeforeShow()
	{
		if (OpenParam is RoverlikeLootGainEntry entry)
		{
			RefreshTips(entry);
		}
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}

	private void OnBtnSelfClick()
	{
		RoverlikeController.Instance.OpenGameInfoView(EUiTabViewName.RoverlikeDetailRoleTabView);
	}

	private void RefreshTips(RoverlikeLootGainEntry entry)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Nullable lootConfig = RoverlikeConfig.Instance.GetLootConfig(entry.ConfigId);
		if (lootConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			RoverRogueLoot value = lootConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			RoverlikeLootTipsIconItem? iconItem = IconItem;
			if (iconItem != null)
			{
				value = lootConfig.Value;
				iconItem.Refresh(value.Icon);
			}
			GenericLayout<RoverlikeLootTipsStarItem, bool>? beforeStarLayout = BeforeStarLayout;
			if (beforeStarLayout != null)
			{
				int level = entry.LootLv - 1;
				value = lootConfig.Value;
				beforeStarLayout.RefreshByData(BuildStars(level, value.MaxLevel));
			}
			GenericLayout<RoverlikeLootTipsStarItem, bool>? afterStarLayout = AfterStarLayout;
			if (afterStarLayout != null)
			{
				int lootLv = entry.LootLv;
				value = lootConfig.Value;
				afterStarLayout.RefreshByData(BuildStars(lootLv, value.MaxLevel));
			}
		}
	}

	private List<bool> BuildStars(int level, int maxLevel)
	{
		int num = Math.Max(0, level);
		List<bool> list = new List<bool>();
		for (int i = 0; i < maxLevel; i++)
		{
			list.Add(i < num);
		}
		return list;
	}

	private RoverlikeLootTipsStarItem CreateStarItem()
	{
		return new RoverlikeLootTipsStarItem();
	}
}
