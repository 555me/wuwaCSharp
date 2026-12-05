using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ProceduralMaterialComponent : IComponentBase
{
	private IProceduralMaterialComponent Instance;

	private List<ICustomPrimitiveDataConfig> _ProceduralMaterialConfigsCache;

	private bool _ProceduralMaterialConfigsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<ICustomPrimitiveDataConfig> ProceduralMaterialConfigs
	{
		get
		{
			if (_ProceduralMaterialConfigsInited)
			{
				return _ProceduralMaterialConfigsCache;
			}
			_ProceduralMaterialConfigsInited = true;
			int proceduralMaterialConfigsLength = Instance.ProceduralMaterialConfigsLength;
			_ProceduralMaterialConfigsCache = new List<ICustomPrimitiveDataConfig>(proceduralMaterialConfigsLength);
			for (int i = 0; i < proceduralMaterialConfigsLength; i++)
			{
				_ProceduralMaterialConfigsCache.Add(ICustomPrimitiveDataConfig.Create(Instance.ProceduralMaterialConfigs(i)));
			}
			return _ProceduralMaterialConfigsCache;
		}
	}

	public static ProceduralMaterialComponent Create(IProceduralMaterialComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ProceduralMaterialComponent
		{
			Instance = instance.Value
		};
	}
}
