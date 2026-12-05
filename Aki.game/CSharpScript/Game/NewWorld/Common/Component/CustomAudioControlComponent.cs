using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class CustomAudioControlComponent : EntityComponent
{
	private IAudioControlType? AudioControlConfig;

	private EAudioRangeType AudioRangeType = (EAudioRangeType)2;

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemReferenceComponent? RefComp;

	private bool PlayerInRangeReal;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		object? param = args.GetP1<CreateEntityData>().GetParam<CustomAudioControlComponent>();
		EntityCustomAudioComponent val = (EntityCustomAudioComponent)((param is EntityCustomAudioComponent) ? param : null);
		AudioRangeType = ((EntityAudioComponent)val).AudioRangeType;
		AudioControlConfig = val.AudioControlType;
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EAudioRangeType audioRangeType = AudioRangeType;
		switch ((int)audioRangeType)
		{
		case 1:
			if (!(EntityComponent)(object)((EntityComponent)this).Entity.GetComponent<RangeComponent>())
			{
				Log instance2 = Log.Instance;
				(string, object) reference2 = ("ConfigId", CreatureDataComp?.GetPbDataId());
				instance2.Error((ELogModule)9, (ELogAuthor)40, "RangeComponent不存在", new ReadOnlySpan<(string, object)>(in reference2));
				return false;
			}
			if (!EventSystem.Instance.HasWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, OnPlayerInOutRange))
			{
				EventSystem.Instance.AddWithTargetUseHoldKey((object)this, (object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnPlayerInOutRange));
			}
			break;
		case 2:
			OnPlayerInOutRange(isEnter: true);
			break;
		case 0:
			RefComp = ((EntityComponent)this).Entity.GetComponent<SceneItemReferenceComponent>();
			if (!(EntityComponent)(object)RefComp)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("ConfigId", CreatureDataComp?.GetPbDataId());
				instance.Error((ELogModule)9, (ELogAuthor)40, "SceneItemReferenceComponent不存在", new ReadOnlySpan<(string, object)>(in reference));
				return false;
			}
			RefComp.AddOnPlayerOverlapCallback(OnPlayerInOutRange);
			break;
		}
		return true;
	}

	protected override bool OnEnd()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EAudioRangeType audioRangeType = AudioRangeType;
		switch ((int)audioRangeType)
		{
		case 1:
			if (EventSystem.Instance.HasWithTarget<bool>(((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, OnPlayerInOutRange))
			{
				EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnPlayerInOutRange));
			}
			break;
		case 2:
			OnPlayerInOutRange(isEnter: false);
			break;
		case 0:
			if (RefComp != null)
			{
				RefComp.RemoveOnPlayerOverlapCallback(OnPlayerInOutRange);
				RefComp = null;
			}
			if (PlayerInRangeReal)
			{
				OnPlayerInOutRange(isEnter: false);
			}
			break;
		}
		return true;
	}

	protected override void OnDisable(string reason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IAudioControlType? audioControlConfig = AudioControlConfig;
		Nullable val = ((audioControlConfig != null) ? new Nullable(audioControlConfig.Type) : ((Nullable)null));
		if (val.HasValue && (int)val.GetValueOrDefault() == 0)
		{
			HandleDisableGramophone(reason);
		}
	}

	protected override void OnEnable()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IAudioControlType? audioControlConfig = AudioControlConfig;
		Nullable val = ((audioControlConfig != null) ? new Nullable(audioControlConfig.Type) : ((Nullable)null));
		if (val.HasValue && (int)val.GetValueOrDefault() == 0)
		{
			HandleEnableGramophone();
		}
	}

	private void OnPlayerInOutRange(bool isEnter)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (isEnter != PlayerInRangeReal)
		{
			PlayerInRangeReal = isEnter;
			IAudioControlType? audioControlConfig = AudioControlConfig;
			Nullable val = ((audioControlConfig != null) ? new Nullable(audioControlConfig.Type) : ((Nullable)null));
			if (val.HasValue && (int)val.GetValueOrDefault() == 0)
			{
				HandlePlayerInOutGramophoneRange(isEnter);
			}
		}
	}

	private void HandlePlayerInOutGramophoneRange(bool isEnter)
	{
		if (isEnter)
		{
			PhonographController.Instance.PlayMusicByEntityId(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
		else
		{
			PhonographController.Instance.StopMusicByEntityId(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	private void HandleDisableGramophone(string reason)
	{
		if (PlayerInRangeReal)
		{
			HandlePlayerInOutGramophoneRange(isEnter: false);
		}
	}

	private void HandleEnableGramophone()
	{
		if (PlayerInRangeReal)
		{
			HandlePlayerInOutGramophoneRange(isEnter: true);
		}
	}

	public IAudioControlType? GetAudioControlConfig()
	{
		return AudioControlConfig;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CustomAudioControlComponent customAudioControlComponent = (CustomAudioControlComponent)(object)componentTemplate;
		if (customAudioControlComponent.AudioControlConfig == null)
		{
			AudioControlConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioControlConfig), "AudioControlConfig"))
		{
			return false;
		}
		AudioRangeType = customAudioControlComponent.AudioRangeType;
		if (customAudioControlComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (customAudioControlComponent.RefComp == null)
		{
			RefComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefComp), "RefComp"))
		{
			return false;
		}
		PlayerInRangeReal = customAudioControlComponent.PlayerInRangeReal;
		return true;
	}

	public CustomAudioControlComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
