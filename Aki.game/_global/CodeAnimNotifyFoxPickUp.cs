using System;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

public class CodeAnimNotifyFoxPickUp(SpecialSkillAnimalFox specialSkill) : CodeAnimNotifyBase<SpecialSkillAnimalFox>(specialSkill)
{
	public const string EventName = "Fox.PickUp";

	private const int DELAY_CLOSED_MOUTH = 200;

	private const int OPERATION_FALLBACK_DELAY = 1000;

	private bool PickUpCloseMouth;

	private int MouthStateGeneration;

	private int LastOperationHandle;

	private int CurrentPickUpHandle;

	private readonly Queue<FoxPickUpOperation> PendingOperations = new Queue<FoxPickUpOperation>(4);

	private TimerHandle? OperationFallbackTimer;

	public override void OnNotify(FKuroCodeFunctionPayload payload)
	{
		ConsumePendingOperation(isFallback: false);
	}

	private void ConsumePendingOperation(bool isFallback)
	{
		if (PendingOperations.Empty)
		{
			return;
		}
		FoxPickUpOperation foxPickUpOperation = PendingOperations.Pop();
		if (foxPickUpOperation != null)
		{
			ClearOperationFallbackTimer();
			if (foxPickUpOperation.IsPickUp)
			{
				EquipPickUpDecoration(foxPickUpOperation.ItemId, foxPickUpOperation.KeepMouthClosed, foxPickUpOperation.PickUpHandle);
			}
			else
			{
				ClearPickUpDecoration(foxPickUpOperation.Handle, foxPickUpOperation.PickUpHandle);
			}
			StartOperationFallbackTimer();
		}
	}

	public void RequestPickUp(int itemId, bool keepMouthClosed = false)
	{
		if (itemId == 0)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxPickUp] RequestPickUp: ItemId无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		BaseTagComponent component = ownerEntity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxPickUp] RequestPickUp: BaseTagComponent缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.叼东西"];
		if (component.HasTag(num))
		{
			FoxPickUpOperation lastPendingOperation = GetLastPendingOperation();
			if (lastPendingOperation != null && lastPendingOperation.IsPickUp)
			{
				lastPendingOperation.ItemId = itemId;
				lastPendingOperation.KeepMouthClosed = keepMouthClosed;
				return;
			}
			BaseOutlookComponent obj = ownerEntity.GetComponent<CharacterOutlookComponent>() ?? ownerEntity.GetComponent<BaseOutlookComponent>();
			if (obj == null || obj.GetSpecialDecorationConfigId() != itemId || PickUpCloseMouth != keepMouthClosed)
			{
				EquipPickUpDecoration(itemId, keepMouthClosed, CurrentPickUpHandle = ++LastOperationHandle);
			}
		}
		else
		{
			int num2 = (CurrentPickUpHandle = ++LastOperationHandle);
			EnqueueOperation(new FoxPickUpOperation(num2, isPickUp: true, num2, itemId, keepMouthClosed));
			component.AddTag(num);
		}
	}

	public void RequestPutDown()
	{
		BaseTagComponent component = SpecialSkill.GetOwnerEntity().GetComponent<BaseTagComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxPickUp] RequestPutDown: BaseTagComponent缺失", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.叼东西"];
		if (component.HasTag(num))
		{
			EnqueueOperation(new FoxPickUpOperation(++LastOperationHandle, isPickUp: false, CurrentPickUpHandle, 0, PickUpCloseMouth));
			CurrentPickUpHandle = 0;
			component.RemoveTag(num);
		}
	}

	private void EnqueueOperation(FoxPickUpOperation operation)
	{
		PendingOperations.Push(operation);
		StartOperationFallbackTimer();
	}

	private void StartOperationFallbackTimer()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (OperationFallbackTimer == null && !PendingOperations.Empty)
		{
			OperationFallbackTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
			{
				OperationFallbackTimer = null;
				ConsumePendingOperation(isFallback: true);
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void ClearOperationFallbackTimer()
	{
		if (OperationFallbackTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(OperationFallbackTimer);
			OperationFallbackTimer = null;
		}
	}

	public void Clear()
	{
		ClearOperationFallbackTimer();
		PendingOperations.Clear();
		CurrentPickUpHandle = 0;
		MouthStateGeneration++;
	}

	private FoxPickUpOperation? GetLastPendingOperation()
	{
		if (PendingOperations.Empty)
		{
			return null;
		}
		return PendingOperations.Get(PendingOperations.Size - 1);
	}

	private void EquipPickUpDecoration(int decorationConfigId, bool keepMouthClosed, int pickUpHandle)
	{
		if (decorationConfigId == 0)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxPickUp] EquipPickUpDecoration: DecorationConfigId未设置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		BaseOutlookComponent baseOutlookComponent = ownerEntity.GetComponent<CharacterOutlookComponent>() ?? ownerEntity.GetComponent<BaseOutlookComponent>();
		if (baseOutlookComponent != null)
		{
			if (!baseOutlookComponent.SetSpecialDecoration(decorationConfigId))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("pickUpHandle", pickUpHandle);
				buffer[1] = ("decorationConfigId", decorationConfigId);
				instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxPickUp] EquipPickUpDecoration: SetSpecialDecoration失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PickUpCloseMouth = keepMouthClosed;
				ChangeMouthState(remove: false);
			}
		}
	}

	private void ChangeMouthState(bool remove)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		int gen = ++MouthStateGeneration;
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		BaseTagComponent tagComp = ownerEntity.GetComponent<BaseTagComponent>();
		int keepMouth = GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.状态.保持张嘴"];
		if (remove)
		{
			BaseTagComponent baseTagComponent = tagComp;
			if (baseTagComponent != null && baseTagComponent.HasTag(keepMouth))
			{
				tagComp.RemoveTag(keepMouth);
			}
			return;
		}
		BaseTagComponent baseTagComponent2 = tagComp;
		if (baseTagComponent2 == null || !baseTagComponent2.HasTag(keepMouth))
		{
			tagComp?.AddTag(keepMouth);
		}
		if (!PickUpCloseMouth)
		{
			return;
		}
		TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (gen == MouthStateGeneration)
			{
				BaseTagComponent baseTagComponent3 = tagComp;
				if (baseTagComponent3 != null && baseTagComponent3.HasTag(keepMouth))
				{
					tagComp.RemoveTag(keepMouth);
				}
			}
		}), 200f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearPickUpDecoration(int operationHandle, int pickUpHandle)
	{
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		(ownerEntity.GetComponent<CharacterOutlookComponent>() ?? ownerEntity.GetComponent<BaseOutlookComponent>())?.SetSpecialDecoration(0);
		ChangeMouthState(!PickUpCloseMouth);
	}
}
