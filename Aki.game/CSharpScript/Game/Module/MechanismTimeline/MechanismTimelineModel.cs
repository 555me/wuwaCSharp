using System;
using CSharpScript.Game.Module.MechanismTimeline.MechanismEvent;
using UnrealEngine;

namespace CSharpScript.Game.Module.MechanismTimeline;

[Model(0)]
public class MechanismTimelineModel : ModelBase
{
	private readonly WeakMap<UMovieSceneSequencePlayer, MechanismEventContext> MechanismEventContext = new WeakMap<UMovieSceneSequencePlayer, MechanismEventContext>();

	private static MechanismTimelineModel? _Instance;

	public static MechanismTimelineModel Instance => _Instance;

	protected override bool OnInit()
	{
		bool result = ((ModelBase)this).OnInit();
		MechanismEventCenter.Instance.RegisterEvents();
		return result;
	}

	protected override bool OnClear()
	{
		MechanismEventCenter.Instance.Clear();
		return ((ModelBase)this).OnClear();
	}

	public void RegisterSequenceContext(UMovieSceneSequencePlayer sequencePlayer, MechanismEventContext context)
	{
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
		{
			MechanismEventContext.Set(sequencePlayer, context);
		}
	}

	public void UnRegisterSequenceContext(UMovieSceneSequencePlayer sequencePlayer)
	{
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
		{
			MechanismEventContext.Remove(sequencePlayer);
		}
	}

	public MechanismEventContext? GetContextByPlayer(UMovieSceneSequencePlayer sequencePlayer)
	{
		MechanismEventContext result = default;
		if (!MechanismEventContext.TryGetValue(sequencePlayer, ref result))
		{
			return null;
		}
		return result;
	}

	public static MechanismTimelineModel GetOrCreateInstance()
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
		_Instance = new MechanismTimelineModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechanismTimelineModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
