using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckEnterTriggerDirTypeUnion
{
	public TCheckEnterTriggerDirType Type { get; set; }

	public object Value { get; set; }

	public TCheckEnterTriggerDirTypeUnion()
	{
		Type = TCheckEnterTriggerDirType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckEnterTriggerDirTypeForwardAngleT AsICheckEnterTriggerDirTypeForwardAngle()
	{
		return As<ICheckEnterTriggerDirTypeForwardAngleT>();
	}

	public static TCheckEnterTriggerDirTypeUnion FromICheckEnterTriggerDirTypeForwardAngle(ICheckEnterTriggerDirTypeForwardAngleT _icheckentertriggerdirtypeforwardangle)
	{
		return new TCheckEnterTriggerDirTypeUnion
		{
			Type = TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeForwardAngle,
			Value = _icheckentertriggerdirtypeforwardangle
		};
	}

	public ICheckEnterTriggerDirTypeVelocityDirAngleT AsICheckEnterTriggerDirTypeVelocityDirAngle()
	{
		return As<ICheckEnterTriggerDirTypeVelocityDirAngleT>();
	}

	public static TCheckEnterTriggerDirTypeUnion FromICheckEnterTriggerDirTypeVelocityDirAngle(ICheckEnterTriggerDirTypeVelocityDirAngleT _icheckentertriggerdirtypevelocitydirangle)
	{
		return new TCheckEnterTriggerDirTypeUnion
		{
			Type = TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeVelocityDirAngle,
			Value = _icheckentertriggerdirtypevelocitydirangle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckEnterTriggerDirTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeForwardAngle => ICheckEnterTriggerDirTypeForwardAngle.Pack(builder, _o.AsICheckEnterTriggerDirTypeForwardAngle()).Value, 
			TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeVelocityDirAngle => ICheckEnterTriggerDirTypeVelocityDirAngle.Pack(builder, _o.AsICheckEnterTriggerDirTypeVelocityDirAngle()).Value, 
			_ => 0, 
		};
	}
}
