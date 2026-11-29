using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public class RoleAudioVolumeInfo : IStaticVariableResetter
{
	public static double MaxDistanceSquared;

	public static double SplitDistanceSquared;

	public static int DelayTime;

	public static double CorrectionRatio;

	private static List<string>? CheckEventListInternal;

	private readonly RoleVolumeMapInfo RoleAudioHandleMap = new RoleVolumeMapInfo();

	public static List<string> CheckEventList => CheckEventListInternal;

	static RoleAudioVolumeInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init()
	{
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("BgmMaxDistance").GetValueOrDefault();
		MaxDistanceSquared = valueOrDefault * valueOrDefault;
		int valueOrDefault2 = ConfigCommonParamById.GetIntConfig("BgmSplitDistance").GetValueOrDefault();
		SplitDistanceSquared = valueOrDefault2 * valueOrDefault2;
		DelayTime = ConfigCommonParamById.GetIntConfig("BgmDelayTime").GetValueOrDefault();
		CorrectionRatio = ConfigCommonParamById.GetFloatConfig("BgmCorrectionRatio").GetValueOrDefault();
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("BgmCheckEventList");
		if (stringArrayConfig != null && stringArrayConfig.Count > 0)
		{
			foreach (string item in stringArrayConfig)
			{
				CheckEventList.Add(item);
			}
		}
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
	}

	public void Update()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
		{
			RoleAudioHandleMap.UpdateVolume();
		}
	}

	public int PostEvent(AActor owner, string eventName, Nullable socket = null)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		UAkComponent akComponent = GameAudioController.Instance.GetAkComponent(owner, socket);
		if (akComponent == null || !((UnrealObject)akComponent).IsValid())
		{
			return 0;
		}
		bool flag = false;
		int handle = 0;
		if (CheckEventList.Contains(eventName) && owner is TsBaseCharacter tsBaseCharacter)
		{
			int entityId = tsBaseCharacter.EntityId;
			int? num = tsBaseCharacter.CharacterActorComponent?.CreatureData.GetPbDataId();
			int num2 = (num.HasValue ? GetRoleId(num.Value) : 0);
			if (num2 != 0)
			{
				handle = AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)new PostEventArgs
				{
					CallbackMask = (ECallbackMask)1,
					CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
					{
						RoleAudioHandleMap.RemoveEvent(entityId, handle);
					}
				});
				RoleAudioHandleMap.AddEvent(entityId, num2, handle, eventName, (AActor)(object)tsBaseCharacter);
				flag = true;
			}
		}
		if (!flag)
		{
			handle = AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)null);
		}
		return handle;
	}

	public void RemoveEvent(AActor owner, int handle)
	{
		if (owner is TsBaseCharacter { EntityId: var entityId })
		{
			RoleAudioHandleMap.RemoveEvent(entityId, handle);
		}
	}

	private void OnUpdateSceneTeam()
	{
		RoleAudioHandleMap.OnUpdateTeam();
	}

	public static int GetRoleId(int pbDataId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(pbDataId);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			if (value.RoleType == 1)
			{
				return baseRoleId;
			}
		}
		return 0;
	}

	public static void CreateStaticDefaultValue()
	{
		CheckEventListInternal = new List<string>();
	}

	public static void ResetStaticDefaultValue()
	{
		MaxDistanceSquared = 0.0;
		SplitDistanceSquared = 0.0;
		DelayTime = 0;
		CorrectionRatio = 0.0;
		CheckEventListInternal = null;
	}
}
