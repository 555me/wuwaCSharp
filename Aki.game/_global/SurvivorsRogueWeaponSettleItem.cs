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

public class SurvivorsRogueWeaponSettleItem : GridProxyAbstract<ISurvivorsWeaponGridData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueWeaponSettleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueWeaponSettleItem survivorsRogueWeaponSettleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = survivorsRogueWeaponSettleItem.ScrollingNumberTool.InitCurve();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private GenericLayout<SurvivorsRogueWeaponEvolveItem, IWeaponEvolveData>? EvolveItemList;

	protected ISurvivorsWeaponGridData Data;

	private readonly ScrollingNumberTool ScrollingNumberTool = new ScrollingNumberTool();

	private bool AnimPlayState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(8, typeof(UUIText)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		EvolveItemList = new GenericLayout<SurvivorsRogueWeaponEvolveItem, IWeaponEvolveData>((UUILayoutBase)(object)GetHorizontalLayout(10), CreateEvolveItem);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
	}

	protected override void OnBeforeDestroy()
	{
		ScrollingNumberTool.Clear();
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	private SurvivorsRogueWeaponEvolveItem CreateEvolveItem()
	{
		return new SurvivorsRogueWeaponEvolveItem();
	}

	public override void Refresh(ISurvivorsWeaponGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (data.IsDisable)
		{
			SetStateDisable();
		}
		else if (data.IsLock)
		{
			SetStateLock();
		}
		else
		{
			SetStateNormal();
		}
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "Start" && eventName == "Got")
		{
			PlayAnim();
		}
	}

	public void PlayAnim()
	{
		if (!AnimPlayState)
		{
			AnimPlayState = true;
			if (Data != null && !Data.IsLock && !Data.IsDisable)
			{
				RefreshEvolveItemList();
				ScrollingNumberTool.StartScrolling();
			}
		}
	}

	private void SetStateDisable()
	{
		GetItem(0).SetUIActive(true);
		GetItem(1).SetUIActive(false);
		GetItem(3).SetUIActive(false);
	}

	private void SetStateLock()
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		GetItem(3).SetUIActive(false);
	}

	private void SetStateNormal()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		SurvivorsWeaponGainData weaponData = Data.WeaponData;
		if (weaponData == null)
		{
			return;
		}
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponData.ConfigId);
		if (survivorsWeapon.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(weaponData.Data.Level));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(5);
			SurvivorsWeapon value = survivorsWeapon.Value;
			instance.SetLocalTextNew(text, value.Name);
			ScrollingNumberTool.Init(0f, weaponData.Data.KillMonsterCount, (float x) =>
			{
				GetText(8).SetText(MathF.Round(x).ToString(), true);
			});
			value = survivorsWeapon.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(4));
		}
	}

	private void RefreshEvolveItemList()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsWeaponGainData weaponData = Data.WeaponData;
		if (weaponData == null)
		{
			return;
		}
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponData.ConfigId);
		if (!survivorsWeapon.HasValue)
		{
			return;
		}
		List<IWeaponEvolveData> list = new List<IWeaponEvolveData>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			SurvivorsWeapon value = survivorsWeapon.Value;
			if (num2 >= value.EvolveIdsLength)
			{
				break;
			}
			value = survivorsWeapon.Value;
			DicIntInt value2 = value.EvolveIds(num).Value;
			dictionary[value2.Value] = value2.Key;
			num++;
		}
		List<int> list2 = new List<int>();
		foreach (int value3 in dictionary.Values)
		{
			list2.Add(value3);
		}
		for (int i = 0; i < weaponData.Data.Evolves.Count; i++)
		{
			WeaponEvolveData item = new WeaponEvolveData
			{
				EvolveId = weaponData.Data.Evolves[i],
				IsUnlock = true,
				ShowLine = (i > 0)
			};
			list.Add(item);
		}
		foreach (int item3 in list2)
		{
			if (!weaponData.Data.Evolves.Contains(item3))
			{
				WeaponEvolveData item2 = new WeaponEvolveData
				{
					EvolveId = item3,
					IsUnlock = false,
					ShowLine = (list.Count != 0)
				};
				list.Add(item2);
			}
		}
		EvolveItemList.RefreshByData(list, null, playGridAnim: true);
	}
}
