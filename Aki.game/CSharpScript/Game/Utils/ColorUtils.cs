using UnrealEngine;

namespace CSharpScript.Game.Utils;

public static class ColorUtils
{
	private const byte MAX_BYTE = byte.MaxValue;

	public static readonly FLinearColor LinearYellow = new FLinearColor(1f, 1f, 0f, 0f);

	public static readonly FLinearColor LinearGreen = new FLinearColor(0f, 1f, 0f, 0f);

	public static readonly FLinearColor LinearRed = new FLinearColor(1f, 0f, 0f, 0f);

	public static readonly FLinearColor LinearBlue = new FLinearColor(0f, 0f, 1f, 0f);

	public static readonly FLinearColor LinearWhite = new FLinearColor(1f, 1f, 1f, 0f);

	public static readonly FLinearColor LinearWhiteOpaque = new FLinearColor(1f, 1f, 1f, 1f);

	public static readonly FLinearColor LinearCyan = new FLinearColor(0f, 1f, 1f, 0f);

	public static readonly FLinearColor LinearBlack = new FLinearColor(0f, 0f, 0f, 1f);

	public static readonly FLinearColor LinearClear = new FLinearColor(0f, 0f, 0f, 0f);

	public static readonly FColor ColorWhile = new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly FColor ColorBlack = new FColor((byte)0, (byte)0, (byte)0, byte.MaxValue);

	public static readonly FColor ColorYellow = new FColor(byte.MaxValue, byte.MaxValue, (byte)0, (byte)0);

	public static readonly FColor ColorRed = new FColor(byte.MaxValue, (byte)0, (byte)0, (byte)0);

	static ColorUtils()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
	}
}
