using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;

public class PhantomArenaRoleHpTween
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurveDamage_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleHpTween _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaRoleHpTween phantomArenaRoleHpTween = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CardBattleDamage"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurveDamage_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				phantomArenaRoleHpTween.CurveDamage = result;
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

	protected PhantomArenaRoleItem RoleItem;

	protected int MaxLifeNum;

	protected UCurveFloat CurveDamage;

	protected ULTweener Tweener;

	protected FLTweenFloatSetterDynamic Delegate;

	public PhantomArenaRoleHpTween()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCall));
	}

	private void TweenCall(float value)
	{
		RoleItem.RefreshLifeNumTween(value, MaxLifeNum);
	}

	private void OnTweenerEnd()
	{
		if (Tweener != null)
		{
			Tweener = null;
		}
	}

	public void SetRoleItem(PhantomArenaRoleItem roleItem)
	{
		RoleItem = roleItem;
	}

	[AsyncStateMachine(typeof(_003CInitCurveDamage_003Ed__9))]
	public UniTask InitCurveDamage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurveDamage_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurveDamage_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayHpTween(int oldLife, int lifeNum, int maxLifeNum)
	{
		MaxLifeNum = maxLifeNum;
		RoleItem.RefreshLifeNumTweenStart(lifeNum, maxLifeNum);
		RoleItem.RefreshLifeNumTween(oldLife, MaxLifeNum);
		Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, (float)oldLife, (float)lifeNum, 0.4f, 0f, (LTweenEase)5);
		if (Tweener != null)
		{
			Tweener.SetEase((LTweenEase)28);
			Tweener.SetCurveFloat(CurveDamage);
			Tweener.OnCompleteCallBack.Bind((Action)OnTweenerEnd);
		}
	}

	public void Clear()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenCall));
		CurveDamage = null;
	}
}
