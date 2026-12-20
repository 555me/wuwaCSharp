using System;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using Cysharp.Threading.Tasks;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestProfileLoadRequest
{
	private readonly UniTaskCompletionSource<PDA_ConsciousnessManifestProfile_C?> Completion = new UniTaskCompletionSource<PDA_ConsciousnessManifestProfile_C>();

	private bool Completed;

	public int Handle { get; private set; } = -1;

	public UniTask<PDA_ConsciousnessManifestProfile_C?> Task
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Completion.Task;
		}
	}

	public void Start(string profilePath)
	{
		int num = ResourceSystem.Instance.LoadAsync<PDA_ConsciousnessManifestProfile_C>(profilePath, (Action<PDA_ConsciousnessManifestProfile_C, string>)((PDA_ConsciousnessManifestProfile_C? profile, string _) =>
		{
			Complete(profile);
		}), 100, "js_undefined");
		if (Completed)
		{
			Handle = -1;
		}
		else if (num == -1)
		{
			Complete(null);
		}
		else
		{
			Handle = num;
		}
	}

	public void Cancel()
	{
		if (!Completed)
		{
			if (Handle != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(Handle);
				Handle = -1;
			}
			Complete(null);
		}
	}

	private void Complete(PDA_ConsciousnessManifestProfile_C? profile)
	{
		if (!Completed)
		{
			Completed = true;
			Handle = -1;
			Completion.TrySetResult(profile);
		}
	}
}
