using System;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Sequence;
using UnrealEngine;

namespace Aki.Game.Module.Plot;

public class PlotMouthAnimPlayer
{
	private int LoadingId = -1;

	private int? TargetEntityId;

	public void Play(Entity entity, PlotAudio plotAudio, string tidTalk)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Stop();
		if (!plotAudio.GenLipSync)
		{
			return;
		}
		UAnimInstance animInstance = entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (animInstance == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TidTalk", tidTalk);
			buffer[1] = ("EntityId", ((ObjectBase)entity).Id);
			instance.Warn((ELogModule)115, (ELogAuthor)27, "播放口型时无法获取有效AnimInstance", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		NpcFacialExpressionController faceChangeManager = entity.GetComponent<CommonNpcPerformComponent>()?.ExpressionController;
		int targetEntityId = ((ObjectBase)entity).Id;
		string audioMouthAnimName = PlotAudioModel.Instance.GetAudioMouthAnimName(plotAudio);
		LoadingId = PreloadModelNew.Instance.PlotAssetManager.GetAsset<UAnimSequence>(audioMouthAnimName, (Action<UAnimSequence?, string>)((UAnimSequence? asset, string _) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LoadingId = -1;
			UAnimMontage animMontage = animInstance.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)asset, SequenceDefine.ABP_Mouth_Slot_Name, 0f, 0f, 1f, 1, -1f, 0f, false);
			TargetEntityId = targetEntityId;
			faceChangeManager?.ChangeFaceForMouthMontage(animMontage);
		}));
	}

	public void Stop()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadingId);
			LoadingId = -1;
		}
		if (TargetEntityId.HasValue)
		{
			Entity val = EntitySystem.Instance.Get(TargetEntityId.Value);
			UAnimInstance val2 = ((val == null) ? null : val.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance);
			TargetEntityId = null;
			if (ObjectUtils.IsValid((UObject)(object)val2))
			{
				val2.StopSlotAnimation(0f, SequenceDefine.ABP_Mouth_Slot_Name);
			}
		}
	}
}
