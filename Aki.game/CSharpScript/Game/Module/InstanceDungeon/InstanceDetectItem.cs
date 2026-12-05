using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDetectItem : UiPanelBase, IDynamicScrollItem<InstanceDetectionDynamicData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDetectItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDetectItem instanceDetectItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d7;
					}
					val2 = instanceDetectItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = instanceDetectItem.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
				val.GetResult();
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
	private struct _003CInitChildItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDetectItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDetectItem instanceDetectItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					instanceDetectItem.InstanceSeriesItem = new InstanceSeriesItem();
					instanceDetectItem.InstanceSeriesItem.OpenParam = instanceDetectItem.ParentModel;
					instanceDetectItem.InstanceItem = new InstanceItem();
					instanceDetectItem.InstanceItem.OpenParam = instanceDetectItem.ParentModel;
					instanceDetectItem.LockInstanceSeriesItem = new InstanceSeriesItem();
					instanceDetectItem.LockInstanceSeriesItem.OpenParam = instanceDetectItem.ParentModel;
					instanceDetectItem.LockInstanceItem = new InstanceItem();
					instanceDetectItem.LockInstanceItem.OpenParam = instanceDetectItem.ParentModel;
					instanceDetectItem.AddChild(instanceDetectItem.InstanceItem);
					instanceDetectItem.AddChild(instanceDetectItem.InstanceSeriesItem);
					instanceDetectItem.AddChild(instanceDetectItem.LockInstanceSeriesItem);
					instanceDetectItem.AddChild(instanceDetectItem.LockInstanceItem);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						instanceDetectItem.InstanceSeriesItem.CreateByActorAsync(((UActorComponent)instanceDetectItem.GetItem(0)).GetOwner()),
						instanceDetectItem.InstanceItem.CreateByActorAsync(((UActorComponent)instanceDetectItem.GetItem(1)).GetOwner()),
						instanceDetectItem.LockInstanceSeriesItem.CreateByActorAsync(((UActorComponent)instanceDetectItem.GetItem(2)).GetOwner()),
						instanceDetectItem.LockInstanceItem.CreateByActorAsync(((UActorComponent)instanceDetectItem.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__16>(ref val2, ref this);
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
				((UUIItem)instanceDetectItem.GetText(4)).SetUIActive(false);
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

	protected InstanceDetectionDynamicData? Data;

	private InstanceSeriesItem? InstanceSeriesItem;

	private InstanceItem? InstanceItem;

	private InstanceSeriesItem? LockInstanceSeriesItem;

	private InstanceItem? LockInstanceItem;

	private Action<int, UUIExtendToggle, bool>? OnSeriesCallback;

	private Action<int, UUIExtendToggle, InstanceDetectionDynamicData?>? OnInstanceCallback;

	private Func<int, bool>? InstanceCanExecuteChange;

	private TInstanceSubtitleTextIdGetter? InstanceSubtitleTextIdGetter;

	private TInstanceSubtitleArgsGetter? InstanceSubtitleArgsGetter;

	private TInstanceCheckFinishedGetter? InstanceCheckFinishedGetter;

	private Func<int, string?>? InstanceIconRightPathGetter;

	private Func<int, bool>? CanShowRedDot;

	private InstanceDungeonViewModelBase? ParentModel;

	public int InstanceId => Data.InstanceGirdId;

	[AsyncStateMachine(typeof(_003CInit_003Ed__14))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as InstanceDungeonViewModelBase;
		int num = 5;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__16))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor GetUsingItem(InstanceDetectionDynamicData data)
	{
		if (data.ExtraType == EInstanceDetectionExtraType.TextOnly)
		{
			AActor owner = ((UActorComponent)GetText(4)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		bool flag = !InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(data.InstanceGirdId);
		if (data.InstanceSeriesTitle != 0)
		{
			AActor owner2 = ((UActorComponent)(flag ? GetItem(0) : GetItem(2))).GetOwner();
			return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		}
		AActor owner3 = ((UActorComponent)(flag ? GetItem(1) : GetItem(3))).GetOwner();
		return (AUIBaseActor)(object)((owner3 is AUIBaseActor) ? owner3 : null);
	}

	public void Update(InstanceDetectionDynamicData data, int index)
	{
		Data = data;
		if (UpdateExtraType(data))
		{
			return;
		}
		BindAllInstanceDetectGetter(data.InstanceGirdId);
		bool instanceItemLockStateGetter = InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(data.InstanceGirdId);
		InstanceSeriesItem instanceSeriesItem = InstanceSeriesItem;
		InstanceItem instanceItem = InstanceItem;
		InstanceSeriesItem.SetUiActive(!instanceItemLockStateGetter);
		InstanceItem.SetUiActive(!instanceItemLockStateGetter);
		LockInstanceSeriesItem.SetUiActive(instanceItemLockStateGetter);
		LockInstanceItem.SetUiActive(instanceItemLockStateGetter);
		if (instanceItemLockStateGetter)
		{
			instanceItem = LockInstanceItem;
			instanceSeriesItem = LockInstanceSeriesItem;
		}
		if (data.InstanceSeriesTitle != 0)
		{
			instanceItem.SetUiActive(visibility: false);
			instanceSeriesItem.SetUiActive(visibility: true);
			instanceSeriesItem.CurrentData = data;
			instanceSeriesItem.BindCanShowRedDot(CanShowRedDot);
			if (instanceSeriesItem != null)
			{
				UpdateInstanceSeriesItemGetter(instanceSeriesItem, data.InstanceGirdId);
			}
			if (InstanceIconRightPathGetter != null)
			{
				instanceSeriesItem.IconRightPath = InstanceIconRightPathGetter(data.InstanceGirdId);
			}
			if (!data.IsOnlyOneGrid)
			{
				instanceSeriesItem.BindClickCallback(OnSeriesCallback);
				instanceSeriesItem.Update(data.InstanceSeriesTitle, data.IsSelect);
			}
			else
			{
				instanceSeriesItem.BindClickCallbackOnlyOneGrid(OnInstanceCallback);
				instanceSeriesItem.Update(data.InstanceGirdId, data.IsSelect, isOnlyOneGrid: true);
			}
		}
		else
		{
			instanceSeriesItem.SetUiActive(visibility: false);
			instanceItem.SetUiActive(visibility: true);
			instanceItem.BindClickCallback(OnInstanceCallback);
			instanceItem.BindCanExecuteChange(InstanceCanExecuteChange);
			instanceItem.Update(data.InstanceGirdId, data.IsSelect, data.IsShow);
		}
	}

	private bool UpdateExtraType(InstanceDetectionDynamicData data)
	{
		if (data.ExtraType == EInstanceDetectionExtraType.None)
		{
			return false;
		}
		if (data.ExtraType == EInstanceDetectionExtraType.TextOnly)
		{
			InstanceSeriesItem.SetUiActive(visibility: false);
			InstanceItem.SetUiActive(visibility: false);
			LockInstanceSeriesItem.SetUiActive(visibility: false);
			LockInstanceItem.SetUiActive(visibility: false);
			UUIText text = GetText(4);
			LguiUtil.Instance.SetLocalTextNew(text, data.ExtraText);
			((UUIItem)text).SetUIActive(true);
		}
		return true;
	}

	public void UpdateSelf()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		InstanceDetectionDynamicData data = Data;
		bool instanceItemLockStateGetter = InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(data.InstanceGirdId);
		InstanceSeriesItem?.SetUiActive(!instanceItemLockStateGetter);
		LockInstanceSeriesItem?.SetUiActive(instanceItemLockStateGetter);
		InstanceSeriesItem instanceSeriesItem = InstanceSeriesItem;
		if (instanceItemLockStateGetter)
		{
			instanceSeriesItem = LockInstanceSeriesItem;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(data.InstanceGirdId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText uiText = instanceSeriesItem?.GetTitleText();
		InstanceDungeon value = config.Value;
		instance.SetLocalTextNew(uiText, value.MapName);
		if (instanceSeriesItem != null)
		{
			UpdateInstanceSeriesItemGetter(instanceSeriesItem, data.InstanceGirdId);
		}
		instanceSeriesItem.RefreshSubtitleByIdAndArgs();
	}

	private void BindAllInstanceDetectGetter(int instanceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		InstanceDetectItemGetterData value = null;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value2 = config.Value;
			EDungeonSubType instSubType = (EDungeonSubType)value2.InstSubType;
			InstanceDungeonMapDefine.InstanceDetectItemGetterDataMap.TryGetValue(instSubType, out value);
		}
		BindSubtitleTextIdGetter(value?.SubtitleTextIdGetter);
		BindSubtitleArgsGetter(value?.SubtitleArgsGetter);
		BindInstanceCheckFinishedGetter(value?.CheckFinishedGetter);
	}

	private void UpdateInstanceSeriesItemGetter(InstanceSeriesItem instanceSeriesItem, int instanceId)
	{
		instanceSeriesItem.SubtitleTextId = InstanceSubtitleTextIdGetter?.Invoke(instanceId);
		instanceSeriesItem.SubtitleTextArgs = InstanceSubtitleArgsGetter?.Invoke(instanceId);
		instanceSeriesItem.RefreshSubtitleByIdAndArgs();
		instanceSeriesItem.HasOverrideFinishState = InstanceCheckFinishedGetter != null;
		if (InstanceCheckFinishedGetter != null)
		{
			instanceSeriesItem.OverrideFinishState = InstanceCheckFinishedGetter(instanceId);
		}
	}

	public void UpdateSelfByText(string text)
	{
		InstanceDetectionDynamicData data = Data;
		bool instanceItemLockStateGetter = InstanceDungeonEntranceController.Instance.GetInstanceItemLockStateGetter(data.InstanceGirdId);
		InstanceSeriesItem?.SetUiActive(!instanceItemLockStateGetter);
		LockInstanceSeriesItem?.SetUiActive(instanceItemLockStateGetter);
		if (instanceItemLockStateGetter)
		{
			LockInstanceSeriesItem?.UpdateSubtitleByText(text);
		}
	}

	public UUIText GetActiveNameText()
	{
		if (InstanceSeriesItem.IsUiActiveInHierarchy())
		{
			return InstanceSeriesItem.GetTitleText();
		}
		if (InstanceItem.IsUiActiveInHierarchy())
		{
			return InstanceItem.GetTitleText();
		}
		if (LockInstanceSeriesItem.IsUiActiveInHierarchy())
		{
			return LockInstanceSeriesItem.GetTitleText();
		}
		return LockInstanceItem.GetTitleText();
	}

	public void BindClickSeriesCallback(Action<int, UUIExtendToggle, bool> onClickCallback)
	{
		OnSeriesCallback = onClickCallback;
	}

	public void BindClickInstanceCallback(Action<int, UUIExtendToggle, InstanceDetectionDynamicData?> onClickCallback)
	{
		OnInstanceCallback = onClickCallback;
	}

	public void BindCanExecuteChange(Func<int, bool> canExecuteChange)
	{
		InstanceCanExecuteChange = canExecuteChange;
	}

	public void BindSubtitleTextIdGetter(TInstanceSubtitleTextIdGetter? getter)
	{
		InstanceSubtitleTextIdGetter = getter;
	}

	public void BindSubtitleArgsGetter(TInstanceSubtitleArgsGetter? getter)
	{
		InstanceSubtitleArgsGetter = getter;
	}

	public void BindInstanceCheckFinishedGetter(TInstanceCheckFinishedGetter? getter)
	{
		InstanceCheckFinishedGetter = getter;
	}

	public void BindCanShowRedDot(Func<int, bool> getter)
	{
		CanShowRedDot = getter;
	}

	public void BindIconRightPathGetter(Func<int, string?>? getter)
	{
		InstanceIconRightPathGetter = getter;
	}

	public void ClearItem()
	{
		Destroy();
	}

	public UUIExtendToggle? GetExtendToggleForGuide()
	{
		if (!InstanceItem.GetActive())
		{
			Log.Instance.Warn((ELogModule)50, (ELogAuthor)16, "聚焦引导索引到了副本标题, 检查extraParam字段是否配置错误", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return InstanceItem.ExtendToggle;
	}
}
