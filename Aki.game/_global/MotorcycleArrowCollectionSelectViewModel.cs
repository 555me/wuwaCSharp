using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

public class MotorcycleArrowCollectionSelectViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestCollectionSelect_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectViewModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectViewModel motorcycleArrowCollectionSelectViewModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				if (motorcycleArrowCollectionSelectViewModel.CurSelectCollectionItem != null)
				{
					val = motorcycleArrowCollectionSelectViewModel.Controller.RequestCollectionSelect(motorcycleArrowCollectionSelectViewModel, motorcycleArrowCollectionSelectViewModel.CurSelectCollectionItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestCollectionSelect_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				result = false;
				goto end_IL_000e;
				IL_0081:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRequestUpdateCollectionList_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectViewModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectViewModel motorcycleArrowCollectionSelectViewModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				if (motorcycleArrowCollectionSelectViewModel.RemainRefreshCount > 0)
				{
					val = motorcycleArrowCollectionSelectViewModel.Controller.RequestCollectionRefresh(motorcycleArrowCollectionSelectViewModel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestUpdateCollectionList_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				result = false;
				goto end_IL_000e;
				IL_007c:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public MotorcycleArrowSubModel Model;

	public readonly List<MotorcycleArrowCollectionItemData> CollectionList = new List<MotorcycleArrowCollectionItemData>();

	public MotorcycleArrowCollectionItemData? CurSelectCollectionItem;

	public int SubLevelIndex;

	public int WaveGroupIndex;

	public int BossId;

	public int MaxRefreshCount;

	public int RemainRefreshCount;

	public bool ShowingViewProcess;

	public List<MotorFightBossDropNotify> PendingData = new List<MotorFightBossDropNotify>();

	private readonly Dictionary<int, MotorcycleArrowCollectionItemData> ItemDataMap = new Dictionary<int, MotorcycleArrowCollectionItemData>();

	private readonly Dictionary<int, MotorcycleArrowCollectionTypeItemData> TypeToItemDataMap = new Dictionary<int, MotorcycleArrowCollectionTypeItemData>();

	public MotorcycleArrowSubController Controller => (MotorcycleArrowSubController)KuroSimpleCombatController.Instance.CurSubController;

	public static MotorcycleArrowCollectionSelectViewModel Create(MotorcycleArrowSubModel model)
	{
		return new MotorcycleArrowCollectionSelectViewModel
		{
			Model = model
		};
	}

	private MotorcycleArrowCollectionSelectViewModel()
	{
	}

	public void PushPendingData(MotorFightBossDropNotify data)
	{
		PendingData.Add(data);
	}

	public bool SetCollectionList(MotorFightBossDropNotify dropData)
	{
		SubLevelIndex = dropData.SubLevelIndex;
		WaveGroupIndex = dropData.WaveGroupIndex;
		BossId = dropData.BossId;
		UpdateDrop(dropData.Drops);
		SetSelectCollectionId(null);
		RemainRefreshCount = MaxRefreshCount;
		return true;
	}

	public void UpdateDrop(RepeatedField<MotorFightCollectionDrop> drops)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		CollectionList.Clear();
		for (int i = 0; i < drops.Count; i++)
		{
			MotorFightCollectionDrop val = drops[i];
			Nullable config = ConfigMotorFightItemById.GetConfig(val.CollectionId, true);
			if (config.HasValue)
			{
				MotorcycleArrowCollectionItemData item = MotorcycleArrowCollectionItemData.Create(config.Value, (int)val.Pos);
				CollectionList.Add(item);
			}
			else
			{
				Log.Instance.Error((ELogModule)36, (ELogAuthor)86, "[摩托战斗]不存在的藏品配置", new ReadOnlySpan<(string, object)>(("Id", (object)val.CollectionId)));
			}
		}
	}

	public void SetSelectCollectionId(int? id)
	{
		MotorcycleArrowCollectionItemData selectCollectionItem = null;
		if (id.HasValue)
		{
			for (int i = 0; i < CollectionList.Count; i++)
			{
				if (CollectionList[i].Id == id.Value)
				{
					selectCollectionItem = CollectionList[i];
					break;
				}
			}
		}
		SetSelectCollectionItem(selectCollectionItem);
	}

	public void SetSelectCollectionItem(MotorcycleArrowCollectionItemData? collectionItem)
	{
		CurSelectCollectionItem = collectionItem;
	}

	public void SetMaxRefreshCount(int count)
	{
		MaxRefreshCount = count;
	}

	public void SetRemainRefreshCount(int count)
	{
		RemainRefreshCount = count;
	}

	public void OnOpenView()
	{
		ShowingViewProcess = true;
	}

	public void OnViewClose()
	{
		ShowingViewProcess = false;
		if (PendingData.Count > 0)
		{
			MotorFightBossDropNotify collectionList = PendingData[0];
			PendingData.RemoveAt(0);
			SetCollectionList(collectionList);
			UiManager.Instance.OpenView(EUiViewName.MotorcycleArrowCollectionSelectView, this);
		}
	}

	public void ViewProcessFinish()
	{
		ShowingViewProcess = false;
	}

	[AsyncStateMachine(typeof(_003CRequestCollectionSelect_003Ed__24))]
	public UniTask<bool> RequestCollectionSelect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestCollectionSelect_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestCollectionSelect_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestUpdateCollectionList_003Ed__25))]
	public UniTask<bool> RequestUpdateCollectionList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUpdateCollectionList_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUpdateCollectionList_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddItemData(int itemId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMotorFightItemById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)36, (ELogAuthor)86, "[摩托战斗]不存在的藏品配置", new ReadOnlySpan<(string, object)>(("Id", (object)itemId)));
			return;
		}
		MotorFightItem value = config.Value;
		if (ItemDataMap.TryGetValue(value.Id, out MotorcycleArrowCollectionItemData value2))
		{
			TypeToItemDataMap[value.Type].AddItemData(value2, newItem: false);
			return;
		}
		MotorcycleArrowCollectionItemData motorcycleArrowCollectionItemData = MotorcycleArrowCollectionItemData.Create(value, 0);
		ItemDataMap[value.Id] = motorcycleArrowCollectionItemData;
		int type = value.Type;
		if (!TypeToItemDataMap.TryGetValue(type, out MotorcycleArrowCollectionTypeItemData value3))
		{
			value3 = new MotorcycleArrowCollectionTypeItemData(type);
			TypeToItemDataMap[type] = value3;
		}
		value3.AddItemData(motorcycleArrowCollectionItemData, newItem: true);
	}

	public List<int> GetSortedMotorFightItemTypeList()
	{
		List<MotorcycleArrowCollectionTypeItemData> list = new List<MotorcycleArrowCollectionTypeItemData>(TypeToItemDataMap.Values);
		list.Sort((MotorcycleArrowCollectionTypeItemData a, MotorcycleArrowCollectionTypeItemData b) =>
		{
			if (a.TotalCount != b.TotalCount)
			{
				return b.TotalCount - a.TotalCount;
			}
			for (int num2 = 5; num2 >= 1; num2--)
			{
				int itemNumWithQuality = a.GetItemNumWithQuality(num2);
				int itemNumWithQuality2 = b.GetItemNumWithQuality(num2);
				if (itemNumWithQuality != itemNumWithQuality2)
				{
					return itemNumWithQuality2 - itemNumWithQuality;
				}
			}
			return 0;
		});
		List<int> list2 = new List<int>();
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list[num].Type);
		}
		return list2;
	}

	public List<MotorcycleArrowCollectionItemData>? GetMotorFightItemDataListByType(int type)
	{
		if (!TypeToItemDataMap.TryGetValue(type, out MotorcycleArrowCollectionTypeItemData value))
		{
			return null;
		}
		List<MotorcycleArrowCollectionItemData> itemList = value.ItemList;
		itemList.Sort((MotorcycleArrowCollectionItemData a, MotorcycleArrowCollectionItemData b) =>
		{
			if (a.Config.Quality != b.Config.Quality)
			{
				return b.Config.Quality - a.Config.Quality;
			}
			return (a.Num != b.Num) ? (b.Num - a.Num) : (b.Id - a.Id);
		});
		return itemList;
	}

	public List<MotorcycleArrowCollectionItemData> GetAllMotorFightItemData()
	{
		return new List<MotorcycleArrowCollectionItemData>(ItemDataMap.Values);
	}

	public bool IsMotorFightItemEmpty()
	{
		return ItemDataMap.Count <= 0;
	}

	public void Clear()
	{
		ItemDataMap.Clear();
		TypeToItemDataMap.Clear();
		PendingData.Clear();
	}
}
