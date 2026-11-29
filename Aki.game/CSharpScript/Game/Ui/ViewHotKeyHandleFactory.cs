using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, Type> ViewHotKeyHandleTypeMap = new Dictionary<string, Type>
	{
		[EViewHotKeyHandleType.ViewHotKeyHandle.ToString()] = typeof(ViewHotKeyHandle),
		[EViewHotKeyHandleType.ViewHotKeyHandleRoulette.ToString()] = typeof(ViewHotKeyHandleRoulette),
		[EViewHotKeyHandleType.ViewHotKeyHandleFunctionMenu.ToString()] = typeof(ViewHotKeyHandleFunctionMenu),
		[EViewHotKeyHandleType.ViewHotKeyHandleMapView.ToString()] = typeof(ViewHotKeyHandleMapView),
		[EViewHotKeyHandleType.ViewHotKeyHandleRoleRootView.ToString()] = typeof(ViewHotKeyHandleRoleRootView),
		[EViewHotKeyHandleType.ViewHotKeyHandleTrapDefenseRoulette.ToString()] = typeof(ViewHotKeyHandleTrapDefenseRoulette),
		[EViewHotKeyHandleType.ViewHotKeyHandleBackpackView.ToString()] = typeof(ViewHotKeyHandleBackpackView),
		[EViewHotKeyHandleType.ViewHotKeyHandleQuestView.ToString()] = typeof(ViewHotKeyHandleQuestView),
		[EViewHotKeyHandleType.ViewHotKeyHandleFormation.ToString()] = typeof(ViewHotKeyHandleFormation)
	};

	public static ViewHotKeyHandle CreateViewHotKeyHandle(IOpenAndCloseViewHotKey parameters, string handleType)
	{
		if (!ViewHotKeyHandleTypeMap.TryGetValue(handleType, out Type value))
		{
			value = typeof(ViewHotKeyHandle);
		}
		return (ViewHotKeyHandle)Activator.CreateInstance(value, parameters);
	}
}
