using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnterMovieCamera : LevelEventBase
{
	private EnterMovieCamera? Params;

	public LevelEventEnterMovieCamera(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		EnterMovieCamera val = (EnterMovieCamera)(object)((inParams is EnterMovieCamera) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		Params = val;
		Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent进入电影镜头", new ReadOnlySpan<(string, object)>(("Type", (object)val.MovieCameraConfig.Type)));
		if ((int)Params.MovieCameraConfig.Type == 0)
		{
			IEnterMovieCameraType movieCameraConfig = Params.MovieCameraConfig;
			IEnterCommonMovieCamera val2 = (IEnterCommonMovieCamera)(object)((movieCameraConfig is IEnterCommonMovieCamera) ? movieCameraConfig : null);
			string rowName = val2.RowName;
			int initialIndex = val2.SpecElementIndex ?? (-1);
			CameraModel.Instance.MainModel.PlayMovieCamera(rowName, initialIndex, (bool success) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("success", success);
				buffer[1] = ("RowName", rowName);
				buffer[2] = ("InitialIndex", initialIndex);
				instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent进入常规电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
				FinishExecute(success);
			});
		}
		else if ((int)Params.MovieCameraConfig.Type == 1)
		{
			IEnterMovieCameraType movieCameraConfig2 = Params.MovieCameraConfig;
			IEnterSpecMovieCamera val3 = (IEnterSpecMovieCamera)(object)((movieCameraConfig2 is IEnterSpecMovieCamera) ? movieCameraConfig2 : null);
			string rowName2 = val3.RowName;
			CameraModel.Instance.MainModel.PlaySpecialMovieCamera(rowName2, (bool success) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("success", success);
				buffer[1] = ("RowName", rowName2);
				instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent进入特殊电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
				FinishExecute(success);
			});
		}
		else if ((int)Params.MovieCameraConfig.Type == 2)
		{
			IEnterMovieCameraType movieCameraConfig3 = Params.MovieCameraConfig;
			IEnterRandomMovieCamera val4 = (IEnterRandomMovieCamera)(object)((movieCameraConfig3 is IEnterRandomMovieCamera) ? movieCameraConfig3 : null);
			string rowName3 = MathUtils.Instance.GetRandomItem<string>((IReadOnlyList<string>)val4.RowNames);
			if (rowName3 == null)
			{
				Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent进入随机电影镜头结果:没有配置电影镜头随机列表", new ReadOnlySpan<(string, object)>(("success", (object)"false")));
				FinishExecute(value: false);
				return;
			}
			CameraModel.Instance.MainModel.PlayMovieCamera(rowName3, -1, (bool success) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("success", success);
				buffer[1] = ("RowName", rowName3);
				instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent进入随机电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
				FinishExecute(success);
			});
		}
		else
		{
			FinishExecute(value: false);
		}
	}
}
