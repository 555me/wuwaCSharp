using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSoarInWindFieldControlType_UnionUnion
{
	public IMotorSoarInWindFieldControlType_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorSoarInWindFieldControlType_UnionUnion()
	{
		Type = IMotorSoarInWindFieldControlType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorSoarInWindFieldControlTypeT AsIMotorSoarInWindFieldControlType()
	{
		return As<IMotorSoarInWindFieldControlTypeT>();
	}

	public static IMotorSoarInWindFieldControlType_UnionUnion FromIMotorSoarInWindFieldControlType(IMotorSoarInWindFieldControlTypeT _imotorsoarinwindfieldcontroltype)
	{
		return new IMotorSoarInWindFieldControlType_UnionUnion
		{
			Type = IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldControlType,
			Value = _imotorsoarinwindfieldcontroltype
		};
	}

	public IMotorSoarInWindFieldEnterWindFieldT AsIMotorSoarInWindFieldEnterWindField()
	{
		return As<IMotorSoarInWindFieldEnterWindFieldT>();
	}

	public static IMotorSoarInWindFieldControlType_UnionUnion FromIMotorSoarInWindFieldEnterWindField(IMotorSoarInWindFieldEnterWindFieldT _imotorsoarinwindfieldenterwindfield)
	{
		return new IMotorSoarInWindFieldControlType_UnionUnion
		{
			Type = IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldEnterWindField,
			Value = _imotorsoarinwindfieldenterwindfield
		};
	}

	public IMotorSoarInWindFieldExitWindFieldT AsIMotorSoarInWindFieldExitWindField()
	{
		return As<IMotorSoarInWindFieldExitWindFieldT>();
	}

	public static IMotorSoarInWindFieldControlType_UnionUnion FromIMotorSoarInWindFieldExitWindField(IMotorSoarInWindFieldExitWindFieldT _imotorsoarinwindfieldexitwindfield)
	{
		return new IMotorSoarInWindFieldControlType_UnionUnion
		{
			Type = IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldExitWindField,
			Value = _imotorsoarinwindfieldexitwindfield
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorSoarInWindFieldControlType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldControlType => IMotorSoarInWindFieldControlType.Pack(builder, _o.AsIMotorSoarInWindFieldControlType()).Value, 
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldEnterWindField => IMotorSoarInWindFieldEnterWindField.Pack(builder, _o.AsIMotorSoarInWindFieldEnterWindField()).Value, 
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldExitWindField => IMotorSoarInWindFieldExitWindField.Pack(builder, _o.AsIMotorSoarInWindFieldExitWindField()).Value, 
			_ => 0, 
		};
	}
}
