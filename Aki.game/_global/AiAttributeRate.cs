using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using AkiClient.Game.Aki.Protocol;
using UnrealEngine;

public class AiAttributeRate
{
	public EAttributeType Denominator;

	public EAttributeType Numerator;

	public TsFloatRange Range;

	public AiAttributeRate(SAiAttributeRate aiAttributeRate)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		Denominator = (EAttributeType)TEnumAsByte<EAttributeType>.op_Implicit(aiAttributeRate.Denominator);
		Numerator = (EAttributeType)TEnumAsByte<EAttributeType>.op_Implicit(aiAttributeRate.Numerator);
		Range = new TsFloatRange(TEnumAsByte<ERangeBoundTypes>.op_Implicit(aiAttributeRate.Range.LowerBound.Type) == 0, aiAttributeRate.Range.LowerBound.Value, aiAttributeRate.Range.UpperBound.Value);
	}
}
