using System.Runtime.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal readonly record struct TetrisPointerSnapshot(EInputControllerMainType InputMode, int PointerId, EMouseButtonType MouseButtonType, FVector PointerPosition, int SourceId, int SourceIndex, ELGUIPointerInputType PointerInputType)
{
	[CompilerGenerated]
	public void Deconstruct(out EInputControllerMainType InputMode, out int PointerId, out EMouseButtonType MouseButtonType, out FVector PointerPosition, out int SourceId, out int SourceIndex, out ELGUIPointerInputType PointerInputType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I4, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		InputMode = (EInputControllerMainType)(int)this.InputMode;
		PointerId = this.PointerId;
		MouseButtonType = (EMouseButtonType)(int)this.MouseButtonType;
		PointerPosition = this.PointerPosition;
		SourceId = this.SourceId;
		SourceIndex = this.SourceIndex;
		PointerInputType = (ELGUIPointerInputType)(int)this.PointerInputType;
	}
}
