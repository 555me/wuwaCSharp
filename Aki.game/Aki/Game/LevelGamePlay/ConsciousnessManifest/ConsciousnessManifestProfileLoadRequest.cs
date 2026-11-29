using System;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using Cysharp.Threading.Tasks;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestProfileLoadRequest
{
	private readonly UniTaskCompletionSource<PDA_ConsciousnessManifestProfile_C?> _completion = new UniTaskCompletionSource<PDA_ConsciousnessManifestProfile_C>();

	private bool _completed;

	public int Handle { get; private set; } = -1;

	public UniTask<PDA_ConsciousnessManifestProfile_C?> Task
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _completion.Task;
		}
	}

	public void Start(string profilePath)
	{
		int num = ResourceSystem.Instance.LoadAsync<PDA_ConsciousnessManifestProfile_C>(profilePath, (Action<PDA_ConsciousnessManifestProfile_C, string>)((PDA_ConsciousnessManifestProfile_C? profile, string _) =>
		{
			Complete(profile);
		}), 100, "js_undefined");
		if (_completed)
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
		if (!_completed)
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
		if (!_completed)
		{
			_completed = true;
			Handle = -1;
			_completion.TrySetResult(profile);
		}
	}
}
