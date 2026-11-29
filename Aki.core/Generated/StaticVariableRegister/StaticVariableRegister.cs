using Aki.Core.Net;
using CSharpScript.Core.Common;
using CSharpScript.Core.Config;
using CSharpScript.Core.Container;
using CSharpScript.Core.Define.TdConfigExtensions;
using CSharpScript.Core.Utils;
using UnrealEngine;

namespace Generated.StaticVariableRegister;

public static class StaticVariableRegister
{
	public static bool CreateAllStaticDefaultValue()
	{
		EventConstant.CreateStaticDefaultValue();
		FNameUtil.CreateStaticDefaultValue();
		NetChannelSwitch.CreateStaticDefaultValue();
		JsonSettings.CreateStaticDefaultValue();
		CommonDbConnectManager.CreateStaticDefaultValue();
		ConfigReloadHub.CreateStaticDefaultValue();
		ConnectDbObject.CreateStaticDefaultValue();
		GraphDefine.CreateStaticDefaultValue();
		Stcp.CreateStaticDefaultValue();
		RomanNumeralUtils.CreateStaticDefaultValue();
		ClassDefine.CreateStaticDefaultValue();
		ConfigCommon.CreateStaticDefaultValue();
		EntityComponentConstant.CreateStaticDefaultValue();
		Entry.CreateStaticDefaultValue();
		GameplayTagUtils.CreateStaticDefaultValue();
		LruConstants.CreateStaticDefaultValue();
		NumberEvent.CreateStaticDefaultValue();
		ProxyLruConstants.CreateStaticDefaultValue();
		StatSecondsAccumulator.CreateStaticDefaultValue();
		TickProcess.CreateStaticDefaultValue();
		TimerHandle.CreateStaticDefaultValue();
		TimerSystem.CreateStaticDefaultValue();
		UiTextTranslationUtils.CreateStaticDefaultValue();
		GameplayTagCache.CreateStaticDefaultValue();
		return true;
	}

	public static bool ResetAllStaticDefaultValue()
	{
		GameplayTagCache.ResetStaticDefaultValue();
		UiTextTranslationUtils.ResetStaticDefaultValue();
		TimerSystem.ResetStaticDefaultValue();
		TimerHandle.ResetStaticDefaultValue();
		TickProcess.ResetStaticDefaultValue();
		StatSecondsAccumulator.ResetStaticDefaultValue();
		ProxyLruConstants.ResetStaticDefaultValue();
		NumberEvent.ResetStaticDefaultValue();
		LruConstants.ResetStaticDefaultValue();
		GameplayTagUtils.ResetStaticDefaultValue();
		Entry.ResetStaticDefaultValue();
		EntityComponentConstant.ResetStaticDefaultValue();
		ConfigCommon.ResetStaticDefaultValue();
		ClassDefine.ResetStaticDefaultValue();
		RomanNumeralUtils.ResetStaticDefaultValue();
		Stcp.ResetStaticDefaultValue();
		GraphDefine.ResetStaticDefaultValue();
		ConnectDbObject.ResetStaticDefaultValue();
		ConfigReloadHub.ResetStaticDefaultValue();
		CommonDbConnectManager.ResetStaticDefaultValue();
		JsonSettings.ResetStaticDefaultValue();
		NetChannelSwitch.ResetStaticDefaultValue();
		FNameUtil.ResetStaticDefaultValue();
		EventConstant.ResetStaticDefaultValue();
		return true;
	}
}
