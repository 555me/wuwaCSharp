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

public class CalabashCollectGridItem : GridProxyAbstract<CalabashDevelopRewardData>
{
	private enum EComponent
	{
		Toggle,
		MonsterItem,
		NameText,
		NewItem,
		StarLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashCollectGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashCollectGridItem CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIExtendToggle? extendToggle = CS_0024_003C_003E8__locals11.GetExtendToggle(0);
					if (extendToggle != null)
					{
						extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CS_0024_003C_003E8__locals11.CanToggleChange == null || CS_0024_003C_003E8__locals11.CanToggleChange(CS_0024_003C_003E8__locals11.GridIndex)));
					}
					CS_0024_003C_003E8__locals11.MonsterItem = new VisionDetailMonsterItem();
					UniTask val = CS_0024_003C_003E8__locals11.MonsterItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(1)).GetOwner());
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
				CS_0024_003C_003E8__locals11.MonsterItem.SetToggleInteractive(state: false);
				CS_0024_003C_003E8__locals11.StarLayout = new GenericLayout<CalabashCollectStarItem, bool>((UUILayoutBase)(object)CS_0024_003C_003E8__locals11.GetHorizontalLayout(4), CS_0024_003C_003E8__locals11.CreateStarItem);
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

	private CalabashDevelopRewardData? Data;

	private VisionDetailMonsterItem? MonsterItem;

	private GenericLayout<CalabashCollectStarItem, bool>? StarLayout;

	private bool NewState;

	public Func<int, bool>? CanToggleChange;

	public Action<int>? OnToggleClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIHorizontalLayout))
		};
		Action<EToggleState> item = (EToggleState toggleState) =>
		{
			OnToggleClick?.Invoke(GridIndex);
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, item) };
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

	private CalabashCollectStarItem CreateStarItem()
	{
		return new CalabashCollectStarItem();
	}

	public override void Refresh(CalabashDevelopRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		CalabashDevelopReward val = data.DevelopRewardData;
		int monsterId = val.MonsterId;
		ICalabashDevelopRewardInfoData[]? calabashDevelopRewardInfoData = CalabashModel.Instance.GetCalabashDevelopRewardInfoData(monsterId);
		List<bool> list = new List<bool>();
		int num = 0;
		ICalabashDevelopRewardInfoData[] array = calabashDevelopRewardInfoData;
		for (int i = 0; i < array.Length; i++)
		{
			bool isUnlock = array[i].IsUnlock;
			list.Add(isUnlock);
			if (isUnlock)
			{
				num++;
			}
		}
		if (data.UnlockData)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.SkillName);
		}
		else
		{
			val = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId).Value;
			string monsterNumber = val.MonsterNumber;
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(monsterNumber + "???", true);
			}
		}
		VisionDetailMonsterItem? monsterItem = MonsterItem;
		val = data.DevelopRewardData;
		monsterItem.Refresh(new VisionDetailMonsterItemData(val.MonsterId, num), isSelected: false, 0);
		StarLayout?.RefreshByData(list);
		EToggleState val2 = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val2, false, false, false);
		}
		if (isSelected)
		{
			CalabashModel.Instance?.RecordMonsterId(monsterId);
		}
		RefreshNewItem();
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		CalabashDevelopReward developRewardData = Data.DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		if (NewState)
		{
			CalabashModel.Instance?.RecordMonsterId(monsterId);
			RefreshNewItem();
		}
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void RefreshNewItem()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int newState;
		if (Data.UnlockData)
		{
			CalabashModel instance = CalabashModel.Instance;
			CalabashDevelopReward developRewardData = Data.DevelopRewardData;
			newState = ((!instance.CheckMonsterIdInRecord(developRewardData.MonsterId)) ? 1 : 0);
		}
		else
		{
			newState = 0;
		}
		NewState = (byte)newState != 0;
		GetItem(3).SetUIActive(NewState);
	}
}
