using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICustomPrimitiveDataConfig : IProceduralMaterialType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICustomPrimitiveDataConfig Instance;

	private List<ICustomPrimitiveMapping> _PrimitiveConfigsCache;

	private bool _PrimitiveConfigsInited;

	public override EProceduralMaterialType Type => (EProceduralMaterialType)Instance.Type;

	public virtual List<ICustomPrimitiveMapping> PrimitiveConfigs
	{
		get
		{
			if (_PrimitiveConfigsInited)
			{
				return _PrimitiveConfigsCache;
			}
			_PrimitiveConfigsInited = true;
			int primitiveConfigsLength = Instance.PrimitiveConfigsLength;
			_PrimitiveConfigsCache = new List<ICustomPrimitiveMapping>(primitiveConfigsLength);
			for (int i = 0; i < primitiveConfigsLength; i++)
			{
				_PrimitiveConfigsCache.Add(ICustomPrimitiveMapping.Create(Instance.PrimitiveConfigs(i)));
			}
			return _PrimitiveConfigsCache;
		}
	}

	public virtual bool? IsChildEffective
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsChildEffective;
		}
	}

	public static ICustomPrimitiveDataConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICustomPrimitiveDataConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomPrimitiveDataConfig
		{
			Instance = instance.Value
		};
	}
}
