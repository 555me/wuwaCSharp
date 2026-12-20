public sealed class DiceGameDiceDataComponent : DiceGameEntityDataComponent
{
	internal DiceGameDiceState State { get; private set; }

	internal int? FaceIndex { get; private set; }

	internal int? EffectivePoint { get; private set; }

	internal DiceGameDiceSelectionStyle SelectionStyle { get; private set; }

	internal bool? Selectable { get; private set; }

	internal int PreviewDamage { get; private set; }

	internal override string GetIcon()
	{
		return DiceGamePresentationConfig.GetDiceDetailedIcon(ConfId);
	}

	internal void ApplyThrowResult(int faceIndex, int? effectivePoint = null)
	{
		State = DiceGameDiceState.OnTable;
		SetFace(faceIndex, effectivePoint);
	}

	internal void MarkGrabbed()
	{
		State = DiceGameDiceState.Grabbed;
	}

	internal void PrepareForRoll()
	{
		PrepareForNextRoll();
	}

	internal void PrepareForNextRoll()
	{
		ClearPreviewDamage();
		State = DiceGameDiceState.PreparingRoll;
		FaceIndex = null;
		EffectivePoint = null;
		SelectionStyle = DiceGameDiceSelectionStyle.Normal;
		Selectable = null;
	}

	internal void ApplyInteraction(bool selectable, bool illegal)
	{
		DiceGameDiceSelectionStyle style = DiceGameDiceSelectionStyle.Normal;
		if (illegal)
		{
			style = DiceGameDiceSelectionStyle.Red;
		}
		ApplyInteraction(selectable, style);
	}

	internal void AddPreviewDamage(int damage)
	{
		checked
		{
			PreviewDamage += damage;
		}
	}

	internal void ClearPreviewDamage()
	{
		PreviewDamage = 0;
	}

	internal void ApplyInteraction(bool selectable, DiceGameDiceSelectionStyle style)
	{
		Selectable = selectable;
		SelectionStyle = style;
	}

	internal void SetFace(int faceIndex, int? effectivePoint = null)
	{
		FaceIndex = faceIndex;
		EffectivePoint = effectivePoint;
	}

	protected override void OnEnd()
	{
		PrepareForRoll();
		base.OnEnd();
	}
}
