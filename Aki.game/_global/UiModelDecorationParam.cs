using System.Runtime.CompilerServices;
using UnrealEngine;

public class UiModelDecorationParam : IUiModelDecorationParam
{
	public string SocketName { get; set; }

	public USkeletalMesh SkeletalMesh { get; set; }

	public FTransform Transform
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
}
