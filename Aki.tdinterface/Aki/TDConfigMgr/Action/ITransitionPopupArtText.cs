using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupArtText : ITransitionPopupStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITransitionPopupArtText? FbInstance;

	protected new ITransitionPopupArtText_SetValue? PocoInterface;

	private ITransitionPopupYuanChengArtText _ArtTextTypeCache;

	private bool _ArtTextTypeInited;

	public override ETransitionPopupStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITransitionPopupYuanChengArtText ArtTextType
	{
		get
		{
			if (_ArtTextTypeInited)
			{
				return _ArtTextTypeCache;
			}
			_ArtTextTypeInited = true;
			if (FbInstance != null)
			{
				_ArtTextTypeCache = ITransitionPopupYuanChengArtText.Create(FbInstance.ArtTextType);
			}
			else
			{
				_ArtTextTypeCache = PocoInterface?.ArtTextType;
			}
			return _ArtTextTypeCache;
		}
		set
		{
			GetOrCreatePoco().ArtTextType = value;
			_ArtTextTypeInited = false;
		}
	}

	private ITransitionPopupArtText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupArtText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupArtText_SetValue());
	}

	public static ITransitionPopupArtText Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupArtText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupArtText
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupArtText CreateFromSetValue(ITransitionPopupArtText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupArtText
		{
			PocoInterface = value
		};
	}

	public new ITransitionPopupArtText_SetValue ToSetValue()
	{
		return new ITransitionPopupArtText_SetValue
		{
			Type = Type,
			ArtTextType = ArtTextType
		};
	}
}
