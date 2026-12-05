using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICombineDaNpcModel : INpcModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICombineDaNpcModel Instance;

	private List<string>? _InitialHiddenAttachTypesCache;

	private bool _InitialHiddenAttachTypesInited;

	public override ENpcModelType Type => (ENpcModelType)Instance.Type;

	public virtual string Da => Instance.Da;

	public virtual List<string>? InitialHiddenAttachTypes
	{
		get
		{
			if (_InitialHiddenAttachTypesInited)
			{
				return _InitialHiddenAttachTypesCache;
			}
			_InitialHiddenAttachTypesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int initialHiddenAttachTypesLength = Instance.InitialHiddenAttachTypesLength;
			_InitialHiddenAttachTypesCache = new List<string>(initialHiddenAttachTypesLength);
			for (int i = 0; i < initialHiddenAttachTypesLength; i++)
			{
				_InitialHiddenAttachTypesCache.Add(Instance.InitialHiddenAttachTypes(i));
			}
			return _InitialHiddenAttachTypesCache;
		}
	}

	public static ICombineDaNpcModel Create(Aki.UniverseEditor.Interface.Fbs.Component.ICombineDaNpcModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICombineDaNpcModel
		{
			Instance = instance.Value
		};
	}
}
