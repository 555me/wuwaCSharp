using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class PlayerInfoController : UiControllerBase
{
	private static PlayerInfoController? _Instance;

	public static PlayerInfoController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29229, (Action<IMessage, CallbackStatus>)BasicInfoNotifyHandle);
		Net.Instance.Register((ENotifyMessageId)24393, (Action<IMessage, CallbackStatus>)PlayerAttrNotifyHandle);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29229);
		Net.Instance.UnRegister((ENotifyMessageId)24393);
	}

	private void BasicInfoNotifyHandle(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected I4, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Invalid comparison between Unknown and I4
		BasicInfoNotify val = (BasicInfoNotify)msg;
		if (val == null)
		{
			return;
		}
		WorldLevelController.Instance.OnBasicInfoNotify(val.Attributes);
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (instance == null)
		{
			return;
		}
		instance.SetId(val.Id);
		LogAnalyzer.Instance.SetPlayerId(val.Id);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (PlayerAttr attribute in val.Attributes)
		{
			if ((int)attribute.ValueType == 0)
			{
				dictionary[(int)attribute.Key] = attribute.Int32Value;
			}
			else
			{
				dictionary2[(int)attribute.Key] = attribute.StringValue;
			}
		}
		instance.SetNumberProp(dictionary);
		instance.SetStringProp(dictionary2);
		instance.RandomSeed = val.RandomSeed;
		MingSuModel.Instance.UpdateDragonPoolInfoMap(val.DragonPoolInfos);
		PersonalModel.Instance.SetRoleShowList((IReadOnlyList<RoleShowEntry>)val.RoleShowList);
		PersonalModel.Instance.SetCurCardId(val.CurCardId);
		PersonalModel.Instance.SetBirthday(val.Birthday);
		PersonalModel.Instance.SetBirthdayDisplay(val.DisplayBirthDay);
		CardShowEntry[] array = new CardShowEntry[val.CardUnlockList.Count];
		val.CardUnlockList.CopyTo(array, 0);
		PersonalModel.Instance.SetCardUnlockList(array);
		PersonalModel.Instance.SetName(FunctionModel.Instance.GetPlayerName());
		PersonalModel.Instance.SetPlayerId(PlayerInfoModel.Instance.GetId().Value);
		PersonalModel.Instance.SetModifyNameInfo(val.LastModifyNameTime, val.ModifyName);
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		PersonalModel.Instance.SetHeadPhotoId(numberPropById.GetValueOrDefault());
		SetAudioPlayerGenderState();
		LoginController.Instance.SetIfFirstTimeLogin();
		if (CloudGameManager.Instance.IsCloudGame)
		{
			UKuroStaticLibrary.SetThreadAffinity("GameThread", 65535, 65280);
			UKuroStaticLibrary.SetThreadAffinity("RenderThread", 65535, 65520);
			UKuroStaticLibrary.SetThreadAffinity("RHIThread", 65535, 65520);
			Log.Instance.Info((ELogModule)23, (ELogAuthor)25, "IsCloudGame affinity set", default(ReadOnlySpan<(string, object)>));
		}
		if ((int)Info.Instance.PlatformType == 2 && val.Id % 10 == 1)
		{
			string deviceCPU = UKuroStaticLibrary.GetDeviceCPU();
			if (deviceCPU.Contains("SM8475") || deviceCPU.Contains("SM8550") || deviceCPU.Contains("SM8650"))
			{
				Log.Instance.Info((ELogModule)23, (ELogAuthor)25, "Disable affinity set", new ReadOnlySpan<(string, object)>(("cpu", (object)deviceCPU)));
				UKuroStaticLibrary.SetThreadAffinity("GameThread", 65535, 65535);
				UKuroStaticLibrary.SetThreadAffinity("RenderThread", 65535, 65535);
				UKuroStaticLibrary.SetThreadAffinity("RHIThread", 65535, 65535);
				if (PerfSight.Instance.IsEnable)
				{
					PerfSight.Instance.PostEvent(500, "0");
				}
			}
		}
		else if (PerfSight.Instance.IsEnable)
		{
			PerfSight.Instance.PostEvent(500, "1");
		}
		PayShopModel.Instance.BusinessCompliance = val.BusinessCompliance;
		instance.NewbieGuideV2 = val.NewbieGuideV2;
		EventSystem.Instance.Emit(EEventName.OnGetPlayerBasicInfo);
	}

	private void PlayerAttrNotifyHandle(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected I4, but got Unknown
		PlayerAttrNotify val = (PlayerAttrNotify)msg;
		if (val == null)
		{
			return;
		}
		WorldLevelController.Instance.OnPlayerAttrNotify(val.Attributes);
		if (PlayerInfoModel.Instance == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (PlayerAttr attribute in val.Attributes)
		{
			if ((int)attribute.ValueType == 0)
			{
				dictionary[(int)attribute.Key] = attribute.Int32Value;
			}
			else
			{
				dictionary2[(int)attribute.Key] = attribute.StringValue;
			}
		}
		PlayerInfoModel.Instance.UpdatePlayerAttributeNumberInfo(dictionary);
		PlayerInfoModel.Instance.UpdatePlayerAttributeStringInfo(dictionary2);
	}

	private void SetAudioPlayerGenderState()
	{
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Sex);
		if (numberPropById.HasValue)
		{
			if (numberPropById.HasValue && numberPropById == 1)
			{
				AudioSystem.Instance.SetState("player_rover_gender", "male", true);
			}
			else
			{
				AudioSystem.Instance.SetState("player_rover_gender", "female", true);
			}
		}
	}

	public static PlayerInfoController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PlayerInfoController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlayerInfoController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
