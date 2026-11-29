using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DelegationNonDetailsModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Button = 0;

		public const int LockItem = 1;

		public const int LockText = 2;

		public const int UnLockItem = 3;

		public const int Title = 4;

		public const int StarLayout = 5;

		public const int StarItem = 6;

		public const int BestEvaluateItem = 7;

		public const int BestEvaluateTexture = 8;

		public const int FirstCost = 9;

		public const int SecondCost = 10;

		public const int Icon = 11;

		public const int NewTag = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DelegationNonDetailsModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DelegationNonDetailsModule delegationNonDetailsModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					delegationNonDetailsModule.SecondCurrency = new DelegationNonDetailsModuleCostItem();
					UUILayoutBase? layoutBase = delegationNonDetailsModule.GetLayoutBase(5);
					Func<DelegationNonDetailsModuleStarItem> gridProxyCreateFunction = delegationNonDetailsModule.InitStarItem;
					AActor owner = ((UActorComponent)delegationNonDetailsModule.GetItem(6)).GetOwner();
					delegationNonDetailsModule.StarLayout = new GenericLayout<DelegationNonDetailsModuleStarItem, object>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					delegationNonDetailsModule.GetItem(9).SetUIActive(false);
					UniTask val = UniTask.WhenAll(new UniTask[1] { delegationNonDetailsModule.SecondCurrency.CreateThenShowByActorAsync(((UActorComponent)delegationNonDetailsModule.GetItem(10)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	protected DelegationNonDetailsModuleCostItem SecondCurrency;

	protected DelegationData Data;

	protected GenericLayout<DelegationNonDetailsModuleStarItem, object?> StarLayout;

	private BusinessViewController? Vc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUILayoutBase)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnButton()
	{
		if (!Data.IsVisible)
		{
			Vc?.JumpByConfigCondition(Data.Id);
			return;
		}
		int notEnoughConsumeItemId = Data.GetNotEnoughConsumeItemId();
		if (notEnoughConsumeItemId <= 0)
		{
			Vc?.SwitchToState(EBusinessSkipDefine.DelegationDetails, Data.Id);
			return;
		}
		int powerItemId = BusinessConfig.Instance.GetPowerItemId();
		int coinItemId = BusinessConfig.Instance.GetCoinItemId();
		if (notEnoughConsumeItemId == powerItemId)
		{
			Vc?.JumpEnergyNotEnough();
		}
		else if (notEnoughConsumeItemId == coinItemId)
		{
			Vc?.JumpMoneyNotEnough();
		}
	}

	private DelegationNonDetailsModuleStarItem InitStarItem()
	{
		return new DelegationNonDetailsModuleStarItem();
	}

	private void RefreshLockState()
	{
		bool isVisible = Data.IsVisible;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isVisible);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(isVisible);
		}
	}

	private void RefreshLockCondition()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(Data.GetLockText(), true);
		}
	}

	private void RefreshConsumePrivate()
	{
		IItemData itemData = Data.GetConsumeList()[1];
		SecondCurrency.UpdateItem(itemData.ItemId, itemData.Count);
	}

	private void RefreshTitle()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Data.Id);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), delegationConfig.Title);
	}

	private void RefreshStar()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Data.Id);
		UniTaskExtensions.Forget(StarLayout.RefreshByDataAsync(new List<object>(), playGridAnim: false, delegationConfig.Star));
	}

	private void RefreshEvaluate()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(Data.HasBestEvaluate());
		if (Data.HasBestEvaluate())
		{
			Evaluate evaluateByLevel = BusinessConfig.Instance.GetEvaluateByLevel(Data.BestEvaluateLevel);
			SetTextureByPath(evaluateByLevel.Icon, GetTexture(8));
		}
	}

	private void RefreshIcon()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(Data.Id);
		EntrustType entrustTypeById = BusinessConfig.Instance.GetEntrustTypeById(delegationConfig.EntrustType);
		UUITexture texture = GetTexture(11);
		SetTextureByPath(entrustTypeById.Icon, texture);
		bool flag = !Data.IsVisible;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
	}

	private void RefreshNewTag()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(!Data.HasBestEvaluate());
		}
	}

	public void Refresh(DelegationData data)
	{
		Data = data;
		if (!Data.IsVisible)
		{
			RefreshLockState();
			RefreshLockCondition();
			RefreshIcon();
			return;
		}
		RefreshLockState();
		RefreshConsumePrivate();
		RefreshTitle();
		RefreshStar();
		RefreshEvaluate();
		RefreshIcon();
		RefreshNewTag();
	}

	public void RefreshConsume()
	{
		if (Data.IsVisible)
		{
			RefreshConsumePrivate();
		}
	}

	public void RegisterViewController(BusinessViewController vc)
	{
		Vc = vc;
	}
}
