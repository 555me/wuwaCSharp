using System;
using Aki.Config;
using UnrealEngine;

public class BoneHiddenSwitch : IDynamicConditionSwitch
{
	private const int BONE_HIDDEN_SWITCH = 4;

	public string BoneName = "";

	public string SwitchGroup = "";

	public string HiddenSwitch = "";

	public string VisibleSwitch = "";

	public bool LastHidden;

	public void Init(CharacterActorComponent actor, EntityAudioConfig config)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (config.BoneHiddenSwitchLength != 4)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)58, "[BoneHiddenSwitch] BoneHiddenSwitch配置无效", new ReadOnlySpan<(string, object)>(("ConfigId:", (object)config.Id)));
		}
		BoneName = config.BoneHiddenSwitch(0);
		SwitchGroup = config.BoneHiddenSwitch(1);
		HiddenSwitch = config.BoneHiddenSwitch(2);
		VisibleSwitch = config.BoneHiddenSwitch(3);
		LastHidden = ((USkinnedMeshComponent)((ACharacter)actor.Actor).Mesh).IsBoneHiddenByName(FNameUtil.GetDynamicFName(BoneName) ?? FName.NAME_None);
		SetSwitch(LastHidden, actor);
	}

	public void Do(CharacterActorComponent actor)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((USkinnedMeshComponent)((ACharacter)actor.Actor).Mesh).IsBoneHiddenByName(FNameUtil.GetDynamicFName(BoneName) ?? FName.NAME_None);
		bool flag2 = flag != LastHidden;
		LastHidden = flag;
		if (flag2)
		{
			SetSwitch(LastHidden, actor);
		}
	}

	private void SetSwitch(bool isHiddenBone, CharacterActorComponent actor)
	{
	}

	public void Clear()
	{
	}
}
