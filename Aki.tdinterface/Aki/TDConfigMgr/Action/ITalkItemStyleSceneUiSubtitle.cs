using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemStyleSceneUiSubtitle : ITalkItemStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemStyleSceneUiSubtitle? FbInstance;

	protected new ITalkItemStyleSceneUiSubtitle_SetValue? PocoInterface;

	public override ETalkItemStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ISceneUiSubtitleStyleBase Style
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Style;
			}
			return PocoInterface?.Style;
		}
		set
		{
			GetOrCreatePoco().Style = value;
		}
	}

	private ITalkItemStyleSceneUiSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemStyleSceneUiSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemStyleSceneUiSubtitle_SetValue());
	}

	public static ITalkItemStyleSceneUiSubtitle Create(Aki.TDConfigMgr.Action.Fb.ITalkItemStyleSceneUiSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemStyleSceneUiSubtitle
		{
			FbInstance = instance
		};
	}

	public static ITalkItemStyleSceneUiSubtitle CreateFromSetValue(ITalkItemStyleSceneUiSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemStyleSceneUiSubtitle
		{
			PocoInterface = value
		};
	}

	public new ITalkItemStyleSceneUiSubtitle_SetValue ToSetValue()
	{
		return new ITalkItemStyleSceneUiSubtitle_SetValue
		{
			Type = Type,
			Style = Style
		};
	}
}
