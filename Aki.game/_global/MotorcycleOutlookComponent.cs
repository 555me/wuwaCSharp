using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

public class MotorcycleOutlookComponent : BaseOutlookComponent
{
	protected class StickerParams
	{
		public int StickerId;

		public int PdHandle;

		public StickerParams(int inStickerId, int inPdHandle = 0)
		{
			StickerId = inStickerId;
			PdHandle = inPdHandle;
		}
	}

	private const int SOAR_WING_INDEX = 101;

	private const int SOAR_WING_ID = 800001;

	private const long SOAR_WING_HIDE_DELAY = 1200L;

	private int MotorWingId = 800001;

	protected BaseTagComponent? TagComp;

	protected CharRenderingComponent? CharRenderComp;

	protected List<StickerParams> CurrentStickers = new List<StickerParams>();

	protected DecorationItem? SoarWingDecoration;

	private TimerHandle? DisableSoarWingTimer;

	private readonly HashSet<int> SoarWingVisibleTags = new HashSet<int>();

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	private void OnSoarTagChanged(int tagId, bool tagExist)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		if (tagExist)
		{
			if (SoarWingVisibleTags.Contains(tagId))
			{
				return;
			}
			SoarWingVisibleTags.Add(tagId);
		}
		else
		{
			if (!SoarWingVisibleTags.Contains(tagId))
			{
				return;
			}
			SoarWingVisibleTags.Remove(tagId);
		}
		if (SoarWingDecoration == null || !(tagExist ? (SoarWingVisibleTags.Count == 1) : (SoarWingVisibleTags.Count == 0)))
		{
			return;
		}
		if (DisableSoarWingTimer != null)
		{
			TimerSystem.Instance.Remove(DisableSoarWingTimer);
			DisableSoarWingTimer = null;
		}
		if (tagExist)
		{
			USkeletalMeshComponent? meshComp = SoarWingDecoration.MeshComp;
			if (meshComp != null)
			{
				UAnimInstance animInstance = meshComp.GetAnimInstance();
				if (animInstance != null)
				{
					animInstance.SyncAnimStates((UAnimInstance)null);
				}
			}
			SoarWingDecoration.SetVisible(visible: true, "Motorcycle.OnSoarTagExist true");
			return;
		}
		DisableSoarWingTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (SoarWingVisibleTags.Count > 0)
			{
				Log.Instance.Error((ELogModule)84, (ELogAuthor)6, "[Decoration][Motor] 不可以隐藏翱翔翼", new ReadOnlySpan<(string, object)>(("tags", (object)JsonSerializer.Serialize(SoarWingVisibleTags))));
			}
			else
			{
				Log.Instance.Warn((ELogModule)84, (ELogAuthor)6, "[Decoration][Motor] 翱翔翼由计时器触发了隐藏", default(ReadOnlySpan<(string, object)>));
				SoarWingDecoration.SetVisible(visible: false, "Motorcycle.OnSoarTagExist false");
			}
		}), 1200f, (Stat)null, (string)null, true, 1f);
	}

	private void OnVehicleEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (byChangeRole)
		{
			return;
		}
		if (SoarWingVisibleTags.Count > 0)
		{
			DecorationItem? soarWingDecoration = SoarWingDecoration;
			if (soarWingDecoration != null)
			{
				USkeletalMeshComponent? meshComp = soarWingDecoration.MeshComp;
				if (meshComp != null)
				{
					UAnimInstance animInstance = meshComp.GetAnimInstance();
					if (animInstance != null)
					{
						animInstance.SyncAnimStates((UAnimInstance)null);
					}
				}
			}
			SoarWingDecoration?.SetVisible(visible: true, "Motorcycle.OnVehicleEntered true");
		}
		else
		{
			SoarWingDecoration?.SetVisible(visible: false, "Motorcycle.OnVehicleEntered false");
		}
	}

	protected override bool OnStart()
	{
		VehicleActorComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			SkelMeshComp = ((ACharacter)component.Actor).Mesh;
			CharRenderComp = component.Actor.CharRenderingComponent;
			Log.Instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] EquipMotor OnStart", default(ReadOnlySpan<(string, object)>));
			InitMotorWingId();
			EquipMotor(component.CreatureData.MotorOutlookInfo);
		}
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleEntered);
		return true;
	}

	private void InitMotorWingId()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		if (component?.CreatureData.MotorOutlookInfo != null)
		{
			Nullable config = ConfigMotorFrameById.GetConfig(component.CreatureData.MotorOutlookInfo.FrameEquipped, true);
			if (config.HasValue)
			{
				MotorFrame value = config.Value;
				MotorWingId = value.Wing;
				return;
			}
		}
		MotorWingId = 800001;
		Log instance = Log.Instance;
		int? num;
		if (component == null)
		{
			num = null;
		}
		else
		{
			MotorOutlookEquippedPb? motorOutlookInfo = component.CreatureData.MotorOutlookInfo;
			num = ((motorOutlookInfo != null) ? new int?(motorOutlookInfo.FrameEquipped) : ((int?)null));
		}
		(string, object) reference = ("Frame", num);
		instance.Warn((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] 初始化摩托翱翔翼失败，使用默认ID", new ReadOnlySpan<(string, object)>(in reference));
	}

	protected override bool OnEnd()
	{
		if (SkelMeshComp != null)
		{
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnSoarTagChanged);
			TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.外观状态.显示翱翔翼"], OnSoarTagChanged);
		}
		if (DisableSoarWingTimer != null)
		{
			TimerSystem.Instance.Remove(DisableSoarWingTimer);
			DisableSoarWingTimer = null;
		}
		SoarWingVisibleTags.Clear();
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleEntered);
		return true;
	}

	protected override void OnActivate()
	{
		SoarWingVisibleTags.Clear();
		if (DisableSoarWingTimer != null)
		{
			TimerSystem.Instance.Remove(DisableSoarWingTimer);
			DisableSoarWingTimer = null;
		}
		if (SkelMeshComp == null)
		{
			return;
		}
		SoarWingDecoration = CreateDecorationItem(SkelMeshComp, 101, alwaysUpdate: false, needDelayShow: true);
		SoarWingDecoration.SetDecorationId(MotorWingId);
		if (TagComp == null)
		{
			return;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]))
		{
			SoarWingVisibleTags.Add(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]);
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.外观状态.显示翱翔翼"]))
		{
			SoarWingVisibleTags.Add(GameplayTagDefine.EGameplayTagId["载具.摩托.外观状态.显示翱翔翼"]);
		}
		if (SoarWingVisibleTags.Count > 0)
		{
			USkeletalMeshComponent? meshComp = SoarWingDecoration.MeshComp;
			if (meshComp != null)
			{
				UAnimInstance animInstance = meshComp.GetAnimInstance();
				if (animInstance != null)
				{
					animInstance.SyncAnimStates((UAnimInstance)null);
				}
			}
			SoarWingDecoration.SetVisible(visible: true, "Motorcycle.OnActivate true");
		}
		else
		{
			SoarWingDecoration.SetVisible(visible: false, "Motorcycle.OnActivate false");
		}
		TagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnSoarTagChanged);
		TagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.外观状态.显示翱翔翼"], OnSoarTagChanged);
	}

	public bool EquipMotor(MotorOutlookEquippedPb? equippedPd)
	{
		EquipDecoration((equippedPd != null) ? new List<int>((IEnumerable<int>)equippedPd.DecorationsEquipped) : null);
		return EquipMotorSticker((equippedPd != null) ? new List<int>((IEnumerable<int>)equippedPd.StickerEquipped) : null);
	}

	protected override void AddRenderMesh(DecorationItem item)
	{
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (component != null && item.MeshComp != null)
		{
			component.Actor.CharRenderingComponent.AddComponent(((UnrealUObject)item.MeshComp).GetName(), (UMeshComponent)(object)item.MeshComp);
		}
		MotorcycleActorComponent component2 = ((EntityComponent)this).Entity.GetComponent<MotorcycleActorComponent>();
		if (component2 != null && item.MeshComp != null)
		{
			component2.VehicleOwner.CharRenderingComponent.AddComponent(((UnrealUObject)item.MeshComp).GetName(), (UMeshComponent)(object)item.MeshComp);
		}
	}

	protected override int? GetDecorationModelId(int decorationId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMotorDecorationsById.GetConfig(decorationId, true);
		if (!config.HasValue)
		{
			return null;
		}
		MotorDecorations valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.ModelId;
	}

	public override int GetSkinId()
	{
		return ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>()?.CreatureData.GetSkinId() ?? 0;
	}

	public bool EquipMotorSticker(List<int>? stickerIds)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = stickerIds ?? new List<int>();
		Log.Instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] Equip MotorStickers", new ReadOnlySpan<(string, object)>(("length", (object)list.Count)));
		for (int i = 0; i < list.Count; i++)
		{
			if (CurrentStickers.Count <= i)
			{
				CurrentStickers.Add(new StickerParams(0));
			}
			StickerParams stickerParams = CurrentStickers[i];
			int num = list[i];
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Index", i);
			buffer[1] = ("From", stickerParams.StickerId);
			buffer[2] = ("To", num);
			instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] Equip MotorSticker", (ReadOnlySpan<(string, object)>)buffer);
			if (stickerParams.StickerId == num)
			{
				continue;
			}
			if (stickerParams.PdHandle != 0)
			{
				CharRenderComp?.RemoveMaterialControllerData(stickerParams.PdHandle);
				stickerParams.PdHandle = 0;
			}
			stickerParams.StickerId = num;
			if (num == 0)
			{
				continue;
			}
			Nullable config = ConfigMotorStickerById.GetConfig(num, true);
			object obj;
			MotorSticker val;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				val = config.GetValueOrDefault();
				obj = val.MaterialDA;
			}
			if (obj != null)
			{
				ResourceSystem instance2 = ResourceSystem.Instance;
				val = config.Value;
				PD_CharacterControllerData_C pD_CharacterControllerData_C = instance2.Load<PD_CharacterControllerData_C>(val.MaterialDA, "js_undefined");
				if (pD_CharacterControllerData_C != null)
				{
					stickerParams.PdHandle = CharRenderComp?.AddMaterialControllerData((UObject?)(object)pD_CharacterControllerData_C) ?? 0;
					continue;
				}
				Log instance3 = Log.Instance;
				object item;
				if (!config.HasValue)
				{
					item = null;
				}
				else
				{
					val = config.GetValueOrDefault();
					item = val.MaterialDA;
				}
				(string, object) reference = ("Path", item);
				instance3.Warn((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] Motor CharCtrl not found.", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				Log.Instance.Warn((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] Motor stickerId not found.", new ReadOnlySpan<(string, object)>(("Id", (object)num)));
			}
		}
		for (int j = list.Count; j < CurrentStickers.Count; j++)
		{
			Log.Instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration][Motor] EquipMotor Clear", new ReadOnlySpan<(string, object)>(("Index", (object)j)));
			StickerParams stickerParams2 = CurrentStickers[j];
			if (stickerParams2.PdHandle != 0)
			{
				CharRenderComp?.RemoveMaterialControllerData(stickerParams2.PdHandle);
				stickerParams2.PdHandle = 0;
			}
			stickerParams2.StickerId = 0;
		}
		return true;
	}

	public void DisableSoarWing()
	{
		if (SoarWingVisibleTags.Count > 0)
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)6, "[Decoration][Motor] 不可以隐藏翱翔翼", new ReadOnlySpan<(string, object)>(("tags", (object)JsonSerializer.Serialize(SoarWingVisibleTags))));
			return;
		}
		if (DisableSoarWingTimer != null)
		{
			TimerSystem.Instance.Remove(DisableSoarWingTimer);
			DisableSoarWingTimer = null;
		}
		SoarWingDecoration?.SetVisible(visible: false, "Motorcycle.DisableSoarWing");
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleOutlookComponent motorcycleOutlookComponent = (MotorcycleOutlookComponent)(object)componentTemplate;
		MotorWingId = motorcycleOutlookComponent.MotorWingId;
		if (motorcycleOutlookComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleOutlookComponent.CharRenderComp == null)
		{
			CharRenderComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharRenderComp), "CharRenderComp"))
		{
			return false;
		}
		if (motorcycleOutlookComponent.CurrentStickers == null)
		{
			CurrentStickers = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentStickers), "CurrentStickers"))
		{
			return false;
		}
		if (motorcycleOutlookComponent.SoarWingDecoration == null)
		{
			SoarWingDecoration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SoarWingDecoration), "SoarWingDecoration"))
		{
			return false;
		}
		if (motorcycleOutlookComponent.DisableSoarWingTimer == null)
		{
			DisableSoarWingTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableSoarWingTimer), "DisableSoarWingTimer"))
		{
			return false;
		}
		if (motorcycleOutlookComponent.SoarWingVisibleTags != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(SoarWingVisibleTags), "SoarWingVisibleTags"))
		{
			return false;
		}
		return true;
	}
}
