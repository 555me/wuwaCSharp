using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarYouNuoSlot : SpecialEnergyBarSlot
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitKeyItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarYouNuoSlot _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarYouNuoSlot specialEnergyBarYouNuoSlot = _003C_003E4__this;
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
						goto IL_017d;
					}
					val2 = ((SpecialEnergyBarBase)specialEnergyBarYouNuoSlot).InitKeyItem(keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__6>(ref val, ref this);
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
				if (!Info.Instance.IsInTouch())
				{
					specialEnergyBarYouNuoSlot.KeyItemList.Add(specialEnergyBarYouNuoSlot.KeyItem);
					List<UniTask> list = new List<UniTask>(specialEnergyBarYouNuoSlot.ConfigList.Count);
					List<SpecialEnergyBarInfo>.Enumerator enumerator = specialEnergyBarYouNuoSlot.ConfigList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SpecialEnergyBarInfo current = enumerator.Current;
							SpecialEnergyBarKeyItem specialEnergyBarKeyItem = new SpecialEnergyBarKeyItem();
							specialEnergyBarKeyItem.SetConfig(current);
							specialEnergyBarYouNuoSlot.KeyItemList.Add(specialEnergyBarKeyItem);
							specialEnergyBarYouNuoSlot.ExtraKeyItemList.Add(specialEnergyBarKeyItem);
							list.Add(specialEnergyBarKeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_017d;
				}
				goto end_IL_000e;
				IL_017d:
				val.GetResult();
				end_IL_000e:;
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

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private readonly List<SpecialEnergyBarKeyItem> KeyItemList = new List<SpecialEnergyBarKeyItem>();

	private readonly List<FColor> ColorList = new List<FColor>();

	private readonly List<FColor> PointColorList = new List<FColor>();

	private float FullEffectPercent = 1f;

	protected override void OnInitData()
	{
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(141001));
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(141002));
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__6))]
	protected override UniTask InitKeyItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		OverrideColor = true;
		base.OnStart();
		SpecialEnergyBarInfo specialEnergyBarInfo = ConfigList[1];
		if (!string.IsNullOrEmpty(specialEnergyBarInfo.EffectColor))
		{
			FColor val = FColor.FromHex(specialEnergyBarInfo.EffectColor);
			FLinearColor color = new FLinearColor(ref val);
			foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
			{
				slotItem.SetFullEffectColor(in color, IsMorph);
			}
		}
		AddColor(Config);
		AddColor(ConfigList[0]);
	}

	private void AddColor(SpecialEnergyBarInfo config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FColor item = FColor.FromHex(config.EffectColor);
		FColor item2 = FColor.FromHex(config.PointColor);
		ColorList.Add(item);
		PointColorList.Add(item2);
	}

	public void SetFullEffectPercent(float percent)
	{
		if (FullEffectPercent != percent)
		{
			FullEffectPercent = percent;
			RefreshBarPercent();
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool fullEffectEnable = curPercent >= FullEffectPercent;
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			float percent = curPercent * (float)SlotNum - (float)i;
			specialEnergyBarSlotItem.UpdatePercentWithFullEffectEnable(percent, fullEffectEnable, isStart);
		}
	}

	public void SetKeyItemEnable(int type, bool enable, bool isStart = false)
	{
		if (!Info.Instance.IsInTouch())
		{
			KeyItemList[type].RefreshKeyEnable(enable, isStart);
		}
	}

	public void SetKeyItemType(int type)
	{
		if (!Info.Instance.IsInTouch())
		{
			for (int i = 0; i < KeyItemList.Count; i++)
			{
				KeyItemList[i].SetUiActive(type == i);
			}
		}
	}

	public void SetBarColor(int type)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (type >= ColorList.Count)
		{
			return;
		}
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			slotItem.SetBarColor(ColorList[type]);
			slotItem.SetPointColor(PointColorList[type]);
		}
	}
}
