using UnrealEngine;

public interface IUiModelDecorationParam
{
	string SocketName { get; set; }

	USkeletalMesh SkeletalMesh { get; set; }

	FTransform Transform { get; set; }
}
