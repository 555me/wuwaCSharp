using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRenjuChess : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRenjuChess Instance;

	private Aki.TDConfigMgr.Action.IAdjustPlayerCameraType _CameraConfigCache;

	private bool _CameraConfigInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int Chessboard => Instance.Chessboard;

	public virtual Aki.TDConfigMgr.Action.IAdjustPlayerCameraType CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			_CameraConfigCache = ActionReadHelper.ReadIRenjuChess_CameraConfig(Instance);
			return _CameraConfigCache;
		}
	}

	public static IRenjuChess Create(Aki.UniverseEditor.Interface.Fbs.Action.IRenjuChess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenjuChess
		{
			Instance = instance.Value
		};
	}
}
