using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class UiBehaviorAudio : IUiBehavior
{
	private readonly UiViewBase Owner;

	private readonly UiViewInfo Info;

	private int FilterHandle;

	private string AudioFilter = string.Empty;

	private UUIViewAudioEffectComponent? EffectComponent;

	private UiAudioCoverState? CoverState;

	public UiBehaviorAudio(UiViewBase owner)
	{
		Owner = owner;
		Info = owner.ViewInfo;
	}

	public UniTask OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void OnUiStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UiShow value = UiViewConfig.Instance.GetUiShowConfig(Info.Name).Value;
		AudioFilter = value.AudioFilter;
		if (!string.IsNullOrEmpty(AudioFilter) && FilterHandle == 0)
		{
			FilterHandle = AudioFilterController.Instance.PushUiFilterState(AudioFilter, (string)Info.Name);
		}
		if (EffectComponent == null)
		{
			EffectComponent = Owner.GetUiAudioComponent();
		}
		if (!string.IsNullOrEmpty(Info.OpenAudioEvent))
		{
			AudioSystem.Instance.PostEvent(Info.OpenAudioEvent);
		}
	}

	public void OnUiShow()
	{
		UiAudioSystem.Instance.ActivateViewBgm(Owner);
		if (EffectComponent != null && EffectComponent.bAudioCoverEnable)
		{
			UiAudioCoverState state = (CoverState = CreateAudioCoverState());
			UiAudioSystem.Instance.AddAudioCover(state);
		}
	}

	public void OnUiHide()
	{
		UiAudioSystem.Instance.DeactivateViewBgm(Owner);
		RemoveAudioCover();
	}

	public void OnDestroy()
	{
		UiAudioSystem.Instance.ReleaseViewBgm(Owner);
		RemoveAudioCover();
		if (!string.IsNullOrEmpty(Info.CloseAudioEvent))
		{
			AudioSystem.Instance.PostEvent(Info.CloseAudioEvent);
		}
		if (!string.IsNullOrEmpty(AudioFilter) && FilterHandle != 0)
		{
			AudioFilterController.Instance.RemoveUiFilterState(FilterHandle, (string)Info.Name);
			FilterHandle = 0;
		}
		EffectComponent = null;
	}

	private UiAudioCoverState CreateAudioCoverState()
	{
		return new UiAudioCoverState
		{
			Level = EffectComponent.AudioUiCover,
			Alpha = EffectComponent.AudioUiAlpha
		};
	}

	private void RemoveAudioCover()
	{
		if (CoverState != null)
		{
			UiAudioSystem.Instance.RemoveAudioCover(CoverState);
			CoverState = null;
		}
	}
}
