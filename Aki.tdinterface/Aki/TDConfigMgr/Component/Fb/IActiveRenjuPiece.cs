using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IActiveRenjuPiece : IJigsawCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IActiveRenjuPiece Instance;

	private List<IRenjuConfig> _RenjuConfigCache;

	private bool _RenjuConfigInited;

	private List<IJigsawItemMatchedConfig>? _ExitMatchedConfigCache;

	private bool _ExitMatchedConfigInited;

	public override EJigsawCompleteCondition Type => (EJigsawCompleteCondition)Instance.Type;

	public virtual List<IRenjuConfig> RenjuConfig
	{
		get
		{
			if (_RenjuConfigInited)
			{
				return _RenjuConfigCache;
			}
			_RenjuConfigInited = true;
			int renjuConfigLength = Instance.RenjuConfigLength;
			_RenjuConfigCache = new List<IRenjuConfig>(renjuConfigLength);
			for (int i = 0; i < renjuConfigLength; i++)
			{
				_RenjuConfigCache.Add(IRenjuConfig.Create(Instance.RenjuConfig(i)));
			}
			return _RenjuConfigCache;
		}
	}

	public virtual List<IJigsawItemMatchedConfig>? ExitMatchedConfig
	{
		get
		{
			if (_ExitMatchedConfigInited)
			{
				return _ExitMatchedConfigCache;
			}
			_ExitMatchedConfigInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int exitMatchedConfigLength = Instance.ExitMatchedConfigLength;
			_ExitMatchedConfigCache = new List<IJigsawItemMatchedConfig>(exitMatchedConfigLength);
			for (int i = 0; i < exitMatchedConfigLength; i++)
			{
				_ExitMatchedConfigCache.Add(IJigsawItemMatchedConfig.Create(Instance.ExitMatchedConfig(i)));
			}
			return _ExitMatchedConfigCache;
		}
	}

	public static IActiveRenjuPiece Create(Aki.UniverseEditor.Interface.Fbs.Component.IActiveRenjuPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActiveRenjuPiece
		{
			Instance = instance.Value
		};
	}
}
