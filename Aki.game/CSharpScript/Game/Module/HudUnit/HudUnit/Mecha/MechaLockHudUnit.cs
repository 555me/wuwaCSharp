using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class MechaLockHudUnit : MechaHudUnitBase
{
	private enum EChildType
	{
		PnlFrmLock,
		PnlSingleLock,
		PnlMultiLock,
		TexLockProgressLeft,
		TexLockProgressRight,
		AniSingleIn,
		AniSingleOut,
		AniMultiIn,
		AniMultiOut,
		AniSingle2Multi,
		AniMulti2Single,
		TexEmptyL,
		TexEmptyR,
		SprRingBar,
		TxtAmmoLevel,
		PnlCrosshairMid,
		AniLevel1,
		AniLevel2,
		AniLevel3,
		PnlProgress
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSingleCursor_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaLockHudUnit _003C_003E4__this;

		private MechaLockCursorItem _003CcursorItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaLockHudUnit mechaLockHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				UUIItem item = mechaLockHudUnit.GetItem(1);
				if (((item != null) ? ((UActorComponent)item).GetOwner() : null) != null)
				{
					_003CcursorItem_003E5__2 = new MechaLockCursorItem
					{
						SkipDestroyActor = true
					};
					UniTask val2 = _003CcursorItem_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSingleCursor_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				if (mechaLockHudUnit.IsDestroyOrDestroying)
				{
					_003CcursorItem_003E5__2.Destroy();
				}
				else
				{
					mechaLockHudUnit.SingleCursorItem = _003CcursorItem_003E5__2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcursorItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcursorItem_003E5__2 = null;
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
	private struct _003CNewCursor_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaLockHudUnit _003C_003E4__this;

		private MechaLockCursorItem _003CcursorItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaLockHudUnit mechaLockHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				UUIItem item = mechaLockHudUnit.GetItem(2);
				if (((item != null) ? ((UActorComponent)item).GetOwner() : null) != null)
				{
					AActor val2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)mechaLockHudUnit.GetRootItem());
					if (val2 != null)
					{
						_003CcursorItem_003E5__2 = new MechaLockCursorItem();
						UniTask val3 = _003CcursorItem_003E5__2.CreateByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCursor_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_00bc;
					}
				}
				goto end_IL_000e;
				IL_00bc:
				val.GetResult();
				if (mechaLockHudUnit.IsDestroyOrDestroying)
				{
					_003CcursorItem_003E5__2.Destroy();
				}
				else
				{
					mechaLockHudUnit.MultiCursorItems.Add(_003CcursorItem_003E5__2);
					if (!mechaLockHudUnit.OnCursorItemCanUse(_003CcursorItem_003E5__2))
					{
						mechaLockHudUnit.ItemsNotUse.Push(_003CcursorItem_003E5__2);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcursorItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcursorItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaLockHudUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaLockHudUnit mechaLockHudUnit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaLockHudUnit.AlwaysShowMidCursor = ConfigCommonParamById.GetBoolConfig("MechaSingleLockAlwaysShowCursor") ?? mechaLockHudUnit.AlwaysShowMidCursor;
					UniTask val = mechaLockHudUnit.CreateSingleCursor();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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

	private readonly int[] ModeAnimTypes = new int[4] { 5, 6, 7, 8 };

	private LockOnMode Mode = LockOnMode.Max;

	private MechaLockHudData? CustomData;

	private int CurrentLockLevel = -1;

	private bool IsMidCursorShow;

	private bool AlwaysShowMidCursor = true;

	private const float LOCK_PROGRESS_ALPHA_NORMAL = 1f;

	private const float LOCK_PROGRESS_ALPHA_SUBTITLE = 0.3f;

	private const float LOCK_PROGRESS_ALPHA_TRANSITION_TIME = 0.2f;

	private bool IsCombineButtonPress;

	private int? SoundEventHandle;

	private MechaLockCursorItem? SingleCursorItem;

	private readonly List<MechaLockCursorItem> MultiCursorItems = new List<MechaLockCursorItem>();

	private readonly Queue<MechaLockCursorItem> ItemsNotUse = new Queue<MechaLockCursorItem>(4);

	private readonly List<(int, string)> PendingAddEntity = new List<(int, string)>();

	private readonly Dictionary<int, List<MechaLockCursorItem>> Entity2CursorMap = new Dictionary<int, List<MechaLockCursorItem>>();

	private readonly FName NameFillAmount = FNameUtil.GetDynamicFName("Wipe").Value;

	private bool LockProgressVisible;

	private float LockProgressCurrentAlpha = 1f;

	private float LockProgressTargetAlpha = 1f;

	private int CurModeAnim = -1;

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(16);
		InitTweenAnim(17);
		InitTweenAnim(18);
		RegisterOnComplete(6, OnSingleOutAnimFinish);
		RegisterOnComplete(8, OnMultiOutAnimFinish);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshLockOnPercent();
		EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
	}

	protected override void OnInitData(MechaHudUnitDataBase? customData)
	{
		base.OnInitData(customData);
		if (customData is MechaLockHudData customData2)
		{
			CustomData = customData2;
		}
	}

	protected override void OnRefreshAll(bool force = false)
	{
		base.OnRefreshAll(force);
		RefreshLockProgressAlphaTarget();
		RefreshLockOnMode();
		RefreshSingleLock();
		RefreshMultiLock();
		RefreshLockLevel();
		RefreshMidCursorVisible();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (!GetActive())
		{
			return;
		}
		switch (Mode)
		{
		case LockOnMode.Single:
			SingleCursorItem?.RefreshPosition();
			break;
		case LockOnMode.Multi:
			foreach (KeyValuePair<int, List<MechaLockCursorItem>> item in Entity2CursorMap)
			{
				foreach (MechaLockCursorItem item2 in item.Value)
				{
					item2.RefreshPosition();
				}
			}
			RefreshLockOnPercent();
			TickLockProgressAlpha(delta);
			break;
		}
	}

	protected void RefreshLockOnMode()
	{
		LockOnMode mode = Mode;
		NormalMechaHudUnitData? data = Data;
		if (data == null || !data.IsForeground)
		{
			Mode = LockOnMode.Max;
		}
		else
		{
			NormalMechaHudUnitData? data2 = Data;
			if (data2 != null && data2.IsLongPressLock)
			{
				Mode = LockOnMode.Multi;
			}
			else
			{
				NormalMechaHudUnitData? data3 = Data;
				if (data3 != null && data3.IsTPSLock)
				{
					Mode = LockOnMode.Single;
				}
				else
				{
					Mode = LockOnMode.Max;
				}
			}
		}
		if (mode != Mode)
		{
			RefreshControlCameraByMoveAxis();
			PlayModeSwitchAnim(mode, Mode);
		}
	}

	private void PlayModeSwitchAnim(LockOnMode oldMode, LockOnMode newMode)
	{
		bool flag = oldMode != LockOnMode.Max;
		bool flag2 = newMode != LockOnMode.Max;
		int animType = -1;
		if (!flag & flag2)
		{
			animType = ((newMode == LockOnMode.Single) ? 5 : 7);
		}
		if (flag && !flag2)
		{
			animType = ((oldMode == LockOnMode.Single) ? 6 : 8);
		}
		if (flag & flag2)
		{
			animType = ((oldMode == LockOnMode.Single) ? 9 : 10);
		}
		PlayModeAnim(animType);
	}

	private void PlayModeAnim(int animType)
	{
		if (ListExtensions.IndexOf<int>((IReadOnlyList<int>)ModeAnimTypes, animType) >= 0)
		{
			StopAllModeAnim(animType);
		}
		if (animType == 10)
		{
			StopTweenAnim(9);
		}
		if (animType == 9)
		{
			StopTweenAnim(10);
		}
		PlayTweenAnim(animType);
		if (animType == 6 || animType == 8)
		{
			CurModeAnim = animType;
		}
	}

	private void StopAllModeAnim(int exceptAnimType = -1)
	{
		CurModeAnim = -1;
		int[] modeAnimTypes = ModeAnimTypes;
		foreach (int num in modeAnimTypes)
		{
			if (num != exceptAnimType && CheckIsPlaying(num))
			{
				ForceCompleteTweenAnim(num);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateSingleCursor_003Ed__32))]
	private UniTask CreateSingleCursor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSingleCursor_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSingleCursor_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSingleLock()
	{
		if (SingleCursorItem == null)
		{
			return;
		}
		if (Mode == LockOnMode.Single)
		{
			MechaLockHudData? customData = CustomData;
			if (customData != null && customData.TargetEntity?.Valid == true)
			{
				SingleCursorItem.SetTargetInfo(CustomData.TargetEntity, CustomData.TargetSocketName ?? "");
				return;
			}
		}
		SingleCursorItem.ClearTargetInfo();
	}

	private void RefreshLockLevel()
	{
		if (CustomData.LockLevel != CurrentLockLevel)
		{
			CurrentLockLevel = CustomData.LockLevel;
			if (CurrentLockLevel > 0)
			{
				PlayTweenAnim(16 + CurrentLockLevel - 1);
			}
		}
	}

	private void RefreshMidCursorVisible()
	{
		bool flag = false;
		if (Mode == LockOnMode.Single)
		{
			flag = AlwaysShowMidCursor || !HasSingleLockTarget();
		}
		IsMidCursorShow = flag;
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	private void RefreshMultiLock()
	{
		if (Mode != LockOnMode.Multi)
		{
			ClearAllMultiTargetInfo();
			CustomData.ClearAllFlag = false;
			CustomData.NewLockOnInfos.Clear();
			CustomData.ExpiredLockOnInfos.Clear();
			return;
		}
		if (CustomData.ClearAllFlag)
		{
			ClearAllMultiTargetInfo();
			CustomData.ClearAllFlag = false;
			CustomData.NewLockOnInfos.Clear();
			CustomData.ExpiredLockOnInfos.Clear();
			return;
		}
		foreach (var newLockOnInfo in CustomData.NewLockOnInfos)
		{
			AddLock(newLockOnInfo.Item1.Id, newLockOnInfo.Item2 ?? "");
		}
		foreach (var expiredLockOnInfo in CustomData.ExpiredLockOnInfos)
		{
			RemoveLock(expiredLockOnInfo.Item1, expiredLockOnInfo.Item2 ?? "");
		}
		CustomData.NewLockOnInfos.Clear();
		CustomData.ExpiredLockOnInfos.Clear();
	}

	protected void ClearAllMultiTargetInfo()
	{
		PendingAddEntity.Clear();
		foreach (KeyValuePair<int, List<MechaLockCursorItem>> item in Entity2CursorMap)
		{
			foreach (MechaLockCursorItem item2 in item.Value)
			{
				item2.ClearTargetInfo();
				ItemsNotUse.Push(item2);
			}
			item.Value.Clear();
		}
		Entity2CursorMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CNewCursor_003Ed__38))]
	protected UniTask NewCursor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewCursor_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewCursor_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool OnCursorItemCanUse(MechaLockCursorItem cursorItem)
	{
		while (PendingAddEntity.Count > 0)
		{
			(int, string) tuple = ListExtensions.Pop<(int, string)>((IList<(int, string)>)PendingAddEntity);
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(tuple.Item1);
			if (entityById != null && entityById.Valid)
			{
				AddLockImpl(cursorItem, entityById, tuple.Item2);
				return true;
			}
		}
		return false;
	}

	protected void RemoveLock(int entityId, string socketName)
	{
		if (IsItemInLock(entityId, socketName))
		{
			RemoveLockImpl(entityId, socketName);
		}
		if (IsItemInPendingLock(entityId, socketName) >= 0)
		{
			RemovePendingLock(entityId, socketName);
		}
	}

	protected void RemoveLockImpl(int entityId, string socketName)
	{
		List<MechaLockCursorItem> list = Entity2CursorMap[entityId];
		int num = -1;
		MechaLockCursorItem mechaLockCursorItem = null;
		foreach (MechaLockCursorItem item in list)
		{
			num++;
			EntityHandle? entity = item.Entity;
			if (entity != null && entity.Id == entityId && item.TargetSocketName == socketName)
			{
				item.ClearTargetInfo();
				mechaLockCursorItem = item;
				break;
			}
		}
		if (mechaLockCursorItem != null)
		{
			list.RemoveAt(num);
			if (list.Count <= 0)
			{
				Entity2CursorMap.Remove(entityId);
			}
			if (!OnCursorItemCanUse(mechaLockCursorItem))
			{
				ItemsNotUse.Push(mechaLockCursorItem);
			}
		}
	}

	protected void AddLock(int entityId, string socketName)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (IsItemInLock(entityId, socketName) || IsItemInPendingLock(entityId, socketName) >= 0)
		{
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById != null && entityById.Valid)
		{
			MechaLockCursorItem mechaLockCursorItem = default;
			ItemsNotUse.TryPop(ref mechaLockCursorItem);
			if (mechaLockCursorItem == null)
			{
				PendingAddEntity.Add((entityId, socketName));
				UniTaskExtensions.Forget(NewCursor());
			}
			else
			{
				AddLockImpl(mechaLockCursorItem, entityById, socketName);
			}
		}
	}

	protected void AddLockImpl(MechaLockCursorItem item, EntityHandle entity, string socketName)
	{
		item.SetTargetInfo(entity, socketName, "play_role_suikai_bat_attack05_em_ui_lockon");
		if (!Entity2CursorMap.ContainsKey(entity.Id))
		{
			Entity2CursorMap[entity.Id] = new List<MechaLockCursorItem>();
		}
		Entity2CursorMap[entity.Id].Add(item);
	}

	protected bool IsItemInLock(int entityId, string socketName)
	{
		if (!Entity2CursorMap.ContainsKey(entityId))
		{
			return false;
		}
		foreach (MechaLockCursorItem item in Entity2CursorMap[entityId])
		{
			if (item.TargetSocketName == socketName)
			{
				return true;
			}
		}
		return false;
	}

	protected int IsItemInPendingLock(int entityId, string socketName)
	{
		for (int i = 0; i < PendingAddEntity.Count; i++)
		{
			(int, string) tuple = PendingAddEntity[i];
			if (tuple.Item1 == entityId && tuple.Item2 == socketName)
			{
				return i;
			}
		}
		return -1;
	}

	protected void RemovePendingLock(int entityId, string socketName)
	{
		PendingAddEntity.Remove((entityId, socketName));
	}

	protected void RemovePendingLock(int index)
	{
		if (index < PendingAddEntity.Count && index >= 0)
		{
			PendingAddEntity.RemoveAt(index);
		}
	}

	private void RefreshLockOnPercent()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		float num = ((Mode != LockOnMode.Multi) ? 0f : (CustomData?.LockOnRemainingPercent ?? 0f));
		bool flag = num > 0f;
		UUITexture texture = GetTexture(3);
		UUITexture texture2 = GetTexture(4);
		UUITexture texture3 = GetTexture(11);
		UUITexture texture4 = GetTexture(12);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag);
		}
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(flag);
		}
		if (flag && !LockProgressVisible)
		{
			if (IsInFly())
			{
				StartLockStartAudio();
			}
			LockProgressCurrentAlpha = LockProgressTargetAlpha;
		}
		if (LockProgressVisible && !flag)
		{
			StopLockStartAudio();
			if (IsInFly())
			{
				AudioSystem.Instance.PostEvent("play_role_suikai_bat_em_ui_lockscreen_end", (AActor)(object)Global.BaseCharacter, (Nullable)null);
			}
		}
		LockProgressVisible = flag;
		if (flag)
		{
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(NameFillAmount, num);
			}
			if (texture2 != null)
			{
				((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(NameFillAmount, num);
			}
			ApplyLockProgressAlpha();
		}
	}

	private void StartLockStartAudio()
	{
		if (!SoundEventHandle.HasValue)
		{
			SoundEventHandle = AudioSystem.Instance.PostEvent("play_role_suikai_bat_em_ui_lockscreen_start", (AActor)(object)Global.BaseCharacter, (Nullable)null);
		}
	}

	private void StopLockStartAudio()
	{
		if (SoundEventHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(SoundEventHandle.Value, (EAudioActionType)0, (Nullable)null);
			SoundEventHandle = null;
		}
	}

	private void RefreshLockProgressAlphaTarget()
	{
		NormalMechaHudUnitData? data = Data;
		LockProgressTargetAlpha = ((data != null && data.IsLevelDSubtitleShowing) ? 0.3f : 1f);
	}

	private void TickLockProgressAlpha(float delta)
	{
		if (Math.Abs(LockProgressCurrentAlpha - LockProgressTargetAlpha) <= 0.001f)
		{
			ApplyLockProgressAlpha();
			return;
		}
		float num = 3.5f * delta;
		if (LockProgressCurrentAlpha < LockProgressTargetAlpha)
		{
			LockProgressCurrentAlpha = Math.Min(LockProgressCurrentAlpha + num, LockProgressTargetAlpha);
		}
		else
		{
			LockProgressCurrentAlpha = Math.Max(LockProgressCurrentAlpha - num, LockProgressTargetAlpha);
		}
		ApplyLockProgressAlpha();
	}

	private void ApplyLockProgressAlpha()
	{
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetAlpha(LockProgressCurrentAlpha);
		}
	}

	private void RefreshControlCameraByMoveAxis(bool forceClear = false)
	{
		bool flag = Mode == LockOnMode.Multi && IsCombineButtonPress && !forceClear;
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (gamepadData != null)
		{
			gamepadData.ControlCameraByMoveAxis = flag;
			float num = ConfigCommonParamById.GetFloatConfig("MechaLockCameraControlScale") ?? 0.7f;
			gamepadData.ControlCameraByMoveAxisScale = (flag ? num : 1f);
			gamepadData.ControlCameraByMoveAxisXUseRevert = flag && GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.HorizontalViewRevert) == 1;
			gamepadData.ControlCameraByMoveAxisYUseRevert = flag && GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.VerticalViewRevert) == 1;
		}
	}

	private void OnInputCombineButton(bool isPress)
	{
		if (Info.Instance.IsInGamepad())
		{
			IsCombineButtonPress = isPress;
			RefreshControlCameraByMoveAxis();
		}
	}

	private bool IsInFly()
	{
		NormalMechaHudUnitData? data = Data;
		if (data == null || data.MoveState != EMechaMoveState.FocusFly)
		{
			NormalMechaHudUnitData? data2 = Data;
			if (data2 == null)
			{
				return false;
			}
			return data2.MoveState == EMechaMoveState.JetFly;
		}
		return true;
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		LockProgressVisible = false;
		LockProgressCurrentAlpha = 1f;
		LockProgressTargetAlpha = 1f;
		ApplyLockProgressAlpha();
		SingleCursorItem?.ClearTargetInfo();
		ClearAllMultiTargetInfo();
		StopLockStartAudio();
		RefreshControlCameraByMoveAxis(forceClear: true);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		SingleCursorItem?.Destroy();
		SingleCursorItem = null;
		foreach (MechaLockCursorItem multiCursorItem in MultiCursorItems)
		{
			multiCursorItem.Destroy();
		}
		foreach (KeyValuePair<int, List<MechaLockCursorItem>> item in Entity2CursorMap)
		{
			item.Value.Clear();
		}
		Entity2CursorMap.Clear();
		PendingAddEntity.Clear();
		ItemsNotUse.Clear();
		MultiCursorItems.Clear();
		EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
		RefreshControlCameraByMoveAxis(forceClear: true);
		StopLockStartAudio();
	}

	public override void OnRefreshVisible()
	{
		TargetVisible = (Mode != LockOnMode.Max || CurModeAnim != -1) && Data.ShouldHudVisible;
	}

	protected bool HasMutiLockTarget()
	{
		if (PendingAddEntity.Count <= 0)
		{
			return Entity2CursorMap.Count > 0;
		}
		return true;
	}

	protected bool HasSingleLockTarget()
	{
		return SingleCursorItem?.HasTarget() ?? false;
	}

	protected void OnSingleOutAnimFinish()
	{
		if (CurModeAnim == 6)
		{
			CurModeAnim = -1;
			RefreshVisible();
		}
	}

	protected void OnMultiOutAnimFinish()
	{
		if (CurModeAnim == 8)
		{
			CurModeAnim = -1;
			RefreshVisible();
		}
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		PlayModeAnim((Mode == LockOnMode.Single) ? 5 : 7);
	}

	public MechaLockHudUnit()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
	}
}
