using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleSpecialEnergyBar
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleSpecialEnergyBar _003C_003E4__this;

		public EntityHandle entityHandle;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSpecialEnergyBar motorcycleSpecialEnergyBar = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				motorcycleSpecialEnergyBar.EntityId = entityHandle.Id;
				SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(101);
				if (specialEnergyBarInfo != null)
				{
					motorcycleSpecialEnergyBar.EnergyBar = new SpecialEnergyBarMotorcycle();
					motorcycleSpecialEnergyBar.EnergyBar.InitMotorcycleData(entityHandle, specialEnergyBarInfo);
					UniTask val2 = motorcycleSpecialEnergyBar.EnergyBar.InitByPathAsync(motorcycleSpecialEnergyBar.ParentItem, specialEnergyBarInfo.PrefabPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				goto end_IL_000e;
				IL_00c2:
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

	private UUIItem? ParentItem;

	public int EntityId;

	private SpecialEnergyBarMotorcycle? EnergyBar;

	private EntityHandle? MotorcycleEntityHandle;

	private ITagTask? MotorcycleTagTask;

	private Action? EnableChangeCallback;

	public void Init(UUIItem parentItem, Action enableChange)
	{
		ParentItem = parentItem;
		EnableChangeCallback = enableChange;
		RefreshSpecialEnergyBar();
	}

	public bool IsEnable()
	{
		return EnergyBar != null;
	}

	public void Destroy()
	{
		RemoveMotorcycleTagTask();
		DestroyEnergyBar();
		MotorcycleEntityHandle = null;
	}

	public void Tick(float delta)
	{
		EnergyBar?.Tick(delta);
	}

	public void AddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, BattleUiMotorcycleStateChanged);
	}

	public void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(BattleUiMotorcycleStateChanged));
	}

	private void BattleUiMotorcycleStateChanged(bool b)
	{
		RefreshSpecialEnergyBar();
	}

	private void RefreshSpecialEnergyBar()
	{
		bool flag = IsEnable();
		if (BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			MotorcycleEntityHandle = BattleUiModel.Instance.MotorcycleData.MotorcycleEntityHandle;
			RemoveMotorcycleTagTask();
			AddMotorcycleTagTask((Entity)(object)MotorcycleEntityHandle.Entity);
		}
		else
		{
			RemoveMotorcycleTagTask();
			DestroyEnergyBar();
			MotorcycleEntityHandle = null;
		}
		if (flag != IsEnable())
		{
			EnableChangeCallback?.Invoke();
		}
	}

	private void AddMotorcycleTagTask(Entity entity)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		MotorcycleTagTask = component.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["关卡.沙虫BOSS战.开启脉冲炮弹能量槽"], OnMotorcycleTagChange);
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["关卡.沙虫BOSS战.开启脉冲炮弹能量槽"]))
		{
			CreateEnergyBar();
		}
	}

	private void RemoveMotorcycleTagTask()
	{
		MotorcycleTagTask?.EndTask();
		MotorcycleTagTask = null;
	}

	private void CreateEnergyBar()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (EnergyBar != null)
		{
			DestroyEnergyBar();
		}
		UniTaskExtensions.Forget(InitAsync(MotorcycleEntityHandle));
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__17))]
	private UniTask InitAsync(EntityHandle entityHandle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entityHandle = entityHandle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyEnergyBar()
	{
		if (EnergyBar != null)
		{
			EnergyBar.Destroy();
			EnergyBar = null;
		}
	}

	private void OnMotorcycleTagChange(int tagId, bool tagExist)
	{
		bool flag = IsEnable();
		if (tagExist)
		{
			CreateEnergyBar();
		}
		else
		{
			DestroyEnergyBar();
		}
		if (flag != IsEnable())
		{
			EnableChangeCallback?.Invoke();
		}
	}
}
