using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientExecEntityPrefabOption_UnionUnion
{
	public IClientExecEntityPrefabOption_Union Type { get; set; }

	public object Value { get; set; }

	public IClientExecEntityPrefabOption_UnionUnion()
	{
		Type = IClientExecEntityPrefabOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientExecEntityPrefabOptionT AsIClientExecEntityPrefabOption()
	{
		return As<IClientExecEntityPrefabOptionT>();
	}

	public static IClientExecEntityPrefabOption_UnionUnion FromIClientExecEntityPrefabOption(IClientExecEntityPrefabOptionT _iclientexecentityprefaboption)
	{
		return new IClientExecEntityPrefabOption_UnionUnion
		{
			Type = IClientExecEntityPrefabOption_Union.IClientExecEntityPrefabOption,
			Value = _iclientexecentityprefaboption
		};
	}

	public IClientModifyEntityPrefabParamsT AsIClientModifyEntityPrefabParams()
	{
		return As<IClientModifyEntityPrefabParamsT>();
	}

	public static IClientExecEntityPrefabOption_UnionUnion FromIClientModifyEntityPrefabParams(IClientModifyEntityPrefabParamsT _iclientmodifyentityprefabparams)
	{
		return new IClientExecEntityPrefabOption_UnionUnion
		{
			Type = IClientExecEntityPrefabOption_Union.IClientModifyEntityPrefabParams,
			Value = _iclientmodifyentityprefabparams
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientExecEntityPrefabOption_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientExecEntityPrefabOption_Union.IClientExecEntityPrefabOption => IClientExecEntityPrefabOption.Pack(builder, _o.AsIClientExecEntityPrefabOption()).Value, 
			IClientExecEntityPrefabOption_Union.IClientModifyEntityPrefabParams => IClientModifyEntityPrefabParams.Pack(builder, _o.AsIClientModifyEntityPrefabParams()).Value, 
			_ => 0, 
		};
	}
}
