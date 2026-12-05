using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsRoleItem : UiPanelBase
{
	private class ERoleItem
	{
		public const int HeadItem = 0;

		public const int LifeNum = 1;

		public const int PanelHit = 2;

		public const int HitNum = 3;

		public const int ShieldItem = 4;

		public const int ShieldNum = 5;

		public const int ShieldReduceNum = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleHead_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsRoleItem phantomArenaBattleDetailsRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaBattleDetailsRoleItem.RoleHead = new PhantomArenaHeadItem();
					phantomArenaBattleDetailsRoleItem.RoleHead.IsOwn = phantomArenaBattleDetailsRoleItem.IsOwn;
					UniTask val = phantomArenaBattleDetailsRoleItem.RoleHead.CreateThenShowByActorAsync(((UActorComponent)phantomArenaBattleDetailsRoleItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleHead_003Ed__12>(ref val2, ref this);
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
				if (phantomArenaBattleDetailsRoleItem.IsOwn)
				{
					phantomArenaBattleDetailsRoleItem.ViewProxy.DialogManager.SetOwnDialogItem(phantomArenaBattleDetailsRoleItem.RoleHead.DialogItem);
				}
				else
				{
					phantomArenaBattleDetailsRoleItem.ViewProxy.DialogManager.SetOpponentDialogItem(phantomArenaBattleDetailsRoleItem.RoleHead.DialogItem);
				}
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleDetailsRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleDetailsRoleItem phantomArenaBattleDetailsRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { phantomArenaBattleDetailsRoleItem.InitRoleHead() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	protected PhantomArenaHeadItem RoleHead;

	protected PhantomArenaBattleDetailsViewProxy ViewProxy;

	protected ULTweener TweenerDamage;

	protected FLTweenFloatSetterDynamic DelegateDamage;

	public bool IsOwn;

	protected int MaxLife;

	protected int CurLife;

	protected int LastShieldNum;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		DelegateDamage = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCallDamage));
	}

	protected override void OnBeforeDestroy()
	{
		if (TweenerDamage != null)
		{
			TweenerDamage = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenCallDamage));
	}

	[AsyncStateMachine(typeof(_003CInitRoleHead_003Ed__12))]
	private UniTask InitRoleHead()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleHead_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleHead_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshLifeNum(int lifeNum, int maxLifeNum)
	{
		MaxLife = maxLifeNum;
		CurLife = lifeNum;
		GetText(1).SetText(lifeNum + "/" + maxLifeNum, true);
		RoleHead.RefreshLifeBar((float)lifeNum / (float)maxLifeNum);
	}

	public void SetHitNum(int damage)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText("-" + damage, true);
		}
	}

	public void RefreshLifeAfterDamage(UCurveFloat curve, int damage)
	{
		int num = Math.Max(0, CurLife - damage);
		RoleHead.RefreshLifeBar((float)num / (float)MaxLife);
		float num2 = 0.2f;
		TweenerDamage = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateDamage, (float)CurLife, (float)num, num2, 0f, (LTweenEase)5);
		if (TweenerDamage != null)
		{
			TweenerDamage.OnCompleteCallBack.Bind((Action)OnTweenerEnd);
			TweenerDamage.SetEase((LTweenEase)28);
			TweenerDamage.SetCurveFloat(curve);
		}
	}

	public void SetBarActive(bool isOwn)
	{
		RoleHead.SetBarActive(isOwn);
	}

	public void RefreshHeadIcon(string headIcon)
	{
		RoleHead.RefreshRoleIcon(headIcon);
	}

	public void RefreshShieldNum(int shieldNum)
	{
		if (shieldNum > LastShieldNum && LastShieldNum == 0)
		{
			GetText(5).SetText(shieldNum.ToString(), true);
			GetItem(4).SetUIActive(true);
			LastShieldNum = shieldNum;
		}
		else if (shieldNum >= LastShieldNum)
		{
			GetText(5).SetText(shieldNum.ToString(), true);
			LastShieldNum = shieldNum;
		}
		else if (shieldNum == 0)
		{
			GetItem(4).SetUIActive(false);
			LastShieldNum = shieldNum;
		}
		else
		{
			int num = shieldNum - LastShieldNum;
			GetText(5).SetText(shieldNum.ToString(), true);
			GetText(6).SetText(num.ToString(), true);
			LastShieldNum = shieldNum;
		}
	}

	public void RegisterViewProxy(PhantomArenaBattleDetailsViewProxy viewProxy)
	{
		ViewProxy = viewProxy;
	}

	public void OnAccumulateAfterEvent()
	{
		RoleHead?.PlayAccumulateDamage();
	}

	public FVectorDouble GetHeadLocation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ((USceneComponent)GetItem(0)).D_K2_GetComponentLocation();
	}

	private void TweenCallDamage(float value)
	{
		RoleHead?.RefreshDamageBar(value / (float)MaxLife);
		int num = Math.Max(0, (int)Math.Floor(value));
		GetText(1).SetText(num + "/" + MaxLife, true);
	}

	private void OnTweenerEnd()
	{
		if (TweenerDamage != null)
		{
			TweenerDamage = null;
		}
	}
}
