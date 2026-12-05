public class FloroRanchTipData
{
	public EFloroRanchTipType TipType;

	public FloroRanchEntityBase? MainEntityData;

	public FloroRanchEntityBase? SubEntityData;

	public EFloroRanchTipType LastTipType;

	public FloroRanchEntityBase? LastMainEntityData;

	public FloroRanchEntityBase? LastSubEntityData;

	public FloroRanchTipData()
	{
		TipType = EFloroRanchTipType.None;
		MainEntityData = null;
		SubEntityData = null;
		LastTipType = EFloroRanchTipType.None;
		LastMainEntityData = null;
		LastSubEntityData = null;
	}

	public void ChangeTipInfo(EFloroRanchTipType tipType, FloroRanchEntityBase? mainEntityData, FloroRanchEntityBase? subEntityData)
	{
		LastTipType = TipType;
		LastMainEntityData = MainEntityData;
		LastSubEntityData = SubEntityData;
		TipType = tipType;
		MainEntityData = mainEntityData;
		SubEntityData = subEntityData;
	}

	public void Clear()
	{
		ChangeTipInfo(EFloroRanchTipType.None, null, null);
	}
}
