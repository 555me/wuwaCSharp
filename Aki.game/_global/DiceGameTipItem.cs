using System.Runtime.CompilerServices;
using Aki.Protocol;

internal sealed record DiceGameTipItem(int Id, DiceGameMatchUnitType Type, EDiceGameTipsSource Source, bool IsCore = false, int Level = 0, DiceGameEntityDataComponent? Entity = null, DiceGameLoadoutSnapshot? Loadout = null, bool? Unlocked = null, int Count = 0)
{
	[CompilerGenerated]
	public void Deconstruct(out int Id, out DiceGameMatchUnitType Type, out EDiceGameTipsSource Source, out bool IsCore, out int Level, out DiceGameEntityDataComponent? Entity, out DiceGameLoadoutSnapshot? Loadout, out bool? Unlocked, out int Count)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		Id = this.Id;
		Type = (DiceGameMatchUnitType)(int)this.Type;
		Source = this.Source;
		IsCore = this.IsCore;
		Level = this.Level;
		Entity = this.Entity;
		Loadout = this.Loadout;
		Unlocked = this.Unlocked;
		Count = this.Count;
	}
}
