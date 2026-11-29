using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonItemDropGrid : GridProxyAbstract<TItem>
{
	private enum EChildType
	{
		ItemButton,
		ItemGridItem,
		QualityEffect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncRefreshByItemInfo_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonItemDropGrid _003C_003E4__this;

		public int? uniqueId;

		public int configId;

		public int count;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonItemDropGrid commonItemDropGrid = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				}
				commonItemDropGrid.UniqueId = uniqueId.GetValueOrDefault();
				commonItemDropGrid.ConfigId = configId;
				commonItemDropGrid.Count = count;
				commonItemDropGrid.ItemConfig = InventoryConfig.Instance.GetItemConfigData(commonItemDropGrid.ConfigId);
				if (commonItemDropGrid.ItemConfig != null)
				{
					CustomPromise<bool> promise = new CustomPromise<bool>();
					PropSmallItemGrid parameters = new PropSmallItemGrid
					{
						Data = new object[2] { configId, uniqueId },
						ItemConfigId = commonItemDropGrid.ConfigId,
						BottomText = ((count > 0) ? $"{count}" : "")
					};
					commonItemDropGrid.ItemGrid.Apply(parameters);
					commonItemDropGrid.SetQualityEffect(commonItemDropGrid.ItemConfig.QualityId, () =>
					{
						promise.SetResult(true);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAsyncRefreshByItemInfo_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0170;
				}
				goto end_IL_000e;
				IL_0170:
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

	private int UniqueId;

	private int ConfigId;

	public int Count;

	private ItemConfig? ItemConfig;

	private Action<CommonItemDropGrid>? OnClickedCallback;

	private SmallItemGrid? ItemGrid;

	public void Initialize(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnItemButtonClicked));
		BtnBindInfo = list2;
	}

	public override void Refresh(TItem data, bool isSelected, int gridIndex)
	{
		if (!data.Equals(default))
		{
			InventoryDefine.IGetItemData itemData = data.ItemData;
			if (itemData != null)
			{
				RefreshByItemInfo(itemData.ItemId, data.Count, itemData.IncId);
			}
		}
	}

	public void RefreshByItemInfo(int configId, int count, int? uniqueId = null)
	{
		UniqueId = uniqueId.GetValueOrDefault();
		ConfigId = configId;
		Count = count;
		ItemConfig = InventoryConfig.Instance.GetItemConfigData(ConfigId);
		if (ItemConfig != null)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			propSmallItemGrid.Data = new object[2] { configId, uniqueId };
			propSmallItemGrid.ItemConfigId = ConfigId;
			propSmallItemGrid.BottomText = ((count > 0) ? $"{count}" : "");
			PropSmallItemGrid parameters = propSmallItemGrid;
			ItemGrid.Apply(parameters);
			SetQualityEffect(ItemConfig.QualityId);
		}
	}

	[AsyncStateMachine(typeof(_003CAsyncRefreshByItemInfo_003Ed__11))]
	public UniTask AsyncRefreshByItemInfo(int configId, int count, int? uniqueId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncRefreshByItemInfo_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj.count = count;
		obj.uniqueId = uniqueId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncRefreshByItemInfo_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetQualityEffect(int qualityId, Action? loadedCallback = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemQualityConfig = InventoryConfig.Instance.GetItemQualityConfig(qualityId);
		if (!itemQualityConfig.HasValue)
		{
			return;
		}
		QualityInfo value = itemQualityConfig.Value;
		string dropItemQualityNiagaraPath = value.DropItemQualityNiagaraPath;
		if (StringUtils.IsEmpty(dropItemQualityNiagaraPath))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(dropItemQualityNiagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
		{
			GetUiNiagara(2).SetNiagaraSystem(niagaraSystem);
			if (loadedCallback != null)
			{
				loadedCallback();
			}
		}), 100, "js_undefined");
	}

	public override void Clear()
	{
		ItemConfig = null;
		OnClickedCallback = null;
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(1)).GetOwner());
	}

	public int GetUniqueId()
	{
		return UniqueId;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public ItemConfig? GetItemConfig()
	{
		return ItemConfig;
	}

	public void BindOnClicked(Action<CommonItemDropGrid> onClickedCallback)
	{
		OnClickedCallback = onClickedCallback;
	}

	private void OnItemButtonClicked()
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback(this);
		}
	}
}
