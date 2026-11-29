using System;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record BlockInstance
{
	public required ShapeConfig Config { get; init; }

	public required (int Row, int Column)[] Offsets { get; init; }

	public int ColorId { get; set; }

	public EGemType GemType { get; set; }

	public EGemFillType GemFill { get; set; }

	public int GemOffSet { get; set; }

	public ETetrisRotation Rotation { get; set; }

	public ETetrisRotation PreviousRotation => Rotation switch
	{
		ETetrisRotation.Origin => ETetrisRotation.Clockwise270, 
		ETetrisRotation.Clockwise90 => ETetrisRotation.Origin, 
		ETetrisRotation.Clockwise180 => ETetrisRotation.Clockwise90, 
		ETetrisRotation.Clockwise270 => ETetrisRotation.Clockwise180, 
		_ => throw new InvalidOperationException(), 
	};

	public ETetrisRotation[] DistinctRotations => Config.DistinctRotations;

	public int BoundRectWidth => Config.Matrix.GetLength(1);

	public int BoundRectHeight => Config.Matrix.GetLength(0);

	public EBombType BombType { get; set; }

	public EBombFillType BombFillType { get; set; }

	public int BombOffsetIndex { get; set; }

	public (EGemType GemType, EBombType BombType) GetCellAttachmentTypes(int index)
	{
		if (index < 0 || index >= Offsets.Length)
		{
			return (GemType: EGemType.None, BombType: EBombType.None);
		}
		EBombType item;
		EGemType item2;
		if (BombType != EBombType.None && (BombFillType == EBombFillType.All || (BombFillType == EBombFillType.Single && BombOffsetIndex == index)))
		{
			item = BombType;
			item2 = EGemType.None;
		}
		else
		{
			item = EBombType.None;
			item2 = ((GemType != EGemType.None && (GemFill == EGemFillType.Full || (GemFill == EGemFillType.Single && GemOffSet == index))) ? GemType : EGemType.None);
		}
		return (GemType: item2, BombType: item);
	}

	public void Rotate()
	{
		Rotation = Rotation switch
		{
			ETetrisRotation.Origin => ETetrisRotation.Clockwise90, 
			ETetrisRotation.Clockwise90 => ETetrisRotation.Clockwise180, 
			ETetrisRotation.Clockwise180 => ETetrisRotation.Clockwise270, 
			ETetrisRotation.Clockwise270 => ETetrisRotation.Origin, 
			_ => throw new InvalidOperationException(), 
		};
	}
}
