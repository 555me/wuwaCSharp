using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;

public class FloatingSubtitleLanguageDiffPreprocessor : Singleton
{
	public const string FLOATING_SUBTITLE_VERTICAL_TAG = "VT";

	public const string FLOATING_SUBTITLE_HORIZONTAL_TAG = "HR";

	private static FloatingSubtitleLanguageDiffPreprocessor? _instance;

	public static FloatingSubtitleLanguageDiffPreprocessor Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FloatingSubtitleLanguageDiffPreprocessor();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Apply(ULevelSequence sequence)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		string layoutTag = GetLayoutTag();
		string text = ((layoutTag == "VT") ? "HR" : "VT");
		UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, new FName(layoutTag), false);
		UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, new FName(text), true);
		MarkCompiledDataDirty((UMovieSceneSequence)(object)sequence);
	}

	public void Reset(ULevelSequence sequence)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, new FName("VT"), false);
		UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, new FName("HR"), false);
		MarkCompiledDataDirty((UMovieSceneSequence)(object)sequence);
	}

	public string GetLayoutTag()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		switch (LanguageSystem.Instance.PackageLanguageType)
		{
		case (ELanguageType)0L:
		case (ELanguageType)2L:
		case (ELanguageType)3L:
		case (ELanguageType)5L:
			return "VT";
		default:
			return "HR";
		}
	}

	public bool IsLayoutTag(string tag)
	{
		if (!(tag == "VT"))
		{
			return tag == "HR";
		}
		return true;
	}

	private void MarkCompiledDataDirty(UMovieSceneSequence sequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		sequence.SequenceFlags = (EMovieSceneSequenceFlags)(sequence.SequenceFlags | 1);
		((UMovieSceneSignedObject)sequence).Signature = FGuid.NewGuid();
		UMovieSceneSequence obj = ((sequence is ULevelSequence) ? sequence : null);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			UMovieScene movieScene = ((ULevelSequence)obj).MovieScene;
			obj2 = ((movieScene != null) ? movieScene.MasterTracks : null);
		}
		TArray<UMovieSceneTrack> val = (TArray<UMovieSceneTrack>)obj2;
		int num = val?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			UMovieSceneTrack obj3 = val?.Get(i);
			UMovieSceneSubTrack val2 = (UMovieSceneSubTrack)(object)((obj3 is UMovieSceneSubTrack) ? obj3 : null);
			if (val2 == null)
			{
				continue;
			}
			TArray<UMovieSceneSection> sections = val2.Sections;
			for (int j = 0; j < sections.Num(); j++)
			{
				UMovieSceneSection val3 = sections.Get(j);
				UMovieSceneSubSection val4 = (UMovieSceneSubSection)(object)((val3 is UMovieSceneSubSection) ? val3 : null);
				if (val4 != null && val4.SubSequence != null)
				{
					MarkCompiledDataDirty(val4.SubSequence);
				}
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		FloatingSubtitleLanguageDiffPreprocessor? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static FloatingSubtitleLanguageDiffPreprocessor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
