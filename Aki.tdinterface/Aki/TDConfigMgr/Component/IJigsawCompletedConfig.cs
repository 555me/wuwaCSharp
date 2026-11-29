using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IJigsawCompletedConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IJigsawCompletedConfig? FbInstance;

	protected IJigsawCompletedConfig_SetValue? PocoInterface;

	public virtual bool? IsSilentPiece
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSilentPiece;
			}
			return PocoInterface?.IsSilentPiece;
		}
		set
		{
			GetOrCreatePoco().IsSilentPiece = value;
		}
	}

	public virtual bool? IsSilentFoundation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSilentFoundation;
			}
			return PocoInterface?.IsSilentFoundation;
		}
		set
		{
			GetOrCreatePoco().IsSilentFoundation = value;
		}
	}

	private IJigsawCompletedConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawCompletedConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawCompletedConfig_SetValue());
	}

	public static IJigsawCompletedConfig Create(Aki.TDConfigMgr.Component.Fb.IJigsawCompletedConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawCompletedConfig
		{
			FbInstance = instance
		};
	}

	public static IJigsawCompletedConfig CreateFromSetValue(IJigsawCompletedConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawCompletedConfig
		{
			PocoInterface = value
		};
	}

	public IJigsawCompletedConfig_SetValue ToSetValue()
	{
		return new IJigsawCompletedConfig_SetValue
		{
			IsSilentPiece = IsSilentPiece,
			IsSilentFoundation = IsSilentFoundation
		};
	}
}
