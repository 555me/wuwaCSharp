using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class ConfigMarkItemView : MarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockSequence_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConfigMarkItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<AActor?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Expected Obj, but got Unknown
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConfigMarkItemView configMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				Awaiter val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f6;
					}
					UniTask task = configMarkItemView.LoadingPromise.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockSequence_003Ed__9>(ref val2, ref this);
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
				if (configMarkItemView.UnlockUiEffect == null)
				{
					val = configMarkItemView.LoadPrefabAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_Mark_Prefab_Effect"), configMarkItemView.RootItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CPlayUnlockSequence_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				goto IL_019e;
				IL_00f6:
				AUIBaseActor val3 = (AUIBaseActor)val.GetResult();
				UActorComponent componentByClass = ((AActor)val3).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				configMarkItemView.UnlockUiEffect = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
				UActorComponent componentByClass2 = ((AActor)val3).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass()));
				UUINiagara val4 = (UUINiagara)(object)((componentByClass2 is UUINiagara) ? componentByClass2 : null);
				if (val4 == null)
				{
					UUIItem attachUIChild = configMarkItemView.UnlockUiEffect.GetAttachUIChild(0);
					object obj;
					if (attachUIChild == null)
					{
						obj = null;
					}
					else
					{
						AActor owner = ((UActorComponent)attachUIChild).GetOwner();
						obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUINiagara.StaticClass())) : null);
					}
					val4 = (UUINiagara)((obj is UUINiagara) ? obj : null);
				}
				if (val4 != null)
				{
					CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = configMarkItemView.Holder;
					if (holder != null && holder.MapType == EMapType.WorldMap)
					{
						val4.bAdaptPosAndSizeChanged = false;
					}
					else
					{
						val4.bAdaptPosAndSizeChanged = true;
					}
				}
				goto IL_019e;
				IL_019e:
				configMarkItemView.LevelSequencer?.PlayLevelSequenceByName("Start");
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

	private UUIItem? UnlockUiEffect;

	private LevelSequencePlayer? LevelSequencer;

	public ConfigMarkItemView(ConfigMarkItem holder)
		: base(holder)
	{
	}

	protected override void OnDataInitialized(CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem holder)
	{
		if (LevelSequencer == null)
		{
			LevelSequencer = new LevelSequencePlayer(RootItem);
		}
	}

	public override void RegisterEvents()
	{
		Entity teleportEntity = GetTeleportEntity();
		if (teleportEntity != null)
		{
			EventSystem.Instance.AddWithTarget<int, bool>(teleportEntity, EEventName.OnSceneItemStateChange, OnEntityStateChange);
		}
		EventSystem.Instance.Add(EEventName.OnMarkItemShowStateChange, (Delegate)new Action<int>(OnMarkItemShowStateChange));
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			EventSystem.Instance.Add<int>(EEventName.WorldMapSubMapChangedFromUpdate, OnSubMapChanged);
		}
	}

	public override void UnRegisterEvents()
	{
		Entity teleportEntity = GetTeleportEntity();
		if (teleportEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(teleportEntity, EEventName.OnSceneItemStateChange, OnEntityStateChange);
		}
		EventSystem.Instance.Remove(EEventName.OnMarkItemShowStateChange, (Delegate)new Action<int>(OnMarkItemShowStateChange));
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			EventSystem.Instance.Remove<int>(EEventName.WorldMapSubMapChangedFromUpdate, OnSubMapChanged);
		}
	}

	private Entity? GetTeleportEntity()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!MapConfig.Instance.GetIsInstanceTeleporterExist(Holder.MarkId))
		{
			return null;
		}
		Nullable instEntityTeleportConfigById = MapConfig.Instance.GetInstEntityTeleportConfigById(Holder.MarkId);
		if (!instEntityTeleportConfigById.HasValue)
		{
			return null;
		}
		CreatureModel instance = CreatureModel.Instance;
		InstEntityTeleporter value = instEntityTeleportConfigById.Value;
		return (Entity?)(object)instance.GetEntityByPbDataId(value.EntityConfigId)?.Entity;
	}

	protected override void OnViewRefresh()
	{
		UpdateMultiMapFloorSelectState(isForceUpdate: true);
		(Holder as ConfigMarkItem).UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}

	public void UpdateMultiMapFloorSelectState(bool isForceUpdate = false)
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder == null || holder.MapType != EMapType.WorldMap || isForceUpdate)
		{
			ConfigMarkItem configMarkItem = Holder as ConfigMarkItem;
			bool isSelectThisFloor = configMarkItem.IsSelectThisFloor;
			configMarkItem.IsSelectThisFloor = configMarkItem.GetIsSelectThisFloor();
			if (isSelectThisFloor != configMarkItem.IsSelectThisFloor)
			{
				OnIconPathChanged(configMarkItem.IconPath);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockSequence_003Ed__9))]
	public override UniTask PlayUnlockSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockSequence_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockSequence_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (UnlockUiEffect != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(((UActorComponent)UnlockUiEffect).GetOwner(), true);
		}
		base.OnBeforeDestroy();
	}

	public override void OnIconPathChanged(string iconPath)
	{
		if (IsViewReady)
		{
			UUISprite sprite = GetSprite(1);
			LoadIcon(sprite, iconPath);
			MarkItemChildIconHandle.Update();
			MarkItemChildIconHandle.ApplyModified();
			MarkItemTopRightIconHandle.Update();
			MarkItemTopRightIconHandle.ApplyModified();
		}
	}

	public virtual void UpdateIcon()
	{
		string iconPath = Holder.IconPath;
		OnIconPathChanged(iconPath);
	}

	public override void RefreshGamePlayStateView()
	{
		UpdateIcon();
	}

	private void OnEntityStateChange(int stateId, bool _)
	{
		(Holder as ConfigMarkItem).UpdateIconPath();
		UpdateIcon();
	}

	private void OnMarkItemShowStateChange(int markId)
	{
		if (markId == Holder.MarkId)
		{
			UpdateIcon();
		}
	}

	protected virtual void OnSubMapChanged(int floorIndex)
	{
		(Holder as ConfigMarkItem)?.ChangeSubMap(floorIndex);
	}
}
