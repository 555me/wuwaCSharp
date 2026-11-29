using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25UiContext
{
	private readonly Spring25Model AttachedModel;

	private int? CurrentSignIdInternal;

	private int? CurrentLetterSignIdInternal;

	public int? CurrentSignId
	{
		get
		{
			return CurrentSignIdInternal;
		}
		set
		{
			CurrentSignIdInternal = value;
		}
	}

	public int? CurrentLetterSignId
	{
		get
		{
			if (!CurrentLetterSignIdInternal.HasValue)
			{
				Log.Instance.Error((ELogModule)239, (ELogAuthor)65, "打开面板之前，未能获得TaskId，请确认Letter TaskId 是否已赋值", default(ReadOnlySpan<(string, object)>));
			}
			return CurrentLetterSignIdInternal;
		}
		set
		{
			CurrentLetterSignIdInternal = value;
			if (value.HasValue)
			{
				AttachedModel.SetLetterClickedBySignId(value.Value, value: true);
				EventSystem.Instance.Emit(EEventName.Spring25SelectLetter, value.Value);
			}
		}
	}

	public Spring25UiContext(Spring25Model model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
		CurrentSignIdInternal = null;
	}
}
