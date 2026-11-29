using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientLogicItemBase_UnionUnion
{
	public ILoopTeleportClientLogicItemBase_Union Type { get; set; }

	public object Value { get; set; }

	public ILoopTeleportClientLogicItemBase_UnionUnion()
	{
		Type = ILoopTeleportClientLogicItemBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILoopTeleportClientLogicItemBaseT AsILoopTeleportClientLogicItemBase()
	{
		return As<ILoopTeleportClientLogicItemBaseT>();
	}

	public static ILoopTeleportClientLogicItemBase_UnionUnion FromILoopTeleportClientLogicItemBase(ILoopTeleportClientLogicItemBaseT _iloopteleportclientlogicitembase)
	{
		return new ILoopTeleportClientLogicItemBase_UnionUnion
		{
			Type = ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientLogicItemBase,
			Value = _iloopteleportclientlogicitembase
		};
	}

	public ILoopTeleportClientPlayEffectLogicT AsILoopTeleportClientPlayEffectLogic()
	{
		return As<ILoopTeleportClientPlayEffectLogicT>();
	}

	public static ILoopTeleportClientLogicItemBase_UnionUnion FromILoopTeleportClientPlayEffectLogic(ILoopTeleportClientPlayEffectLogicT _iloopteleportclientplayeffectlogic)
	{
		return new ILoopTeleportClientLogicItemBase_UnionUnion
		{
			Type = ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientPlayEffectLogic,
			Value = _iloopteleportclientplayeffectlogic
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILoopTeleportClientLogicItemBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientLogicItemBase => ILoopTeleportClientLogicItemBase.Pack(builder, _o.AsILoopTeleportClientLogicItemBase()).Value, 
			ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientPlayEffectLogic => ILoopTeleportClientPlayEffectLogic.Pack(builder, _o.AsILoopTeleportClientPlayEffectLogic()).Value, 
			_ => 0, 
		};
	}
}
