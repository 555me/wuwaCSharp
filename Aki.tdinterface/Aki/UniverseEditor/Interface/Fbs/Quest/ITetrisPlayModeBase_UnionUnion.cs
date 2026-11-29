using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisPlayModeBase_UnionUnion
{
	public ITetrisPlayModeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITetrisPlayModeBase_UnionUnion()
	{
		Type = ITetrisPlayModeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITetrisPlayModeBaseT AsITetrisPlayModeBase()
	{
		return As<ITetrisPlayModeBaseT>();
	}

	public static ITetrisPlayModeBase_UnionUnion FromITetrisPlayModeBase(ITetrisPlayModeBaseT _itetrisplaymodebase)
	{
		return new ITetrisPlayModeBase_UnionUnion
		{
			Type = ITetrisPlayModeBase_Union.ITetrisPlayModeBase,
			Value = _itetrisplaymodebase
		};
	}

	public ITetrisPlayModeNormalT AsITetrisPlayModeNormal()
	{
		return As<ITetrisPlayModeNormalT>();
	}

	public static ITetrisPlayModeBase_UnionUnion FromITetrisPlayModeNormal(ITetrisPlayModeNormalT _itetrisplaymodenormal)
	{
		return new ITetrisPlayModeBase_UnionUnion
		{
			Type = ITetrisPlayModeBase_Union.ITetrisPlayModeNormal,
			Value = _itetrisplaymodenormal
		};
	}

	public ITetrisPlayModeEndlessT AsITetrisPlayModeEndless()
	{
		return As<ITetrisPlayModeEndlessT>();
	}

	public static ITetrisPlayModeBase_UnionUnion FromITetrisPlayModeEndless(ITetrisPlayModeEndlessT _itetrisplaymodeendless)
	{
		return new ITetrisPlayModeBase_UnionUnion
		{
			Type = ITetrisPlayModeBase_Union.ITetrisPlayModeEndless,
			Value = _itetrisplaymodeendless
		};
	}

	public ITetrisPlayModeMainLineT AsITetrisPlayModeMainLine()
	{
		return As<ITetrisPlayModeMainLineT>();
	}

	public static ITetrisPlayModeBase_UnionUnion FromITetrisPlayModeMainLine(ITetrisPlayModeMainLineT _itetrisplaymodemainline)
	{
		return new ITetrisPlayModeBase_UnionUnion
		{
			Type = ITetrisPlayModeBase_Union.ITetrisPlayModeMainLine,
			Value = _itetrisplaymodemainline
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITetrisPlayModeBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITetrisPlayModeBase_Union.ITetrisPlayModeBase => ITetrisPlayModeBase.Pack(builder, _o.AsITetrisPlayModeBase()).Value, 
			ITetrisPlayModeBase_Union.ITetrisPlayModeNormal => ITetrisPlayModeNormal.Pack(builder, _o.AsITetrisPlayModeNormal()).Value, 
			ITetrisPlayModeBase_Union.ITetrisPlayModeEndless => ITetrisPlayModeEndless.Pack(builder, _o.AsITetrisPlayModeEndless()).Value, 
			ITetrisPlayModeBase_Union.ITetrisPlayModeMainLine => ITetrisPlayModeMainLine.Pack(builder, _o.AsITetrisPlayModeMainLine()).Value, 
			_ => 0, 
		};
	}
}
