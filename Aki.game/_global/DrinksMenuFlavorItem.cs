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

public class DrinksMenuFlavorItem : GridProxyAbstract<int>
{
	private static class EDefine
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int Name = 2;

		public const int PanelTasteList = 3;

		public const int TasteItem1 = 4;

		public const int BtnReduce = 5;

		public const int TasteItem2 = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksMenuFlavorItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksMenuFlavorItem drinksMenuFlavorItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					drinksMenuFlavorItem.TasteItem1 = new DrinksMenuFlavorTasteItem();
					list.Add(drinksMenuFlavorItem.TasteItem1.CreateThenShowByActorAsync(((UActorComponent)drinksMenuFlavorItem.GetItem(4)).GetOwner()));
					drinksMenuFlavorItem.TasteItem2 = new DrinksMenuFlavorTasteItem();
					list.Add(drinksMenuFlavorItem.TasteItem2.CreateThenShowByActorAsync(((UActorComponent)drinksMenuFlavorItem.GetItem(6)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private const string TXT_FLAVOR_DRINKS = "{0}~{1}";

	private const string TXT_FLAVOR_BATCHING = "+{0}";

	protected DrinksMenuFlavorTasteItem TasteItem1;

	protected DrinksMenuFlavorTasteItem TasteItem2;

	public int Id;

	public Func<int, bool>? IsSelectOnCb;

	public Func<int, bool>? IsEnableCb;

	public Action<UUIExtendToggle, UUIButtonComponent, int, bool>? OnToggleStateChangeFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickedReduce)) };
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
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnPointDownCallBack.Bind((Action<EToggleState>)OnClickedToggle);
	}

	private void OnClickedReduce()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
	}

	private void OnClickedToggle(EToggleState _)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(0).GetToggleState() == 2)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Drinks_ConfirmBox_hit");
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (IsSelectOnCb != null && Id != 0)
		{
			SetSelected(IsSelectOnCb(Id));
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		Id = data;
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (curStep == EDrinksPlayStep.Batching)
		{
			if (IsEnableCb != null)
			{
				if (!IsEnableCb(data))
				{
					extendToggle.SetToggleState((EToggleState)2, false, false, false);
				}
				else if (IsSelectOnCb != null)
				{
					SetSelected(IsSelectOnCb(data));
				}
			}
			extendToggle.bLockStateOnSelect = false;
			List<ITasteInfo> list = new List<ITasteInfo>();
			Nullable batching = DrinksConfig.Instance.GetBatching(data);
			DrinksBatching value = batching.Value;
			foreach (KeyValuePair<int, int> item2 in value.Flavor())
			{
				TasteInfo tasteInfo = new TasteInfo();
				tasteInfo.Type = (EDrinksFlavorType)item2.Key;
				tasteInfo.Key = "+{0}";
				tasteInfo.Value = new string[1] { item2.Value.ToString() };
				TasteInfo item = tasteInfo;
				list.Add(item);
			}
			TasteItem1.Refresh((list.Count > 0) ? list[0] : null);
			TasteItem2.Refresh((list.Count > 1) ? list[1] : null);
			UUIText? text = GetText(2);
			if (text != null)
			{
				value = batching.Value;
				text.ShowTextNew(value.Name);
			}
			value = batching.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
		}
		else
		{
			if (IsSelectOnCb != null)
			{
				SetSelected(IsSelectOnCb(data));
			}
			((UUISelectableComponent)extendToggle).SetSelfInteractive(true);
			extendToggle.bLockStateOnSelect = true;
			Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(data);
			UUIText? text2 = GetText(2);
			DrinksDrinkBase value2;
			if (text2 != null)
			{
				value2 = drinkBase.Value;
				text2.ShowTextNew(value2.DrinkName);
			}
			value2 = drinkBase.Value;
			SetTextureByPath(value2.DrinkIcon, GetTexture(1));
			List<ITasteInfo> flavorRange = GetFlavorRange(data);
			TasteItem1.Refresh((flavorRange.Count > 0) ? flavorRange[0] : null);
			TasteItem2.Refresh((flavorRange.Count > 1) ? flavorRange[1] : null);
		}
	}

	private List<ITasteInfo> GetFlavorRange(int configId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(configId);
		DrinksModel instance = DrinksModel.Instance;
		DrinksDrinkBase value = drinkBase.Value;
		Dictionary<int, int[]> drinksFlavorRange = instance.GetDrinksFlavorRange(value.DrinkId);
		List<ITasteInfo> list = new List<ITasteInfo>();
		foreach (KeyValuePair<int, int[]> item2 in drinksFlavorRange)
		{
			int key = item2.Key;
			int[] value2 = item2.Value;
			int num = value2[0];
			int num2 = value2[1];
			TasteInfo tasteInfo = new TasteInfo();
			tasteInfo.Type = (EDrinksFlavorType)key;
			tasteInfo.Key = "{0}~{1}";
			tasteInfo.Value = new string[2]
			{
				num.ToString(),
				num2.ToString()
			};
			TasteInfo item = tasteInfo;
			list.Add(item);
		}
		return list;
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
		EDrinksPlayStep curStep = DrinksModel.Instance.GetCurStep();
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(bSelectOn && curStep == EDrinksPlayStep.Batching);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 1;
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
		if (OnToggleStateChangeFunction != null)
		{
			OnToggleStateChangeFunction(GetExtendToggle(0), GetButton(5), Id, flag);
		}
	}
}
