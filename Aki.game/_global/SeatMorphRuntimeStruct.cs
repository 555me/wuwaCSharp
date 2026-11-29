using CSharpScript.Game.NewWorld.SceneItem;

public class SeatMorphRuntimeStruct
{
	private int SeatEntityId;

	private double TargetSeatMorph;

	private double CurrentSeatMorph;

	private SceneItemProceduralMaterialComponent? SceneItemProceduralMatComp;

	private int CharEntityId;

	public void SetTargetSeatMorph(double v)
	{
		TargetSeatMorph = MathUtils.Instance.Clamp(v, 0.0, 1.0);
	}

	public SeatMorphRuntimeStruct(Entity seatEntity, int charEntityId)
	{
		SeatEntityId = ((ObjectBase)seatEntity).Id;
		CharEntityId = charEntityId;
		SceneItemProceduralMatComp = seatEntity.GetComponent<SceneItemProceduralMaterialComponent>();
	}

	public bool TrySetTargetSeatMorph(int charEntityId, double v)
	{
		if (CharEntityId != charEntityId)
		{
			if (TargetSeatMorph != 0.0)
			{
				return false;
			}
			CharEntityId = charEntityId;
		}
		SetTargetSeatMorph(v);
		return true;
	}

	public bool Update(float delta)
	{
		if (EntitySystem.Instance.Get(SeatEntityId) == null)
		{
			return true;
		}
		if (EntitySystem.Instance.Get(CharEntityId) == null && TargetSeatMorph != 0.0)
		{
			TargetSeatMorph = 0.0;
		}
		if (SceneItemProceduralMatComp == null)
		{
			return TargetSeatMorph < 0.0001;
		}
		if (TargetSeatMorph > CurrentSeatMorph)
		{
			CurrentSeatMorph = TargetSeatMorph;
			SceneItemProceduralMatComp.SetCustomPrimitiveData(SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair, (float)CurrentSeatMorph);
			return false;
		}
		if (CurrentSeatMorph - TargetSeatMorph < 0.0001)
		{
			return CurrentSeatMorph < 0.0001;
		}
		CurrentSeatMorph = MathUtils.Instance.InterpConstantTo(CurrentSeatMorph, TargetSeatMorph, (double)delta, 0.0005);
		SceneItemProceduralMatComp.SetCustomPrimitiveData(SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair, (float)CurrentSeatMorph);
		return false;
	}
}
