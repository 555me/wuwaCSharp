using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterWaveItem : GridProxyAbstract<TrapDefenseMonsterWaveData>, IDynamicScrollItem<TrapDefenseMonsterWaveData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMonsterWaveItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMonsterWaveItem trapDefenseMonsterWaveItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = trapDefenseMonsterWaveItem.CreateByActorAsync(((UActorComponent)actor).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__18>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMonsterWaveItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMonsterWaveItem trapDefenseMonsterWaveItem = _003C_003E4__this;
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
						goto IL_012a;
					}
					val2 = ((UiPanelBase)trapDefenseMonsterWaveItem).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				UUILayoutBase layoutBase = trapDefenseMonsterWaveItem.GetLayoutBase(7);
				UUIItem? item = trapDefenseMonsterWaveItem.GetItem(8);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				trapDefenseMonsterWaveItem.LayoutMonster = new GenericLayout<TrapDefenseMonsterItem, TrapDefenseMonsterData>(layoutBase, trapDefenseMonsterWaveItem.CreateItemMonster, gridActor);
				UUIItem item2 = trapDefenseMonsterWaveItem.GetItem(9);
				trapDefenseMonsterWaveItem.EndlessItem = new TrapDefenseMonsterEndlessWaveItem();
				val2 = trapDefenseMonsterWaveItem.EndlessItem.Init(item2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_012a;
				IL_012a:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMonsterWaveItem _003C_003E4__this;

		public TrapDefenseMonsterWaveData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMonsterWaveItem trapDefenseMonsterWaveItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					trapDefenseMonsterWaveItem.ItemData = data;
					bool flag = data.IsInTheCurrentWave();
					bool flag2 = data.IsFinish();
					UUIArtText artText = trapDefenseMonsterWaveItem.GetArtText(2);
					UUIText text = trapDefenseMonsterWaveItem.GetText(3);
					if (artText != null)
					{
						artText.SetText(data.GetWaveFormat());
					}
					if (artText != null)
					{
						bool flag3 = flag;
						Nullable val = ((UUIItem)artText).changeColor;
						((UUIItem)artText).SetChangeColor(flag3, ref val);
					}
					if (text != null)
					{
						bool flag4 = flag;
						Nullable val = ((UUIItem)text).changeColor;
						((UUIItem)text).SetChangeColor(flag4, ref val);
					}
					UUIItem? item = trapDefenseMonsterWaveItem.GetItem(10);
					if (item != null)
					{
						item.SetAlpha(flag2 ? 0.5f : 1f);
					}
					UUIItem? item2 = trapDefenseMonsterWaveItem.GetItem(4);
					if (item2 != null)
					{
						item2.SetUIActive(flag2);
					}
					UUIItem? item3 = trapDefenseMonsterWaveItem.GetItem(0);
					if (item3 != null)
					{
						item3.SetUIActive(!flag);
					}
					UUIItem? item4 = trapDefenseMonsterWaveItem.GetItem(1);
					if (item4 != null)
					{
						item4.SetUIActive(flag);
					}
					string enhanceTipsInfoKey = data.GetEnhanceTipsInfoKey();
					bool flag5 = !string.IsNullOrEmpty(enhanceTipsInfoKey);
					UUIItem? item5 = trapDefenseMonsterWaveItem.GetItem(5);
					if (item5 != null)
					{
						item5.SetUIActive(flag5);
					}
					if (flag5)
					{
						UUIText? text2 = trapDefenseMonsterWaveItem.GetText(6);
						if (text2 != null)
						{
							text2.ShowTextNew(enhanceTipsInfoKey);
						}
					}
					trapDefenseMonsterWaveItem.EndlessItem.SetActive(data.IsEndlessStart);
					if (data.IsEndlessStart)
					{
						trapDefenseMonsterWaveItem.EndlessItem.UpdateDescKey(data.EndlessWaveDesc ?? data.Wave.ToString());
					}
					trapDefenseMonsterWaveItem.LastSelectMonsterIndex = trapDefenseMonsterWaveItem.LayoutMonster.GetSelectedGridIndex();
					UniTask val2 = trapDefenseMonsterWaveItem.LayoutMonster.RefreshByDataAsync(data.GetMonsterDataList(), playGridAnim: true);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	public TrapDefenseMonsterWaveData ItemData;

	public Action<TrapDefenseMonsterWaveData> ClickCallBack;

	public Action<TrapDefenseMonsterData, TrapDefenseMonsterWaveData> OnSelectMonsterCallBack;

	public GenericLayout<TrapDefenseMonsterItem, TrapDefenseMonsterData> LayoutMonster;

	public TrapDefenseMonsterEndlessWaveItem EndlessItem;

	public int LastSelectMonsterIndex = -1;

	public bool IsFireForBuffClick;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUILayoutBase));
		ComponentRegisterInfos = list;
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

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__9))]
	public override UniTask RefreshAsync(TrapDefenseMonsterWaveData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public TrapDefenseMonsterItem CreateItemMonster()
	{
		return new TrapDefenseMonsterItem(isWave: true)
		{
			OnSelectMonsterItemCallback = OnSelectMonsterItem,
			OnShowNumCallback = GetMonsterInTheWaveShowNum
		};
	}

	public override void OnSelected(bool isSelected)
	{
		if (!IsFireForBuffClick)
		{
			LayoutMonster.SelectGridProxy(Math.Max(LastSelectMonsterIndex, 0));
		}
	}

	public override void OnDeselected(bool isSelected)
	{
		LayoutMonster.DeselectCurrentGridProxy();
	}

	private void OnSelectMonsterItem(TrapDefenseMonsterData data)
	{
		IsFireForBuffClick = true;
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		OnSelectMonsterCallBack?.Invoke(data, ItemData);
		IsFireForBuffClick = false;
	}

	public string GetMonsterInTheWaveShowNum(TrapDefenseMonsterData data)
	{
		int monsterNum = ItemData.GetMonsterNum(data);
		if (monsterNum > 1)
		{
			string multiText = TextConfig.Instance.GetMultiText(ETrapDefenseTextKey.XValueShow.ToString(), monsterNum.ToString());
			if (string.IsNullOrEmpty(multiText))
			{
				return monsterNum.ToString();
			}
			return multiText;
		}
		return "";
	}

	public AUIBaseActor GetUsingItem(TrapDefenseMonsterWaveData data)
	{
		UUIItem? item = GetItem(10);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		return (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
	}

	public void Update(TrapDefenseMonsterWaveData data, int index)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData == data)
		{
			UpdateSelectState();
			return;
		}
		ItemData = data;
		bool flag = data.IsInTheCurrentWave();
		bool flag2 = data.IsFinish();
		UUIArtText artText = GetArtText(2);
		UUIText text = GetText(3);
		if (artText != null)
		{
			artText.SetText(data.GetWaveFormat());
		}
		if (artText != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)artText).changeColor;
			((UUIItem)artText).SetChangeColor(flag3, ref val);
		}
		if (text != null)
		{
			bool flag4 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag4, ref val);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetAlpha(flag2 ? 0.5f : 1f);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIItem? item3 = GetItem(0);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		string enhanceTipsInfoKey = data.GetEnhanceTipsInfoKey();
		bool flag5 = !string.IsNullOrEmpty(enhanceTipsInfoKey);
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(flag5);
		}
		if (flag5)
		{
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.ShowTextNew(enhanceTipsInfoKey);
			}
		}
		EndlessItem.SetActive(data.IsEndlessStart);
		if (data.IsEndlessStart)
		{
			EndlessItem.UpdateDescKey(data.EndlessWaveDesc ?? data.Wave.ToString());
		}
		List<TrapDefenseMonsterData> monsterDataList = data.GetMonsterDataList();
		LayoutMonster.RefreshByData(monsterDataList, UpdateSelectState, playGridAnim: true);
	}

	public void UpdateSelectState()
	{
		LayoutMonster?.GetLayoutItemList().ForEach((TrapDefenseMonsterItem item) =>
		{
			item.CheckWaveUpdate(ItemData);
		});
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__18))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
	}
}
