using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDarkTideModule_UnionUnion
{
	public IDarkTideModule_Union Type { get; set; }

	public object Value { get; set; }

	public IDarkTideModule_UnionUnion()
	{
		Type = IDarkTideModule_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideModuleT AsIDarkTideModule()
	{
		return As<IDarkTideModuleT>();
	}

	public static IDarkTideModule_UnionUnion FromIDarkTideModule(IDarkTideModuleT _idarktidemodule)
	{
		return new IDarkTideModule_UnionUnion
		{
			Type = IDarkTideModule_Union.IDarkTideModule,
			Value = _idarktidemodule
		};
	}

	public IDarkTideBossEventModuleT AsIDarkTideBossEventModule()
	{
		return As<IDarkTideBossEventModuleT>();
	}

	public static IDarkTideModule_UnionUnion FromIDarkTideBossEventModule(IDarkTideBossEventModuleT _idarktidebosseventmodule)
	{
		return new IDarkTideModule_UnionUnion
		{
			Type = IDarkTideModule_Union.IDarkTideBossEventModule,
			Value = _idarktidebosseventmodule
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDarkTideModule_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDarkTideModule_Union.IDarkTideModule => IDarkTideModule.Pack(builder, _o.AsIDarkTideModule()).Value, 
			IDarkTideModule_Union.IDarkTideBossEventModule => IDarkTideBossEventModule.Pack(builder, _o.AsIDarkTideBossEventModule()).Value, 
			_ => 0, 
		};
	}
}
