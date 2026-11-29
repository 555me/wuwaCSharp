using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TRollBlockUnion
{
	public TRollBlock Type { get; set; }

	public object Value { get; set; }

	public TRollBlockUnion()
	{
		Type = TRollBlock.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlock1T AsIRollBlock1()
	{
		return As<IRollBlock1T>();
	}

	public static TRollBlockUnion FromIRollBlock1(IRollBlock1T _irollblock1)
	{
		return new TRollBlockUnion
		{
			Type = TRollBlock.IRollBlock1,
			Value = _irollblock1
		};
	}

	public IRollBlock2T AsIRollBlock2()
	{
		return As<IRollBlock2T>();
	}

	public static TRollBlockUnion FromIRollBlock2(IRollBlock2T _irollblock2)
	{
		return new TRollBlockUnion
		{
			Type = TRollBlock.IRollBlock2,
			Value = _irollblock2
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRollBlockUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRollBlock.IRollBlock1 => IRollBlock1.Pack(builder, _o.AsIRollBlock1()).Value, 
			TRollBlock.IRollBlock2 => IRollBlock2.Pack(builder, _o.AsIRollBlock2()).Value, 
			_ => 0, 
		};
	}
}
