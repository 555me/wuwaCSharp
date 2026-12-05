using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;

public class LevelSequencePreprocessHelper : Singleton
{
	private static LevelSequencePreprocessHelper? _instance;

	public static LevelSequencePreprocessHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LevelSequencePreprocessHelper();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Apply(ULevelSequence sequence, IFloatingSubtitleLanguageDiff? operation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (operation != null)
		{
			if ((int)((IPreprocessOperationConfig)operation).Type == 0)
			{
				FloatingSubtitleLanguageDiffPreprocessor.Instance.Apply(sequence);
			}
			else
			{
				Log.Instance.Error((ELogModule)33, (ELogAuthor)75, "[LevelSequencePreprocessHelper]未知预处理操作", new ReadOnlySpan<(string, object)>(("type", (object)((IPreprocessOperationConfig)operation).Type)));
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LevelSequencePreprocessHelper? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LevelSequencePreprocessHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
