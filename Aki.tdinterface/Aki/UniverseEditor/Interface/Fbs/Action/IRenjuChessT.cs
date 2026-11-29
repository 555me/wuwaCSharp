namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRenjuChessT
{
	public ESimpleGameplayType Type { get; set; }

	public int Chessboard { get; set; }

	public TAdjustPlayerCameraOptionUnion CameraConfig { get; set; }

	public IRenjuChessT()
	{
		Type = ESimpleGameplayType.Cipher;
		Chessboard = 0;
		CameraConfig = null;
	}
}
