using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterDefenseItemIconPool
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MonsterDefenseItemIconBase> _003C_003Et__builder;

		public MonsterDefenseItemIconPool _003C_003E4__this;

		private MonsterDefenseItemIconBase _003Cicon_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonsterDefenseItemIconPool monsterDefenseItemIconPool = _003C_003E4__this;
			MonsterDefenseItemIconBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (monsterDefenseItemIconPool.FreeList.Count > 0)
				{
					List<MonsterDefenseItemIconBase> freeList = monsterDefenseItemIconPool.FreeList;
					MonsterDefenseItemIconBase monsterDefenseItemIconBase = freeList[freeList.Count - 1];
					monsterDefenseItemIconPool.FreeList.RemoveAt(monsterDefenseItemIconPool.FreeList.Count - 1);
					monsterDefenseItemIconPool.UsedList.Add(monsterDefenseItemIconBase);
					monsterDefenseItemIconBase.SetActive(visibility: true);
					result = monsterDefenseItemIconBase;
				}
				else
				{
					AActor val2 = monsterDefenseItemIconPool.CreateActor();
					if (val2 != null)
					{
						_003Cicon_003E5__2 = monsterDefenseItemIconPool.Creator();
						monsterDefenseItemIconPool.UsedList.Add(_003Cicon_003E5__2);
						UniTask val3 = _003Cicon_003E5__2.InitializeAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0100;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_0100:
				val.GetResult();
				if (!monsterDefenseItemIconPool.UsedList.Contains(_003Cicon_003E5__2))
				{
					result = null;
				}
				else
				{
					_003Cicon_003E5__2.SetActive(visibility: true);
					result = _003Cicon_003E5__2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cicon_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cicon_003E5__2 = null;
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

	private readonly Func<MonsterDefenseItemIconBase> Creator;

	private readonly List<MonsterDefenseItemIconBase> UsedList = new List<MonsterDefenseItemIconBase>();

	private readonly List<MonsterDefenseItemIconBase> FreeList = new List<MonsterDefenseItemIconBase>();

	private UUIItem? SourceItem;

	private bool SourceActorUsed;

	public MonsterDefenseItemIconPool(Func<MonsterDefenseItemIconBase> creator)
	{
		Creator = creator;
	}

	public void Init(UUIItem? sourceItem)
	{
		SourceItem = sourceItem;
		SourceActorUsed = false;
		UUIItem? sourceItem2 = SourceItem;
		if (sourceItem2 != null)
		{
			sourceItem2.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CSpawnAsync_003Ed__7))]
	public UniTask<MonsterDefenseItemIconBase?> SpawnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MonsterDefenseItemIconBase>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Recycle(MonsterDefenseItemIconBase? icon)
	{
		if (icon != null && UsedList.Remove(icon))
		{
			icon.Clear();
			icon.SetActive(visibility: false);
			FreeList.Add(icon);
		}
	}

	public void RecycleAll()
	{
		foreach (MonsterDefenseItemIconBase used in UsedList)
		{
			used.Clear();
			used.SetActive(visibility: false);
			FreeList.Add(used);
		}
		UsedList.Clear();
	}

	public void Destroy()
	{
		foreach (MonsterDefenseItemIconBase used in UsedList)
		{
			used.Destroy();
		}
		UsedList.Clear();
		foreach (MonsterDefenseItemIconBase free in FreeList)
		{
			free.Destroy();
		}
		FreeList.Clear();
		SourceItem = null;
		SourceActorUsed = false;
	}

	private AActor? CreateActor()
	{
		UUIItem? sourceItem = SourceItem;
		AActor val = ((sourceItem != null) ? ((UActorComponent)sourceItem).GetOwner() : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		if (!SourceActorUsed)
		{
			SourceActorUsed = true;
			return val;
		}
		return LguiUtil.Instance.DuplicateActor(val, (USceneComponent?)(object)SourceItem.GetParentAsUIItem());
	}

	public void PreHideAllIcon()
	{
		foreach (MonsterDefenseItemIconBase used in UsedList)
		{
			used.PreHide();
		}
	}
}
