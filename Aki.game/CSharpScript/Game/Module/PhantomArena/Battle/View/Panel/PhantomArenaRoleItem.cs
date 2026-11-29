using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaRoleItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int HeadItem = 0;

		public const int TaskNum = 1;

		public const int LifeNum = 2;

		public const int PhantomSprite = 3;

		public const int PhantomBtn = 4;

		public const int AttachItem = 5;

		public const int MonsterTex = 6;

		public const int ShieldItem = 7;

		public const int ShieldNum = 8;

		public const int ShieldReduceNum = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleHead_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaRoleItem phantomArenaRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaRoleItem.RoleHead = new PhantomArenaHeadItem();
					phantomArenaRoleItem.RoleHead.IsOwn = phantomArenaRoleItem.IsOwn;
					phantomArenaRoleItem.RoleHead.NeedAddHpEffect = true;
					UniTask val = phantomArenaRoleItem.RoleHead.CreateThenShowByActorAsync(((UActorComponent)phantomArenaRoleItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleHead_003Ed__9>(ref val2, ref this);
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
				if (phantomArenaRoleItem.IsOwn)
				{
					phantomArenaRoleItem.ViewProxy.DialogManager.SetOwnDialogItem(phantomArenaRoleItem.RoleHead.DialogItem);
				}
				else
				{
					phantomArenaRoleItem.ViewProxy.DialogManager.SetOpponentDialogItem(phantomArenaRoleItem.RoleHead.DialogItem);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleItem _003C_003E4__this;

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
			PhantomArenaRoleItem phantomArenaRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { phantomArenaRoleItem.InitRoleHead() });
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayBeHitEffect_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleItem _003C_003E4__this;

		public int damage;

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
			PhantomArenaRoleItem phantomArenaRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaRoleItem.RoleHead.PlayReduceHpEffect(damage);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBeHitEffect_003Ed__27>(ref val2, ref this);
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

	protected PhantomArenaBattleProxy ViewProxy;

	protected UiSequencePlayer Sequence;

	protected UiSequencePlayer ShieldSequence;

	protected int LastLifeNum;

	protected int LastShieldNum;

	public bool IsOwn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnPhantomBtnClick)) };
	}

	[AsyncStateMachine(typeof(_003CInitRoleHead_003Ed__9))]
	private UniTask InitRoleHead()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleHead_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleHead_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		Sequence = new UiSequencePlayer(RootItem);
		ShieldSequence = new UiSequencePlayer(GetItem(7));
		ShieldSequence.BindOnEndSequenceEvent(OnSequenceEndEvent);
		ViewProxy.BanButtonClickModule.RegisterButton(GetButton(4));
		GetItem(7).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		ShieldSequence.Clear();
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "ShiedBreak")
		{
			GetItem(7).SetUIActive(false);
		}
	}

	private void OnPhantomBtnClick()
	{
		if (!ViewProxy.InCantDragState())
		{
			ViewProxy.SwitchFourCostTips(IsOwn, GetItem(5));
		}
	}

	public void RefreshLifeNum(int lifeNum, int maxLifeNum)
	{
		LastLifeNum = lifeNum;
		GetText(2).SetText(lifeNum + "/" + maxLifeNum, true);
		RoleHead.RefreshLifeBar((float)lifeNum / (float)maxLifeNum);
	}

	public void RefreshLifeNumTween(float lifeNum, int maxLifeNum)
	{
		LastLifeNum = (int)lifeNum;
		GetText(2).SetText(Math.Floor(lifeNum) + "/" + maxLifeNum, true);
		RoleHead.RefreshDamageBar(lifeNum / (float)maxLifeNum);
	}

	public void RefreshLifeNumTweenStart(int lifeNum, int maxLifeNum)
	{
		RoleHead.RefreshLifeBar((float)lifeNum / (float)maxLifeNum);
	}

	public void SetBarActive(bool isOwn)
	{
		RoleHead.SetBarActive(isOwn);
	}

	public void SetPhantomBtnActive(bool isActive)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(isActive);
	}

	public void ShowPhantomBtn()
	{
		SetPhantomBtnActive(isActive: true);
		Sequence.PlaySequencePurely("4cShow");
	}

	public void RefreshHeadIcon(string headIcon)
	{
		RoleHead.RefreshRoleIcon(headIcon);
	}

	public void RefreshMonsterIcon(string path)
	{
		SetTextureByPath(path, GetTexture(6));
	}

	public void RegisterViewProxy(PhantomArenaBattleProxy viewProxy)
	{
		ViewProxy = viewProxy;
	}

	public void PlayHpEffect(int lifeNum)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int num = lifeNum - LastLifeNum;
		if (num > 0)
		{
			UniTaskExtensions.Forget(RoleHead.PlayAddHpEffect(num));
		}
		else if (num < 0)
		{
			UniTaskExtensions.Forget(RoleHead.PlayReduceHpEffect(num));
		}
	}

	public void PlayHitAnim()
	{
		Sequence.PlaySequencePurely(EPhantomBattleHeadAnim.Hit.ToString());
	}

	public void RefreshShieldNum(int shieldNum)
	{
		if (shieldNum > LastShieldNum && LastShieldNum == 0)
		{
			GetText(8).SetText(shieldNum.ToString(), true);
			ShieldSequence.PlaySequencePurely("ShieldStart");
			GetItem(7).SetUIActive(true);
			LastShieldNum = shieldNum;
		}
		else if (shieldNum >= LastShieldNum)
		{
			GetText(8).SetText(shieldNum.ToString(), true);
			LastShieldNum = shieldNum;
		}
		else if (shieldNum == 0)
		{
			ShieldSequence.PlaySequencePurely("ShiedBreak");
			LastShieldNum = shieldNum;
		}
		else
		{
			int num = shieldNum - LastShieldNum;
			GetText(8).SetText(shieldNum.ToString(), true);
			GetText(9).SetText(num.ToString(), true);
			ShieldSequence.PlaySequencePurely("ShieldHit");
			LastShieldNum = shieldNum;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBeHitEffect_003Ed__27))]
	public UniTask PlayBeHitEffect(int damage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBeHitEffect_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.damage = damage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBeHitEffect_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Task")
		{
			return ViewProxy?.DetailsTipsItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
