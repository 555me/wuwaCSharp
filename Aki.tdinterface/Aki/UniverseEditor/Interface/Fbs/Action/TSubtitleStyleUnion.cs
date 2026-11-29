using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSubtitleStyleUnion
{
	public TSubtitleStyle Type { get; set; }

	public object Value { get; set; }

	public TSubtitleStyleUnion()
	{
		Type = TSubtitleStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubtitleStyleLevelAT AsISubtitleStyleLevelA()
	{
		return As<ISubtitleStyleLevelAT>();
	}

	public static TSubtitleStyleUnion FromISubtitleStyleLevelA(ISubtitleStyleLevelAT _isubtitlestylelevela)
	{
		return new TSubtitleStyleUnion
		{
			Type = TSubtitleStyle.ISubtitleStyleLevelA,
			Value = _isubtitlestylelevela
		};
	}

	public ISubtitleStyleNewLevelBT AsISubtitleStyleNewLevelB()
	{
		return As<ISubtitleStyleNewLevelBT>();
	}

	public static TSubtitleStyleUnion FromISubtitleStyleNewLevelB(ISubtitleStyleNewLevelBT _isubtitlestylenewlevelb)
	{
		return new TSubtitleStyleUnion
		{
			Type = TSubtitleStyle.ISubtitleStyleNewLevelB,
			Value = _isubtitlestylenewlevelb
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSubtitleStyleUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSubtitleStyle.ISubtitleStyleLevelA => ISubtitleStyleLevelA.Pack(builder, _o.AsISubtitleStyleLevelA()).Value, 
			TSubtitleStyle.ISubtitleStyleNewLevelB => ISubtitleStyleNewLevelB.Pack(builder, _o.AsISubtitleStyleNewLevelB()).Value, 
			_ => 0, 
		};
	}
}
