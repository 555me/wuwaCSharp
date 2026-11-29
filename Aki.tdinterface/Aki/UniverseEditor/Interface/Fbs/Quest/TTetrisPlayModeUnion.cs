using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTetrisPlayModeUnion
{
	public TTetrisPlayMode Type { get; set; }

	public object Value { get; set; }

	public TTetrisPlayModeUnion()
	{
		Type = TTetrisPlayMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITetrisPlayModeEndlessT AsITetrisPlayModeEndless()
	{
		return As<ITetrisPlayModeEndlessT>();
	}

	public static TTetrisPlayModeUnion FromITetrisPlayModeEndless(ITetrisPlayModeEndlessT _itetrisplaymodeendless)
	{
		return new TTetrisPlayModeUnion
		{
			Type = TTetrisPlayMode.ITetrisPlayModeEndless,
			Value = _itetrisplaymodeendless
		};
	}

	public ITetrisPlayModeMainLineT AsITetrisPlayModeMainLine()
	{
		return As<ITetrisPlayModeMainLineT>();
	}

	public static TTetrisPlayModeUnion FromITetrisPlayModeMainLine(ITetrisPlayModeMainLineT _itetrisplaymodemainline)
	{
		return new TTetrisPlayModeUnion
		{
			Type = TTetrisPlayMode.ITetrisPlayModeMainLine,
			Value = _itetrisplaymodemainline
		};
	}

	public ITetrisPlayModeNormalT AsITetrisPlayModeNormal()
	{
		return As<ITetrisPlayModeNormalT>();
	}

	public static TTetrisPlayModeUnion FromITetrisPlayModeNormal(ITetrisPlayModeNormalT _itetrisplaymodenormal)
	{
		return new TTetrisPlayModeUnion
		{
			Type = TTetrisPlayMode.ITetrisPlayModeNormal,
			Value = _itetrisplaymodenormal
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTetrisPlayModeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTetrisPlayMode.ITetrisPlayModeEndless => ITetrisPlayModeEndless.Pack(builder, _o.AsITetrisPlayModeEndless()).Value, 
			TTetrisPlayMode.ITetrisPlayModeMainLine => ITetrisPlayModeMainLine.Pack(builder, _o.AsITetrisPlayModeMainLine()).Value, 
			TTetrisPlayMode.ITetrisPlayModeNormal => ITetrisPlayModeNormal.Pack(builder, _o.AsITetrisPlayModeNormal()).Value, 
			_ => 0, 
		};
	}
}
