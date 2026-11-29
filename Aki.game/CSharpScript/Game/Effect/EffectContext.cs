using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class EffectContext
{
	private Nullable AnsSlotNameInternal;

	public int? EntityId { get; set; }

	public UObject? SourceObject { get; set; }

	public bool DisablePostProcess { get; set; }

	public EEffectCreateFromType CreateFromType { get; set; }

	public EEffectPlayFlag PlayFlag { get; set; }

	public bool EndInnerAnimNotifyStatesOnStop { get; set; }

	public bool EndInnerAnimNotifyStatesOnStopInUi { get; set; }

	public EHitEffectType HitEffectType { get; set; }

	public Nullable AnsSlotName
	{
		get
		{
			return AnsSlotNameInternal;
		}
		set
		{
			if (CreateFromType == EEffectCreateFromType.An)
			{
				AnsSlotNameInternal = value;
			}
		}
	}

	public EffectContext(int? entityId, UObject? sourceObject = null, bool disablePostProcess = false)
	{
		EntityId = entityId;
		SourceObject = sourceObject;
		DisablePostProcess = disablePostProcess;
	}

	public EffectContext()
	{
		EntityId = null;
		SourceObject = null;
		DisablePostProcess = false;
	}

	public virtual void ToKuroEffectContext(FKuroEffectContext context)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		context.EntityId = EntityId.GetValueOrDefault();
		context.SourceObject = SourceObject;
		context.DisablePostProcess = DisablePostProcess;
		context.CreateFromType = (byte)CreateFromType;
		context.PlayFlag = (byte)PlayFlag;
		context.EndInnerAnimNotifyStatesOnStop = EndInnerAnimNotifyStatesOnStop;
		context.CreateFromBpEffectActor = SourceObject is BP_EffectActor_C;
		context.HitEffectType = (byte)HitEffectType;
		context.AnsSlotName = AnsSlotName ?? FName.NAME_None;
	}
}
