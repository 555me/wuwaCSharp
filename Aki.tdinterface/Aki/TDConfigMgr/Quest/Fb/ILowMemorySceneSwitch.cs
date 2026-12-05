using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILowMemorySceneSwitch : ISpecialProcess
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILowMemorySceneSwitch Instance;

	private List<Aki.TDConfigMgr.Quest.IOperation> _OperationsCache;

	private bool _OperationsInited;

	public override ESpecialProcess Type => (ESpecialProcess)Instance.Type;

	public virtual List<Aki.TDConfigMgr.Quest.IOperation> Operations
	{
		get
		{
			if (_OperationsInited)
			{
				return _OperationsCache;
			}
			_OperationsInited = true;
			_OperationsCache = QuestReadHelper.ReadILowMemorySceneSwitch_Operations(Instance);
			return _OperationsCache;
		}
	}

	public static ILowMemorySceneSwitch Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILowMemorySceneSwitch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILowMemorySceneSwitch
		{
			Instance = instance.Value
		};
	}
}
