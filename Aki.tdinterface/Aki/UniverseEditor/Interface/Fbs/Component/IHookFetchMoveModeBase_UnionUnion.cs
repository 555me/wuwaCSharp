using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookFetchMoveModeBase_UnionUnion
{
	public IHookFetchMoveModeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IHookFetchMoveModeBase_UnionUnion()
	{
		Type = IHookFetchMoveModeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHookFetchMoveModeBaseT AsIHookFetchMoveModeBase()
	{
		return As<IHookFetchMoveModeBaseT>();
	}

	public static IHookFetchMoveModeBase_UnionUnion FromIHookFetchMoveModeBase(IHookFetchMoveModeBaseT _ihookfetchmovemodebase)
	{
		return new IHookFetchMoveModeBase_UnionUnion
		{
			Type = IHookFetchMoveModeBase_Union.IHookFetchMoveModeBase,
			Value = _ihookfetchmovemodebase
		};
	}

	public IHookFetchMoveUniformT AsIHookFetchMoveUniform()
	{
		return As<IHookFetchMoveUniformT>();
	}

	public static IHookFetchMoveModeBase_UnionUnion FromIHookFetchMoveUniform(IHookFetchMoveUniformT _ihookfetchmoveuniform)
	{
		return new IHookFetchMoveModeBase_UnionUnion
		{
			Type = IHookFetchMoveModeBase_Union.IHookFetchMoveUniform,
			Value = _ihookfetchmoveuniform
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHookFetchMoveModeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHookFetchMoveModeBase_Union.IHookFetchMoveModeBase => IHookFetchMoveModeBase.Pack(builder, _o.AsIHookFetchMoveModeBase()).Value, 
			IHookFetchMoveModeBase_Union.IHookFetchMoveUniform => IHookFetchMoveUniform.Pack(builder, _o.AsIHookFetchMoveUniform()).Value, 
			_ => 0, 
		};
	}
}
