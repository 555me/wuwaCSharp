using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;

public class MechanismEventCenter : Singleton
{
	public delegate MechanismEventBase EventBaseConstructor(IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction);

	private readonly Dictionary<EAction, EventBaseConstructor> EventMap = new Dictionary<EAction, EventBaseConstructor>();

	private readonly Dictionary<EAction, bool> ServerActions = new Dictionary<EAction, bool>();

	private readonly ConditionalWeakTable<UMovieSceneSequencePlayer, Dictionary<int, MechanismEventBase>> EventStateMap = new ConditionalWeakTable<UMovieSceneSequencePlayer, Dictionary<int, MechanismEventBase>>();

	private static MechanismEventCenter? _instance;

	public static MechanismEventCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MechanismEventCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegisterEvents()
	{
		_003C_003Ef__AnonymousDelegate7<EAction, EventBaseConstructor, bool> obj = SetupEvent;
		obj((EAction)344, (IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction) => new MechanismEventAddTagToSelf(eventInfo, context, eventListenerComponent, isServerAction));
		obj((EAction)345, (IMechanismEventInfo eventInfo, MechanismEventContext context, SceneItemEventListenerComponent eventListenerComponent, bool isServerAction) => new MechanismEventFireBullet(eventInfo, context, eventListenerComponent, isServerAction));
	}

	public void Clear()
	{
		EventMap.Clear();
	}

	private void SetupEvent(EAction actionName, EventBaseConstructor actionClass, bool bServerAction = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EventMap.TryAdd(actionName, actionClass);
		ServerActions[actionName] = bServerAction;
	}

	public EventBaseConstructor? GetEventClass(EAction eventType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EventMap.GetValueOrDefault(eventType);
	}

	public bool GetEventIsServerAction(EAction eventType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		bool value;
		return ServerActions.TryGetValue(eventType, out value) & value;
	}

	public bool DeleteEvent(EAction eventType, EMechanismEventExecuteType executeType, UMovieSceneSequencePlayer sequencePlayer, int sectionId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((int)executeType != 3)
		{
			return false;
		}
		Dictionary<int, MechanismEventBase> dictionary = (EventStateMap.TryGetValue(sequencePlayer, out Dictionary<int, MechanismEventBase> value) ? value : null);
		if (dictionary == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("eventType", eventType);
			buffer[1] = ("sequence", sequencePlayer.Sequence);
			buffer[2] = ("sectionId", sectionId);
			instance.Error((ELogModule)119, (ELogAuthor)19, "MechanismEventCenter.DeleteEvent,通过sequencePlayer获取EventStates失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return dictionary.Remove(sectionId);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MechanismEventCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MechanismEventCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
