using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMotorSoarInWindFieldControlTypeUnion
{
	public TMotorSoarInWindFieldControlType Type { get; set; }

	public object Value { get; set; }

	public TMotorSoarInWindFieldControlTypeUnion()
	{
		Type = TMotorSoarInWindFieldControlType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorSoarInWindFieldEnterWindFieldT AsIMotorSoarInWindFieldEnterWindField()
	{
		return As<IMotorSoarInWindFieldEnterWindFieldT>();
	}

	public static TMotorSoarInWindFieldControlTypeUnion FromIMotorSoarInWindFieldEnterWindField(IMotorSoarInWindFieldEnterWindFieldT _imotorsoarinwindfieldenterwindfield)
	{
		return new TMotorSoarInWindFieldControlTypeUnion
		{
			Type = TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldEnterWindField,
			Value = _imotorsoarinwindfieldenterwindfield
		};
	}

	public IMotorSoarInWindFieldExitWindFieldT AsIMotorSoarInWindFieldExitWindField()
	{
		return As<IMotorSoarInWindFieldExitWindFieldT>();
	}

	public static TMotorSoarInWindFieldControlTypeUnion FromIMotorSoarInWindFieldExitWindField(IMotorSoarInWindFieldExitWindFieldT _imotorsoarinwindfieldexitwindfield)
	{
		return new TMotorSoarInWindFieldControlTypeUnion
		{
			Type = TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldExitWindField,
			Value = _imotorsoarinwindfieldexitwindfield
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMotorSoarInWindFieldControlTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldEnterWindField => IMotorSoarInWindFieldEnterWindField.Pack(builder, _o.AsIMotorSoarInWindFieldEnterWindField()).Value, 
			TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldExitWindField => IMotorSoarInWindFieldExitWindField.Pack(builder, _o.AsIMotorSoarInWindFieldExitWindField()).Value, 
			_ => 0, 
		};
	}
}
