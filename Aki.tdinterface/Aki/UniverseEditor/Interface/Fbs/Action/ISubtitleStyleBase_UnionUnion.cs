using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubtitleStyleBase_UnionUnion
{
	public ISubtitleStyleBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISubtitleStyleBase_UnionUnion()
	{
		Type = ISubtitleStyleBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubtitleStyleBaseT AsISubtitleStyleBase()
	{
		return As<ISubtitleStyleBaseT>();
	}

	public static ISubtitleStyleBase_UnionUnion FromISubtitleStyleBase(ISubtitleStyleBaseT _isubtitlestylebase)
	{
		return new ISubtitleStyleBase_UnionUnion
		{
			Type = ISubtitleStyleBase_Union.ISubtitleStyleBase,
			Value = _isubtitlestylebase
		};
	}

	public ISubtitleStyleLevelAT AsISubtitleStyleLevelA()
	{
		return As<ISubtitleStyleLevelAT>();
	}

	public static ISubtitleStyleBase_UnionUnion FromISubtitleStyleLevelA(ISubtitleStyleLevelAT _isubtitlestylelevela)
	{
		return new ISubtitleStyleBase_UnionUnion
		{
			Type = ISubtitleStyleBase_Union.ISubtitleStyleLevelA,
			Value = _isubtitlestylelevela
		};
	}

	public ISubtitleStyleNewLevelBT AsISubtitleStyleNewLevelB()
	{
		return As<ISubtitleStyleNewLevelBT>();
	}

	public static ISubtitleStyleBase_UnionUnion FromISubtitleStyleNewLevelB(ISubtitleStyleNewLevelBT _isubtitlestylenewlevelb)
	{
		return new ISubtitleStyleBase_UnionUnion
		{
			Type = ISubtitleStyleBase_Union.ISubtitleStyleNewLevelB,
			Value = _isubtitlestylenewlevelb
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISubtitleStyleBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISubtitleStyleBase_Union.ISubtitleStyleBase => ISubtitleStyleBase.Pack(builder, _o.AsISubtitleStyleBase()).Value, 
			ISubtitleStyleBase_Union.ISubtitleStyleLevelA => ISubtitleStyleLevelA.Pack(builder, _o.AsISubtitleStyleLevelA()).Value, 
			ISubtitleStyleBase_Union.ISubtitleStyleNewLevelB => ISubtitleStyleNewLevelB.Pack(builder, _o.AsISubtitleStyleNewLevelB()).Value, 
			_ => 0, 
		};
	}
}
