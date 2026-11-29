internal class HideWeaponOrder
{
	public int Index;

	public bool Hide;

	public bool WithEffect;

	public bool NormaState = true;

	public EWeaponExtraVisibleType ExtraType;

	public HideWeaponOrder(int index, bool hide, bool withEffect, bool bNormaState = true, EWeaponExtraVisibleType extraType = EWeaponExtraVisibleType.LowCustom)
	{
		Index = index;
		Hide = hide;
		WithEffect = withEffect;
		NormaState = bNormaState;
		ExtraType = extraType;
	}
}
