using System.Runtime.CompilerServices;
using UnrealEngine;

public class PhotoPositionData : IPositionData
{
	public string Id { get; set; } = "";

	public FVector2D Vector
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

	public bool NotShow { get; set; }

	public bool IsOptional { get; set; }

	public bool IsOptionalFinished { get; set; }

	public PhotoPositionData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Vector = new FVector2D(0f, 0f);
		base._002Ector();
	}
}
