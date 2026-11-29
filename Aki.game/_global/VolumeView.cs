using System;
using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VolumeView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EVolumeViewComponent
	{
		public const int MasterVolumeSlider = 0;

		public const int MusicVolumeSlider = 1;

		public const int VoiceVolumeSlider = 2;

		public const int SfxVolumeSlider = 3;

		public const int CloseButton = 4;

		public const int MusicButton = 5;

		public const int VoiceButton = 6;

		public const int SFXButton = 7;

		public const int PlayAllEventButton = 8;
	}

	private static readonly FName Vocal_Audio_Bus_Volume = new FName("volume_voice");

	private static readonly FName Music_Audio_Bus_Volume = new FName("volume_music");

	private static readonly FName SFX_Audio_Bus_Volume = new FName("volume_sfx");

	private readonly int MaxVolume = 100;

	private int MasterVolume;

	private int VoiceVolume;

	private int MusicVolume;

	private int SfxVolume;

	private int PlayNum;

	private int FailNum;

	private TArray<string>? FileList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUISliderComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<float>(SetMasterVolume)),
			(1, new Action<float>(SetMusicVolume)),
			(2, new Action<float>(SetVoiceVolume)),
			(3, new Action<float>(SetSfxVolume)),
			(4, new Action(OnCloseView)),
			(5, new Action(OnPlayMusic)),
			(6, new Action(OnPlayVoice)),
			(7, new Action(OnPlaySfx)),
			(8, new Action(OnPlayAllEvent))
		};
	}

	protected override void OnStart()
	{
		InitVolumceSlider();
	}

	private void SetChildVolume(float value)
	{
		SetMusicVolume(value);
		SetVoiceVolume(value);
		SetSfxVolume(value);
	}

	private void InitVolumceSlider()
	{
		GetSlider(0).SetValue((float)MaxVolume, true);
		GetSlider(1).SetValue((float)MaxVolume, true);
		GetSlider(2).SetValue((float)MaxVolume, true);
		GetSlider(3).SetValue((float)MaxVolume, true);
	}

	private void SetMasterVolume(float value)
	{
		MasterVolume = (int)value;
		SetChildVolume(value);
	}

	private void SetVoiceVolume(float value)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		VoiceVolume = (int)value;
		if (VoiceVolume > MasterVolume)
		{
			VoiceVolume = MasterVolume;
		}
		UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, (float)VoiceVolume, 0, (AActor)null, Vocal_Audio_Bus_Volume);
	}

	private void SetMusicVolume(float value)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		MusicVolume = (int)value;
		if (MusicVolume > MasterVolume)
		{
			MusicVolume = MasterVolume;
		}
		UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, (float)MusicVolume, 0, (AActor)null, Music_Audio_Bus_Volume);
	}

	private void SetSfxVolume(float value)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SfxVolume = (int)value;
		if (SfxVolume > MasterVolume)
		{
			SfxVolume = MasterVolume;
		}
		UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, (float)SfxVolume, 0, (AActor)null, SFX_Audio_Bus_Volume);
	}

	private void OnCloseView()
	{
		UiManager.Instance.CloseView(EUiViewName.VolumeView);
	}

	private void OnPlayMusic()
	{
		PlayAudio("/Game/Aki/WwiseAudio/Events/Default_Work_Unit/Music_Event/Music_Play_Event/Test_Music.Test_Music");
	}

	private void OnPlayVoice()
	{
		PlayAudio("/Game/Aki/WwiseAudio/Events/Default_Work_Unit/Vocal_Event/Play_Role_Atk_Vo_Test.Play_Role_Atk_Vo_Test");
	}

	private void OnPlaySfx()
	{
		PlayAudio("/Game/Aki/WwiseAudio/Events/Default_Work_Unit/SFX_Event/SFX_Play_Event/Play_Swim_Stand.Play_Swim_Stand");
	}

	private void OnPlayAllEvent()
	{
		FileDisplay("/Game/Aki/WwiseAudio/Events");
		PlayNum = 0;
		FailNum = 0;
		Log.Instance.Info((ELogModule)34, (ELogAuthor)22, "开始进行音频播放检测!!!", default(ReadOnlySpan<(string, object)>));
		DoPlayAudio();
	}

	private void DoPlayAudio()
	{
		if (FileList != null && PlayNum < FileList.Num())
		{
			string path = FileList.Get(PlayNum);
			string audioEventPath = DoTruePath(path);
			PlayNum++;
			PlayAudio(audioEventPath);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("总数", FileList.Num().ToString());
			buffer[1] = ("实际检测总数", PlayNum.ToString());
			buffer[2] = ("失败总数", FailNum.ToString());
			instance.Info((ELogModule)34, (ELogAuthor)22, "音频播放检测完毕!!!", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void PlayAudio(string? audioEventPath)
	{
		AActor playerActor = (AActor)(object)Global.BaseCharacter;
		if (AudioController.Instance.GetAudioEvent(audioEventPath, false) != null)
		{
			int? num = AudioController.Instance.PlayAudioByEventPath(audioEventPath, playerActor, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			if (!num.HasValue || num == 0)
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "音频播放失败!!!", new ReadOnlySpan<(string, object)>(("name", (object)audioEventPath)));
				FailNum++;
			}
			AudioController.Instance.StopAudio(playerActor);
			DoPlayAudio();
			return;
		}
		AudioController.Instance.LoadAndAddCallback(audioEventPath, (Action)(() =>
		{
			int? num2 = AudioController.Instance.PlayAudioByEventPath(audioEventPath, playerActor, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			if (!num2.HasValue || num2 == 0)
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "音频播放失败!!!", new ReadOnlySpan<(string, object)>(("name", (object)audioEventPath)));
				FailNum++;
			}
			AudioController.Instance.StopAudio(playerActor);
			DoPlayAudio();
		}), (PlayResult)null);
	}

	protected override void OnBeforeDestroy()
	{
		AudioController.Instance.StopAudio(GetRootActor());
	}

	private void FileDisplay(string filePath)
	{
		FileList = UKuroStaticLibrary.FindFilesSorted(filePath, "*");
		List<int> list = new List<int>();
		for (int i = 0; i < FileList.Num(); i++)
		{
			if (FileList.Get(i).Contains("FOLDER"))
			{
				list.Add(i);
			}
		}
		list.Reverse();
		foreach (int item in list)
		{
			FileList.RemoveAt(item);
		}
	}

	private string? DoTruePath(string path)
	{
		int num = path.IndexOf('.');
		if (num == -1)
		{
			return null;
		}
		int num2 = path.LastIndexOf('/');
		if (num2 == -1)
		{
			return null;
		}
		string newValue = path.Substring(num2 + 1, num - num2 - 1);
		string text = path.Replace("uasset", newValue);
		int num3 = text.IndexOf("/Aki");
		if (num3 == -1)
		{
			return null;
		}
		string oldValue = text.Substring(0, num3);
		return text.Replace(oldValue, "/Game");
	}

	static VolumeView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
