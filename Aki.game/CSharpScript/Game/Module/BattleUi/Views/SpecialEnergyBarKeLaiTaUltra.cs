using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class SpecialEnergyBarKeLaiTaUltra : SpecialEnergyBarBase
{
	private enum EChildType
	{
		KeyContainerItem,
		TexBgItem1,
		TexBgItem2,
		TexBgItem3,
		TexBgItem4,
		TexItem1,
		TexItem2,
		TexItem3,
		TexItem4,
		LightItem1,
		LightItem2,
		AniCharge1,
		AniCharge2,
		AniCharge3,
		AniCharge4,
		AniEnd,
		BarItem,
		AnimReset
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKeLaiTaUltra _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarKeLaiTaUltra specialEnergyBarKeLaiTaUltra = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarKeLaiTaUltra.LoadEffects(),
						specialEnergyBarKeLaiTaUltra.InitKeyItem(specialEnergyBarKeLaiTaUltra.GetItem(0))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private const int NUM = 4;

	[StaticVariableRuleIgnore]
	private static readonly int NumTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1KamolaMd10011.被动.大招普攻记层"];

	private int CurNum;

	private readonly List<UUIItem> TexBgItemList = new List<UUIItem>();

	private readonly List<UUIItem> TexItemList = new List<UUIItem>();

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayEndAnim;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < 4; i++)
		{
			TexBgItemList.Add(GetItem(1 + i));
			TexItemList.Add(GetItem(5 + i));
			InitTweenAnim(11 + i);
		}
		InitTweenAnim(15);
		RefreshNum(-1, isStart: true);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagCountChanged(NumTagId, OnNumTagCountChange);
	}

	protected override void OnBeforeDestroy()
	{
		SetPlayEndAnim(isPlay: false);
		base.OnBeforeDestroy();
	}

	private void OnNumTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshNum(count);
	}

	private void RefreshNum(int num = -1, bool isStart = false)
	{
		int num2 = num;
		if (num2 < 0)
		{
			num2 = TagComponent?.GetTagCount(NumTagId) ?? 0;
		}
		num2 = 4 - num2;
		if (!((num2 != CurNum) | isStart))
		{
			return;
		}
		bool enable = num2 >= 4;
		if (isStart)
		{
			for (int i = 0; i < 4; i++)
			{
				bool flag = i < num2;
				TexBgItemList[i].SetUIActive(!flag);
				TexItemList[i].SetUIActive(flag);
			}
		}
		else if (num2 < CurNum)
		{
			for (int j = 0; j < 4; j++)
			{
				StopTweenAnim(11 + j);
			}
			for (int k = 0; k < 4; k++)
			{
				bool flag2 = k < num2;
				TexBgItemList[k].SetUIActive(!flag2);
				TexItemList[k].SetUIActive(flag2);
			}
		}
		else
		{
			for (int l = CurNum; l < num2; l++)
			{
				TexItemList[l].SetUIActive(true);
				PlayTweenAnim(11 + l);
			}
		}
		CurNum = num2;
		KeyItem?.RefreshKeyEnable(enable, isStart);
	}

	protected override bool GetKeyEnable()
	{
		return CurNum >= 4;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			SetPlayEndAnim(Buff.GetRemainDuration() < Config.ExtraFloatParams[0]);
		}
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? config = Config;
		if (config != null)
		{
			_ = config.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(Config.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	private void SetPlayEndAnim(bool isPlay)
	{
		if (isPlay == IsPlayEndAnim)
		{
			return;
		}
		IsPlayEndAnim = isPlay;
		if (isPlay)
		{
			PlayTweenAnim(15);
			return;
		}
		StopTweenAnim(15);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}
}
