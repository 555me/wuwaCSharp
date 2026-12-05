using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventLog : LevelEventBase
{
	public LevelEventLog(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Log val = (Log)(object)((inParams is Log) ? inParams : null);
		if (val != null)
		{
			switch (val.Level)
			{
			case "Warn":
				Log.Instance.Warn((ELogModule)119, (ELogAuthor)7, val.Content, default(ReadOnlySpan<(string, object)>));
				break;
			case "Info":
				Log.Instance.Info((ELogModule)119, (ELogAuthor)7, val.Content, default(ReadOnlySpan<(string, object)>));
				break;
			case "Error":
				Log.Instance.Error((ELogModule)119, (ELogAuthor)7, val.Content, default(ReadOnlySpan<(string, object)>));
				break;
			}
		}
	}
}
