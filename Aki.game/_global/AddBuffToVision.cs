using System;
using Aki.Protocol.Summon;

public class AddBuffToVision(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected int SummonType;

	protected int SummonIndex;

	protected long[] BuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			return;
		}
		SummonType = ((extraEffectParameters_.Length != 0) ? int.Parse(extraEffectParameters_[0]) : 0);
		SummonIndex = ((extraEffectParameters_.Length > 1) ? int.Parse(extraEffectParameters_[1]) : 0);
		string text = ((extraEffectParameters_.Length > 2) ? extraEffectParameters_[2] : string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('#');
			BuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				BuffIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			BuffIds = Array.Empty<long>();
		}
	}

	public override void OnCreated()
	{
		WorldEntity? worldEntity = PhantomUtil.GetSummonedEntity(OwnerEntity, (ESummonType)SummonType, SummonIndex)?.Entity;
		long? preMessageId = Buff?.MessageId;
		if (!preMessageId.HasValue)
		{
			Log.Instance.Warn((ELogModule)113, (ELogAuthor)36, "没有父Buff的上下文信息", default(ReadOnlySpan<(string, object)>));
		}
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				characterBuffComponent.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = (InstigatorBuffComponent?.CreatureDataId ?? 0),
					PreMessageId = preMessageId,
					Reason = $"buff{BuffId}向召唤物共享buff"
				});
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		WorldEntity? worldEntity = PhantomUtil.GetSummonedEntity(OwnerEntity, (ESummonType)SummonType)?.Entity;
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				characterBuffComponent.RemoveBuff(buffId, -1, $"召唤者的buff{BuffId}移除");
			}
		}
	}
}
