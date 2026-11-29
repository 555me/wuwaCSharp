public class WeaponVisibleState
{
	public bool IsHidden { get; set; }

	public bool Active { get; set; }

	public int Priority { get; set; }

	public WeaponVisibleState(bool isHidden = false, bool active = true, int priority = 0)
	{
		IsHidden = isHidden;
		Active = active;
		Priority = priority;
	}
}
