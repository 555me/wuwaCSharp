using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdBuffSelectViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestSureBuffSelect_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TrapDefenseBdBuffSelectViewModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectViewModel trapDefenseBdBuffSelectViewModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (trapDefenseBdBuffSelectViewModel.CurSelectBdBuffData != null)
				{
					UniTask val2 = trapDefenseBdBuffSelectViewModel.Model.RequestBdBuffSelect(trapDefenseBdBuffSelectViewModel.CurSelectBdBuffData.Id);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestSureBuffSelect_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = false;
				goto end_IL_000e;
				IL_0085:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestUpdateBdBuffList_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = TrapDefenseController.Instance.RequestBdBuffRefresh().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestUpdateBdBuffList_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	public TrapDefenseModel Model;

	public List<TrapDefenseBdBuffData> BdBuffDataList = new List<TrapDefenseBdBuffData>();

	public TrapDefenseBdBuffData? CurSelectBdBuffData;

	public int MaxRefreshCount = 1;

	public int RemainRefreshCount;

	public int RefreshBuffCostNum;

	public bool ShowingViewProcess;

	public List<List<int>> BackupIdList = new List<List<int>>();

	public static TrapDefenseBdBuffSelectViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseBdBuffSelectViewModel
		{
			Model = model
		};
	}

	private TrapDefenseBdBuffSelectViewModel()
	{
	}

	public bool SetBuffList(List<int> idList, int? selectId = null)
	{
		BdBuffDataList.Clear();
		foreach (int id in idList)
		{
			Model.RougeModeData.BdBuffDataMap.TryGetValue(id, out TrapDefenseBdBuffData value);
			if (value != null)
			{
				BdBuffDataList.Add(value);
			}
		}
		SetSelectBuffId(selectId);
		return true;
	}

	public void SetSelectBuffId(int? id)
	{
		TrapDefenseBdBuffData selectBuff = BdBuffDataList.Find((TrapDefenseBdBuffData data) => data.Id == id);
		SetSelectBuff(selectBuff);
	}

	public void SetSelectBuff(TrapDefenseBdBuffData? buff)
	{
		CurSelectBdBuffData?.GetBelongBdData().SetPreAddedBuff();
		CurSelectBdBuffData = buff;
		buff?.GetBelongBdData().SetPreAddedBuff(buff);
		if (buff != null)
		{
			EventSystem.Instance.Emit(EEventName.TrapDefenseBdBuffSelectChange, buff, buff.GetBelongBdData());
		}
	}

	public List<TrapDefenseBdData> GetShowBdDataList()
	{
		return Model.GetCurInstToLevelData()?.GetShowBdList() ?? Model.RougeModeData.BdDataListIgnoreZero;
	}

	public int GetRefreshBuffCostId()
	{
		return TrapDefenseConfig.Instance.GetBattleGoldToItemId();
	}

	public long GetRefreshBuffCostRemainNum()
	{
		return Model.BattleData.GetGoldNum();
	}

	public void SetRefreshBuffCostNum(int num)
	{
		RefreshBuffCostNum = num;
	}

	public void SetMaxRefreshCount(int count)
	{
		MaxRefreshCount = count;
	}

	public void SetRemainRefreshCount(int count)
	{
		RemainRefreshCount = count;
	}

	public string GetRefreshBuffCostIconPath(int? id)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int itemConfigId = id ?? GetRefreshBuffCostId();
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemConfigId);
		object obj;
		if (!itemConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			ItemInfo valueOrDefault = itemConfig.GetValueOrDefault();
			obj = valueOrDefault.IconSmall;
		}
		if (obj == null)
		{
			obj = itemConfigId.ToString();
		}
		return (string)obj;
	}

	public bool RefreshBuffIsEnoughCost(int? costNum = null)
	{
		long refreshBuffCostRemainNum = GetRefreshBuffCostRemainNum();
		int num = costNum ?? RefreshBuffCostNum;
		return refreshBuffCostRemainNum >= num;
	}

	public void OnOpenView()
	{
		ShowingViewProcess = true;
	}

	public void OnViewClose()
	{
		if (BdBuffDataList.Count <= 0)
		{
			Model.BdBuffSelectProcessFinish();
		}
		else if (CurSelectBdBuffData != null)
		{
			CurSelectBdBuffData.GetBelongBdData().SetPreAddedBuff();
			if (!CurSelectBdBuffData.IsStrengthenFinish())
			{
				Model.BdBuffSelectProcessFinish();
			}
		}
	}

	public void ViewProcessFinish()
	{
		ShowingViewProcess = false;
	}

	[AsyncStateMachine(typeof(_003CRequestSureBuffSelect_003Ed__24))]
	public UniTask<bool> RequestSureBuffSelect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSureBuffSelect_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSureBuffSelect_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestUpdateBdBuffList_003Ed__25))]
	public UniTask<bool> RequestUpdateBdBuffList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUpdateBdBuffList_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUpdateBdBuffList_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
