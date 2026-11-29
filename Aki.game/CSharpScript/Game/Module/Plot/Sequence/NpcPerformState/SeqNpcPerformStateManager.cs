using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public class SeqNpcPerformStateManager : Singleton
{
	private readonly Dictionary<ENpcGroupPerformType, SeqNpcPerformStateHandler> CaptureHandlerMap = new Dictionary<ENpcGroupPerformType, SeqNpcPerformStateHandler>();

	private readonly Dictionary<ENpcRelationType, SeqNpcPerformStateHandler> RestoreHandlerMap = new Dictionary<ENpcRelationType, SeqNpcPerformStateHandler>();

	private bool Initialized;

	private static SeqNpcPerformStateManager? _instance;

	public static SeqNpcPerformStateManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SeqNpcPerformStateManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void EnsureInit()
	{
		if (!Initialized)
		{
			Initialized = true;
			Register(new HoldingHandsSeqStateHandler());
			Register(new AssistedWalkSeqStateHandler());
			Register(new CancelAssistedWalkSeqStateHandler());
		}
	}

	private void Register(SeqNpcPerformStateHandler handler)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CaptureHandlerMap[handler.PerformType] = handler;
		RestoreHandlerMap[handler.RelationType] = handler;
	}

	public NpcRelation? Capture(ENpcGroupPerformType type, string key)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		EnsureInit();
		if (!CaptureHandlerMap.TryGetValue(type, out SeqNpcPerformStateHandler value))
		{
			return null;
		}
		return value.Capture(key);
	}

	public void OnBattleCharacterHidden(string reason)
	{
		EnsureInit();
		Dictionary<FName, NpcRelation> dictionary = SequenceModel.Instance?.NpcRelationMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (NpcRelation value2 in dictionary.Values)
		{
			if (RestoreHandlerMap.TryGetValue(value2.RelationType, out SeqNpcPerformStateHandler value))
			{
				value.OnBattleCharacterHidden(value2, reason);
			}
		}
	}

	public void Restore(NpcRelation relation, string reason)
	{
		EnsureInit();
		if (!RestoreHandlerMap.TryGetValue(relation.RelationType, out SeqNpcPerformStateHandler value))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[SeqNpcPerformState] Restore 未注册的关系类型", new ReadOnlySpan<(string, object)>(("RelationType", (object)relation.RelationType)));
		}
		else
		{
			value.Restore(relation, reason);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SeqNpcPerformStateManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SeqNpcPerformStateManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
