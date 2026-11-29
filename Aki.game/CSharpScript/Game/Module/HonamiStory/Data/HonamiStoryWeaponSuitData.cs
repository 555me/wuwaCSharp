using Aki.Config;

namespace CSharpScript.Game.Module.HonamiStory.Data;

public class HonamiStoryWeaponSuitData
{
	public string Name;

	public string Desc;

	public string DescSimple;

	public string[] Args;

	public string[] ArgsSimple;

	public int WeaponPluginType;

	public int Enhance;

	public int NeedNum;

	public HonamiStoryWeaponSuitData(int suitId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryWeaponSuit value = HonamiStoryConfig.Instance.GetWeaponSuit(suitId).Value;
		Name = value.Name;
		Desc = value.Desc;
		Args = value.DescArgs();
		DescSimple = value.DescSimple;
		ArgsSimple = value.DescSimpleArgs();
		WeaponPluginType = value.WeaponPluginType;
		Enhance = value.EnhanceLevel;
		NeedNum = value.NeedNum;
	}
}
