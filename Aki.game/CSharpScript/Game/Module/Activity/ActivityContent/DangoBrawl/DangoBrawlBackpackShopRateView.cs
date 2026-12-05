using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackShopRateView : UiViewBase
{
	private enum EShopRateType
	{
		White,
		Green,
		Blue,
		Purple,
		Gold,
		ShopRate
	}

	private enum EComponents
	{
		PnlRateItemWhite,
		PnlRateItemGreen,
		PnlRateItemBlue,
		PnlRateItemPurple,
		PnlRateItemGold,
		PnlRateItemDiscountRate,
		TxtRuleTitle,
		TxtRuleDesc,
		TxtDiscountRateTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRateItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackShopRateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackShopRateView dangoBrawlBackpackShopRateView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (dangoBrawlBackpackShopRateView.OpenParam != null)
					{
						dangoBrawlBackpackShopRateView.Round = (dangoBrawlBackpackShopRateView.OpenParam as int?).GetValueOrDefault();
					}
					List<UniTask> list = new List<UniTask>();
					IEnumerator enumerator = Enum.GetValues(typeof(EShopRateType)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							EShopRateType name = (EShopRateType)enumerator.Current;
							DangoBrawlBackpackShopRateItem dangoBrawlBackpackShopRateItem = new DangoBrawlBackpackShopRateItem();
							dangoBrawlBackpackShopRateView.RateItemList.Add(dangoBrawlBackpackShopRateItem);
							list.Add(dangoBrawlBackpackShopRateItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBackpackShopRateView.GetItem((int)name)).GetOwner()));
						}
					}
					finally
					{
						if (num < 0 && enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRateItems_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBackpackShopRateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBackpackShopRateView dangoBrawlBackpackShopRateView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlBackpackShopRateView.CreateRateItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				dangoBrawlBackpackShopRateView.RefreshView();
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

	private List<DangoBrawlBackpackShopRateItem> RateItemList = new List<DangoBrawlBackpackShopRateItem>();

	private List<string> RateTitleList;

	private int Round;

	public DangoBrawlBackpackShopRateView(UiViewInfo viewInfo)
	{
		int num = 6;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = "DangoBrawlBattleUIText_044";
		num2++;
		span[num2] = "DangoBrawlBattleUIText_045";
		num2++;
		span[num2] = "DangoBrawlBattleUIText_046";
		num2++;
		span[num2] = "DangoBrawlBattleUIText_047";
		num2++;
		span[num2] = "DangoBrawlBattleUIText_048";
		span[num2 + 1] = "DangoBrawlBattleUIText_043";
		RateTitleList = list;
		base._002Ector(viewInfo);
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.SetTitleByTextIdAndArg("DangoBrawlBattleUIText_037");
	}

	[AsyncStateMachine(typeof(_003CCreateRateItems_003Ed__9))]
	private UniTask CreateRateItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRateItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRateItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable roundConfigById = DangoBrawlConfig.Instance.GetRoundConfigById(Round);
		if (!roundConfigById.HasValue)
		{
			return;
		}
		DangoBrawlRound value = roundConfigById.Value;
		float[] shopRateListArray = value.GetShopRateListArray();
		for (int i = 0; i < shopRateListArray.Length; i++)
		{
			DangoBrawlBackpackShopRateItem dangoBrawlBackpackShopRateItem = RateItemList[i];
			if (i == 0 || i == shopRateListArray.Length - 1)
			{
				dangoBrawlBackpackShopRateItem.SetUiActive(visibility: false);
				continue;
			}
			float rate = shopRateListArray[i];
			string title = RateTitleList[i];
			dangoBrawlBackpackShopRateItem.Refresh(rate, title);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "DangoBrawlBattleUIText_050");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "DangoBrawlBattleUIText_039");
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "DangoBrawlBattleUIText_043");
	}
}
