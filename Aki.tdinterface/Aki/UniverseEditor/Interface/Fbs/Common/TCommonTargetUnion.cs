using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TCommonTargetUnion
{
	public TCommonTarget Type { get; set; }

	public object Value { get; set; }

	public TCommonTargetUnion()
	{
		Type = TCommonTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterTargetT AsIAssistCharacterTarget()
	{
		return As<IAssistCharacterTargetT>();
	}

	public static TCommonTargetUnion FromIAssistCharacterTarget(IAssistCharacterTargetT _iassistcharactertarget)
	{
		return new TCommonTargetUnion
		{
			Type = TCommonTarget.IAssistCharacterTarget,
			Value = _iassistcharactertarget
		};
	}

	public IPlayerTargetT AsIPlayerTarget()
	{
		return As<IPlayerTargetT>();
	}

	public static TCommonTargetUnion FromIPlayerTarget(IPlayerTargetT _iplayertarget)
	{
		return new TCommonTargetUnion
		{
			Type = TCommonTarget.IPlayerTarget,
			Value = _iplayertarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonTarget.IAssistCharacterTarget => IAssistCharacterTarget.Pack(builder, _o.AsIAssistCharacterTarget()).Value, 
			TCommonTarget.IPlayerTarget => IPlayerTarget.Pack(builder, _o.AsIPlayerTarget()).Value, 
			_ => 0, 
		};
	}
}
