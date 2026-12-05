using System;
using System.Collections.Generic;

[Controller(0)]
public class PhotoSnapshotController : ControllerBase
{
	private readonly Dictionary<int, PhotoCameraSnapshot> ModeSnapShot = new Dictionary<int, PhotoCameraSnapshot>();

	private static PhotoSnapshotController? _Instance;

	public static PhotoSnapshotController Instance => _Instance;

	public PhotoCameraSnapshot? GetSessionSnapshot(int modeId)
	{
		if (!ModeSnapShot.TryGetValue(modeId, out PhotoCameraSnapshot value))
		{
			return null;
		}
		return value;
	}

	public void SetSessionSnapshot(int modeId, PhotoCameraSnapshot snapshot)
	{
		ModeSnapShot[modeId] = snapshot;
	}

	public PhotoCameraSnapshot GetOrCreateSessionSnapshot(int modeId)
	{
		PhotoCameraSnapshot sessionSnapshot = GetSessionSnapshot(modeId);
		if (sessionSnapshot != null)
		{
			return sessionSnapshot;
		}
		sessionSnapshot = PhotoCameraSnapshot.Create(modeId, EPhotoSnapshotParts.ModePrivate);
		SetSessionSnapshot(modeId, sessionSnapshot);
		return sessionSnapshot;
	}

	public void ClearSession()
	{
		ModeSnapShot.Clear();
		Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "相机快照:拍照界面缓存已清空", default(ReadOnlySpan<(string, object)>));
	}

	protected override bool OnClear()
	{
		ModeSnapShot.Clear();
		return true;
	}

	public static PhotoSnapshotController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PhotoSnapshotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhotoSnapshotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
