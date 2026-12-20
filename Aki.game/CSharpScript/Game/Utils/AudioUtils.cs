using System;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class AudioUtils : Singleton
{
	private const string AUDIO_TAG_PREFIX = "Audio_";

	private static AudioUtils? _instance;

	public static AudioUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AudioUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void HandleAudioBoxUpdate(AudioBox box, EAudioUpdateType type)
	{
		AudioBox audioBox = AudioModel.Instance.UpdateAudioBoxQueue(box, type);
		if (audioBox != null)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(audioBox.PbDataId);
			if (entityByPbDataId != null)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<SceneItemStateAudioComponent>()?.PostAudioBoxEvent();
			}
		}
	}

	public FoliageAudioInfo QueryFoliageAudioPhysicalMaterial(FVectorDouble location, Entity? entity = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		FoliageAudioInfo foliageAudioInfo = new FoliageAudioInfo();
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroAudioMaterialSubsystem.StaticClass()));
		UKuroAudioMaterialSubsystem val = (UKuroAudioMaterialSubsystem)(object)((subsystem is UKuroAudioMaterialSubsystem) ? subsystem : null);
		FName nONE = FNameUtil.NONE;
		UPhysicalMaterial physicalMaterial = null;
		UStaticMeshComponent val2 = null;
		foliageAudioInfo.IsHitFoliage = val.QueryInsideAnyFoliageInstance(location, ref nONE, ref physicalMaterial, ref val2);
		UStaticMeshComponent val3 = val2;
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			if (!((USceneComponent)val3).bHiddenInGame)
			{
				AActor owner = ((UActorComponent)val3).GetOwner();
				if (owner == null || !owner.bHidden)
				{
					goto IL_0076;
				}
			}
			foliageAudioInfo.IsHitFoliage = false;
			return foliageAudioInfo;
		}
		goto IL_0076;
		IL_0076:
		foliageAudioInfo.FoliageName = nONE;
		foliageAudioInfo.PhysicalMaterial = physicalMaterial;
		string text = ((object)nONE/*cast due to constrained. prefix*/).ToString();
		if (text.Contains("_Shr_") || text.Contains("_Veg_"))
		{
			foliageAudioInfo.IsAudioShrub = true;
		}
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			UStaticMesh staticMesh = val3.StaticMesh;
			if (staticMesh != null && ((UnrealObject)staticMesh).IsValid())
			{
				for (int i = 0; i < val3.StaticMesh.Tags.Num(); i++)
				{
					string text2 = ((object)val3.StaticMesh.Tags.Get(i)/*cast due to constrained. prefix*/).ToString();
					if (text2.StartsWith("Audio_"))
					{
						foliageAudioInfo.AudioShrubTag = new FName(text2.Substring("Audio_".Length));
					}
				}
			}
		}
		if (entity != null)
		{
			entity.GetComponent<CharacterAudioComponent>()?.UpdateIsInAudioShrubEvent(foliageAudioInfo.IsAudioShrub, foliageAudioInfo.AudioShrubTag);
		}
		return foliageAudioInfo;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AudioUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AudioUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
