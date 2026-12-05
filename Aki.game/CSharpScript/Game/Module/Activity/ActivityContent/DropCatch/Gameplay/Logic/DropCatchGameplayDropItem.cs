using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayDropItem : IDropItemInstance
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayDropItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayDropItem dropCatchGameplayDropItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dropCatchGameplayDropItem.View = new DropCatchGameplayDropItemView();
					UniTask val = dropCatchGameplayDropItem.View.CreateByResourceIdAsync(EDropCatchResourceId.DropItem.ToEnumString());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitView_003Ed__14>(ref val2, ref this);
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
	private struct _003COnInit_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayDropItem _003C_003E4__this;

		public IDropCatchDropItemParams @params;

		private Nullable _003CitemConfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayDropItem dropCatchGameplayDropItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				}
				dropCatchGameplayDropItem.Context = @params.Context;
				dropCatchGameplayDropItem.InstanceId = @params.InstanceId;
				dropCatchGameplayDropItem.ItemId = @params.ItemId;
				_003CitemConfig_003E5__2 = DropCatchConfig.Instance.GetDropCatchDropItemById(dropCatchGameplayDropItem.ItemId);
				DropCatchDropItem value;
				if (_003CitemConfig_003E5__2.HasValue)
				{
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.ItemEffectType = (EDropCatchDropItemEffectType)value.EffectType;
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.Speed = value.MoveSpeed;
					Vector2D itemSize = dropCatchGameplayDropItem.ItemSize;
					value = _003CitemConfig_003E5__2.Value;
					double num2 = value.Size(0);
					value = _003CitemConfig_003E5__2.Value;
					itemSize.Set(num2, (double)value.Size(1));
					dropCatchGameplayDropItem.Pos.Set(@params.PosX, @params.PosY);
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.Score = value.Score;
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.Energy = value.Energy;
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.NiagaraType = (EDropCatchDropItemNiagaraType)value.NiagaraType;
					value = _003CitemConfig_003E5__2.Value;
					dropCatchGameplayDropItem.ItemTemplate = value.ItemTemplate;
					if (dropCatchGameplayDropItem.View == null)
					{
						UniTask val2 = dropCatchGameplayDropItem.InitView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnInit_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_01fe;
					}
					goto IL_0205;
				}
				Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "ItemConfig is null", new ReadOnlySpan<(string, object)>(("ItemId", (object)dropCatchGameplayDropItem.ItemId)));
				goto end_IL_000e;
				IL_01fe:
				val.GetResult();
				goto IL_0205;
				IL_0205:
				DropCatchGameplayView? gameplayView = dropCatchGameplayDropItem.Context.GetProxy().GetGameplayView();
				object obj;
				if (gameplayView == null)
				{
					obj = null;
				}
				else
				{
					value = _003CitemConfig_003E5__2.Value;
					obj = gameplayView.GetDropItemLayer(value.Priority);
				}
				UUIItem val3 = (UUIItem)obj;
				if (val3 == null)
				{
					Log instance = Log.Instance;
					value = _003CitemConfig_003E5__2.Value;
					instance.Error((ELogModule)324, (ELogAuthor)88, "GetDropItemLayer is null", new ReadOnlySpan<(string, object)>(("Priority", (object)value.Priority)));
				}
				else
				{
					DropCatchGameplayDropItemView? view = dropCatchGameplayDropItem.View;
					if (view != null)
					{
						view.GetRootItem().SetUIParent(val3, false);
					}
					dropCatchGameplayDropItem.View.OpenParam = dropCatchGameplayDropItem.ItemId;
					dropCatchGameplayDropItem.View?.Show();
					dropCatchGameplayDropItem.UpdatePosition(0f);
					dropCatchGameplayDropItem.UpdateBounds();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemConfig_003E5__2 = null;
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

	private int InstanceId;

	private int ItemId;

	private EDropCatchDropItemEffectType ItemEffectType;

	private float Speed;

	private readonly Vector2D Pos = Vector2D.Create();

	private readonly Vector2D ItemSize = Vector2D.Create();

	private readonly IDropCatchBounds ItemBounds = new IDropCatchBounds
	{
		Left = 0.0,
		Right = 0.0,
		Top = 0.0,
		Bottom = 0.0
	};

	private DropCatchGameplayDropItemView? View;

	private IGameplayLogicContext Context;

	private int Score;

	private int Energy;

	private EDropCatchDropItemNiagaraType? NiagaraType;

	private int ItemTemplate;

	[AsyncStateMachine(typeof(_003COnInit_003Ed__13))]
	public UniTask OnInit(IDropCatchDropItemParams @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnInit_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnInit_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitView_003Ed__14))]
	private UniTask InitView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick(float deltaTime)
	{
		UpdatePosition(deltaTime);
		UpdateBounds();
	}

	private void UpdatePosition(float deltaTime)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		double num = Pos.Y - (double)(Speed * deltaTime);
		if (!CheckDestroy(num))
		{
			CheckEnableCollision();
			Pos.Y = num;
			DropCatchGameplayDropItemView? view = View;
			if (view != null)
			{
				view.GetRootItem().SetAnchorOffset(Pos.ToUeVector2D(false));
			}
		}
	}

	private void UpdateBounds()
	{
		DropCatchGameplayHelper.CalculateBounds(Pos, ItemSize, ItemBounds);
	}

	private bool CheckDestroy(double posY)
	{
		if (posY + ItemSize.Y / 2.0 < Context.GetGameplayArea().MinY)
		{
			Context.GetGameplayDropItemMgr().RecycleDropItem(InstanceId);
			return true;
		}
		return false;
	}

	private void CheckEnableCollision()
	{
		IRoleInstance role = Context.GetGameplayRoleMgr().GetRole();
		if (role == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "Role is null", default(ReadOnlySpan<(string, object)>));
		}
		else if (ItemBounds.Bottom <= role.GetBowlBounds().Top)
		{
			Context.GetGameplayCollisionMgr().AddCheckCollisionDropItemInstanceId(InstanceId);
		}
		else if (ItemBounds.Top < role.GetBowlBounds().Bottom)
		{
			Context.GetGameplayCollisionMgr().RemoveCheckCollisionDropItemInstanceId(InstanceId);
		}
	}

	public IDropCatchBounds GetItemBounds()
	{
		return ItemBounds;
	}

	public int GetInstanceId()
	{
		return InstanceId;
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public void OnCollision(IRoleInstance role)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ItemId", ItemId);
		buffer[1] = ("InstanceId", InstanceId);
		buffer[2] = ("RoleId", role.GetRoleId());
		instance.Info((ELogModule)324, (ELogAuthor)88, "道具与角色碰撞", (ReadOnlySpan<(string, object)>)buffer);
		if (ItemEffectType == EDropCatchDropItemEffectType.Negative)
		{
			if (role.IsInShield())
			{
				role.RemoveShield();
			}
			else if (role.GetSkillState() != EDropCatchRoleSkillState.InSkill)
			{
				ExecuteEffectCommands();
				OnAddScore();
				OnAddEnergy();
			}
		}
		else
		{
			ExecuteEffectCommands();
			OnAddScore();
			OnAddEnergy();
		}
		OnPerformance();
		Context.GetGameplayDropItemMgr().RecycleDropItem(InstanceId);
		Context.GetProxy().AddDropItemRecord(ItemTemplate);
	}

	protected void OnAddScore()
	{
		if (Score != 0)
		{
			Context.GetProxy().AddScore(Score);
		}
	}

	protected void OnAddEnergy()
	{
		Context.GetGameplayRoleMgr().GetRole()?.AddEnergy(Energy, isCalRate: true);
	}

	private void ExecuteEffectCommands()
	{
		Context.GetGameplayCommandMgr().ExecuteDropItemEffectCommand(ItemId);
	}

	protected void OnPerformance()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		EDropCatchDropItemNiagaraType? niagaraType = NiagaraType;
		if (niagaraType.HasValue && niagaraType == EDropCatchDropItemNiagaraType.High)
		{
			Context.GetProxy().GetGameplayView()?.GetRoleView()?.GetFxView()?.PlayAdd();
		}
		Context.GetProxy().GetGameplayView()?.CreateDropItemFxView(NiagaraType.Value, Pos);
		switch ((EDropCatchItemDefine)ItemTemplate)
		{
		case EDropCatchItemDefine.Bomb:
			AudioSystem.Instance.PostEvent("play_ui_goldcatch_efx_debuff");
			break;
		case EDropCatchItemDefine.Energy:
		case EDropCatchItemDefine.Shield:
		case EDropCatchItemDefine.Time:
			AudioSystem.Instance.PostEvent("play_ui_goldcatch_com_tip");
			break;
		}
	}

	public void OnRecycle()
	{
		View?.Hide();
	}

	public void Destroy()
	{
		View?.Destroy();
		View = null;
	}
}
