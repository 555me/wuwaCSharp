using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockBase_UnionUnion
{
	public IRollBlockBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRollBlockBase_UnionUnion()
	{
		Type = IRollBlockBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockBaseT AsIRollBlockBase()
	{
		return As<IRollBlockBaseT>();
	}

	public static IRollBlockBase_UnionUnion FromIRollBlockBase(IRollBlockBaseT _irollblockbase)
	{
		return new IRollBlockBase_UnionUnion
		{
			Type = IRollBlockBase_Union.IRollBlockBase,
			Value = _irollblockbase
		};
	}

	public IRollBlock1T AsIRollBlock1()
	{
		return As<IRollBlock1T>();
	}

	public static IRollBlockBase_UnionUnion FromIRollBlock1(IRollBlock1T _irollblock1)
	{
		return new IRollBlockBase_UnionUnion
		{
			Type = IRollBlockBase_Union.IRollBlock1,
			Value = _irollblock1
		};
	}

	public IRollBlock2T AsIRollBlock2()
	{
		return As<IRollBlock2T>();
	}

	public static IRollBlockBase_UnionUnion FromIRollBlock2(IRollBlock2T _irollblock2)
	{
		return new IRollBlockBase_UnionUnion
		{
			Type = IRollBlockBase_Union.IRollBlock2,
			Value = _irollblock2
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRollBlockBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRollBlockBase_Union.IRollBlockBase => IRollBlockBase.Pack(builder, _o.AsIRollBlockBase()).Value, 
			IRollBlockBase_Union.IRollBlock1 => IRollBlock1.Pack(builder, _o.AsIRollBlock1()).Value, 
			IRollBlockBase_Union.IRollBlock2 => IRollBlock2.Pack(builder, _o.AsIRollBlock2()).Value, 
			_ => 0, 
		};
	}
}
