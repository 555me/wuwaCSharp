using System;
using System.Collections.Generic;
using Aki.Protocol;

public class RecordAndRestoreStateEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private EAttributeType[] AttributeIds = Array.Empty<EAttributeType>();

	private EFormationAttributeId[] FormationAttributeIds = Array.Empty<EFormationAttributeId>();

	private long[] BuffIds = Array.Empty<long>();

	private bool ForceRestore;

	private readonly Dictionary<EAttributeType, float> RecordedAttributeValues = new Dictionary<EAttributeType, float>();

	private readonly Dictionary<EFormationAttributeId, float> RecordedFormationValues = new Dictionary<EFormationAttributeId, float>();

	private readonly Dictionary<long, int> RecordedBuffStacks = new Dictionary<long, int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		long[] array = ParseIdList((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? extraEffectParameters_[0] : null);
		AttributeIds = new EAttributeType[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			AttributeIds[i] = (EAttributeType)array[i];
		}
		long[] array2 = ParseIdList((extraEffectParameters_ != null && extraEffectParameters_.Length > 1) ? extraEffectParameters_[1] : null);
		FormationAttributeIds = new EFormationAttributeId[array2.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			FormationAttributeIds[j] = (EFormationAttributeId)array2[j];
		}
		BuffIds = ParseIdList((extraEffectParameters_ != null && extraEffectParameters_.Length > 2) ? extraEffectParameters_[2] : null);
		ForceRestore = extraEffectParameters_ != null && extraEffectParameters_.Length > 3 && int.TryParse(extraEffectParameters_[3], out var result) && result == 1;
		static long[] ParseIdList(string? raw)
		{
			if (string.IsNullOrEmpty(raw))
			{
				return Array.Empty<long>();
			}
			string[] array3 = raw.Split('#');
			List<long> list = new List<long>(array3.Length);
			string[] array4 = array3;
			for (int k = 0; k < array4.Length; k++)
			{
				if (long.TryParse(array4[k].Trim(), out var result2))
				{
					list.Add(result2);
				}
			}
			return list.ToArray();
		}
	}

	public override void OnCreated()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		RecordedAttributeValues.Clear();
		RecordedFormationValues.Clear();
		RecordedBuffStacks.Clear();
		BaseAttributeComponent baseAttributeComponent = OwnerBuffComponent?.GetAttributeComponent();
		if (baseAttributeComponent != null)
		{
			EAttributeType[] attributeIds = AttributeIds;
			foreach (EAttributeType val in attributeIds)
			{
				if (!CharacterAttributeTypes.stateAttributeIds.Contains(val))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("buffId", BuffId);
					buffer[1] = ("attrId", val);
					instance.Warn((ELogModule)110, (ELogAuthor)103, "RecordAndRestoreState 仅支持状态属性，已忽略非状态属性", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					RecordedAttributeValues[val] = baseAttributeComponent.GetBaseValue(val);
				}
			}
		}
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null || !ownerBuffComponent.HasBuffAuthority())
		{
			return;
		}
		EFormationAttributeId[] formationAttributeIds = FormationAttributeIds;
		foreach (EFormationAttributeId eFormationAttributeId in formationAttributeIds)
		{
			RecordedFormationValues[eFormationAttributeId] = FormationAttributeController.Instance.GetValue(eFormationAttributeId);
		}
		long[] buffIds = BuffIds;
		foreach (long num in buffIds)
		{
			ActiveBuffInternal buffById = OwnerBuffComponent.GetBuffById(num);
			if (buffById != null)
			{
				RecordedBuffStacks[num] = buffById.StackCount;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = OwnerBuffComponent?.GetAttributeComponent();
		float value;
		if (baseAttributeComponent != null)
		{
			foreach (KeyValuePair<EAttributeType, float> recordedAttributeValue in RecordedAttributeValues)
			{
				recordedAttributeValue.Deconstruct(out var key, out value);
				EAttributeType attrId = key;
				float num = value;
				if (ForceRestore || num > baseAttributeComponent.GetBaseValue(attrId))
				{
					baseAttributeComponent.SetBaseValue(attrId, num);
				}
			}
		}
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null || !ownerBuffComponent.HasBuffAuthority())
		{
			return;
		}
		foreach (KeyValuePair<EFormationAttributeId, float> recordedFormationValue in RecordedFormationValues)
		{
			recordedFormationValue.Deconstruct(out var key2, out value);
			EFormationAttributeId attrId2 = key2;
			float num2 = value;
			if (ForceRestore || num2 > FormationAttributeController.Instance.GetValue(attrId2))
			{
				FormationAttributeController.Instance.SetValue(attrId2, num2);
			}
		}
		foreach (var (buffId, value2) in RecordedBuffStacks)
		{
			OwnerBuffComponent.AddBuff(buffId, new AddBuffParam
			{
				InstigatorId = (InstigatorBuffComponent?.CreatureDataId ?? 0),
				PreMessageId = PendingBuff?.MessageId,
				OuterStackCount = value2,
				Reason = $"额外效果RecordAndRestoreState:buff{BuffId}移除时恢复记录的buff"
			});
		}
	}

	public override string GetDebugEffectString()
	{
		return $"记录状态(实体状态属性[{string.Join(",", AttributeIds)}] 队伍属性[{string.Join(",", FormationAttributeIds)}] buff[{string.Join(",", BuffIds)}])，移除时{(ForceRestore ? "强制" : "按较大值")}恢复";
	}
}
