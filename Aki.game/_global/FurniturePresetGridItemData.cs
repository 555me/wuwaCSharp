using System.Runtime.CompilerServices;
using Aki.Config;

public class FurniturePresetGridItemData : IFurniturePresetGridItemData
{
	public Furniture FurnitureConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsLock { get; set; }

	public bool IsFinished { get; set; }
}
