using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class TouchData
{
	public bool IsPress { get; set; }

	public int TouchId { get; set; }

	public FVector TouchPosition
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

	public TouchData(bool isPress, int touchId, FVector touchPosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		IsPress = isPress;
		TouchId = touchId;
		TouchPosition = touchPosition;
	}
}
