using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RoverlikeMonsterCursorHandle : MonsterCursorHandle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndActivateBossCursor_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeMonsterCursorHandle _003C_003E4__this;

		public EntityHandle handle;

		private Awaiter<RoverlikeBossCursorUnit?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeMonsterCursorHandle roverlikeMonsterCursorHandle = _003C_003E4__this;
			try
			{
				Awaiter<RoverlikeBossCursorUnit> val;
				if (num != 0)
				{
					val = roverlikeMonsterCursorHandle.NewHudUnit<RoverlikeBossCursorUnit>(typeof(RoverlikeBossCursorUnit), "UiItem_Rogue36MonsterPos").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoverlikeBossCursorUnit>, _003CLoadAndActivateBossCursor_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoverlikeBossCursorUnit result = val.GetResult();
				if (result != null)
				{
					if (roverlikeMonsterCursorHandle.BossEntityHandleSet.Contains(handle))
					{
						result.Activate(handle);
						roverlikeMonsterCursorHandle.BossCursorMap[handle.Id] = result;
					}
					else
					{
						result.Deactivate();
						roverlikeMonsterCursorHandle.BossCursorList.Add(result);
					}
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
	private struct _003CLoadBossCursorUnit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeMonsterCursorHandle _003C_003E4__this;

		private Awaiter<RoverlikeBossCursorUnit?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeMonsterCursorHandle roverlikeMonsterCursorHandle = _003C_003E4__this;
			try
			{
				Awaiter<RoverlikeBossCursorUnit> val;
				if (num != 0)
				{
					val = roverlikeMonsterCursorHandle.NewHudUnit<RoverlikeBossCursorUnit>(typeof(RoverlikeBossCursorUnit), "UiItem_Rogue36MonsterPos").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RoverlikeBossCursorUnit>, _003CLoadBossCursorUnit_003Ed__5>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoverlikeBossCursorUnit result = val.GetResult();
				if (result != null)
				{
					result.Deactivate();
					roverlikeMonsterCursorHandle.BossCursorList.Add(result);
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

	private readonly List<RoverlikeBossCursorUnit> BossCursorList = new List<RoverlikeBossCursorUnit>();

	private readonly HashSet<EntityHandle> BossEntityHandleSet = new HashSet<EntityHandle>();

	private readonly Dictionary<int, RoverlikeBossCursorUnit> BossCursorMap = new Dictionary<int, RoverlikeBossCursorUnit>();

	protected override void InitializeMonsterCursor()
	{
		MonsterCursorMaxCount = 6;
		base.InitializeMonsterCursor();
		for (int i = 0; i < 2; i++)
		{
			NewBossCursor();
		}
	}

	private void NewBossCursor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(LoadBossCursorUnit());
	}

	[AsyncStateMachine(typeof(_003CLoadBossCursorUnit_003Ed__5))]
	private UniTask LoadBossCursorUnit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBossCursorUnit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBossCursorUnit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshPlayerEntityTag(EntityHandle playerEntity)
	{
		BaseTagComponent component = ((Entity)playerEntity.Entity).GetComponent<BaseTagComponent>();
		IsPlayerEnterFight = component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
		HasHideCursorTag = false;
	}

	protected override void ListenPlayerEntityTag(EntityHandle playerEntity)
	{
		RemoveTagTask();
		BaseTagComponent component = ((Entity)playerEntity.Entity).GetComponent<BaseTagComponent>();
		EnterFightTask = component.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight, MonsterCursorHandle.ListenTagStat);
	}

	protected override void TryAddEntity(EntityHandle handle)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		base.TryAddEntity(handle);
		Nullable monsterMatchType = GetMonsterMatchType((Entity)(object)handle.Entity);
		if (!monsterMatchType.HasValue)
		{
			return;
		}
		BaseTagComponent component = ((Entity)handle.Entity).GetComponent<BaseTagComponent>();
		if ((component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["怪物.common.怪物类型.召唤物.角色召唤物"])) && monsterMatchType >= 2 && monsterMatchType <= 3)
		{
			BossEntityHandleSet.Add(handle);
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, OnRemoveEntity);
			if (BossCursorList.Count > 0)
			{
				int index = BossCursorList.Count - 1;
				RoverlikeBossCursorUnit roverlikeBossCursorUnit = BossCursorList[index];
				BossCursorList.RemoveAt(index);
				roverlikeBossCursorUnit.Activate(handle);
				BossCursorMap[handle.Id] = roverlikeBossCursorUnit;
			}
			else
			{
				UniTaskExtensions.Forget(LoadAndActivateBossCursor(handle));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadAndActivateBossCursor_003Ed__9))]
	private UniTask LoadAndActivateBossCursor(EntityHandle handle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAndActivateBossCursor_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.handle = handle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAndActivateBossCursor_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private Nullable GetMonsterMatchType(Entity entity)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if (!ObjectSystem.Instance.IsValid((ObjectBase)(object)entity))
		{
			return null;
		}
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		BaseInfoComponent? baseInfo = component.GetBaseInfo();
		if (baseInfo != null)
		{
			IEntityCategory category = baseInfo.Category;
			if ((int)((category != null) ? category.MainType : ((Nullable)null)).GetValueOrDefault() == 4)
			{
				if (CampUtils.GetCampRelationship(component.GetEntityCamp(), ECamp.Player) != ERelation.Enemy)
				{
					return null;
				}
				return component.GetMonsterMatchType();
			}
		}
		return null;
	}

	protected override void TryRemoveEntity(EntityHandle handle)
	{
		base.TryRemoveEntity(handle);
		if (BossEntityHandleSet.Contains(handle))
		{
			BossEntityHandleSet.Remove(handle);
			EventSystem.Instance.RemoveWithTargetUseKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, OnRemoveEntity);
			if (BossCursorMap.TryGetValue(handle.Id, out RoverlikeBossCursorUnit value))
			{
				value.Deactivate();
				BossCursorList.Add(value);
				BossCursorMap.Remove(handle.Id);
			}
		}
	}

	protected override bool CanAdd(Entity entity)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterMatchType = GetMonsterMatchType(entity);
		if (!monsterMatchType.HasValue)
		{
			return false;
		}
		if (monsterMatchType >= 0)
		{
			return monsterMatchType <= 1;
		}
		return false;
	}
}
