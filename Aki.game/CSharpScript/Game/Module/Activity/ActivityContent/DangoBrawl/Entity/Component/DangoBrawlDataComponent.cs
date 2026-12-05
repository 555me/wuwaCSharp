using System;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;

public class DangoBrawlDataComponent : ActivityGameplayComponentBase<IDangoBrawlEntityData>
{
	private IDangoBrawlEntityData? DataInternal;

	private int? UidInternal;

	public IDangoBrawlEntityData Data => DataInternal;

	public int? Uid => UidInternal;

	public void SetUid(int uid)
	{
		UidInternal = uid;
	}

	protected override void OnCreate(IDangoBrawlEntityData? args = null)
	{
		if (args == null)
		{
			Log.Instance.Error((ELogModule)345, (ELogAuthor)78, "DangoBrawlDataComponent 缺少入参", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DataInternal = args;
		}
	}

	protected override void OnEnd()
	{
		DataInternal = null;
		UidInternal = null;
	}
}
