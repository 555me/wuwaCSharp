using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientModifyTargetUnion
{
	public TClientModifyTarget Type { get; set; }

	public object Value { get; set; }

	public TClientModifyTargetUnion()
	{
		Type = TClientModifyTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientModifyPlayerTargetT AsIClientModifyPlayerTarget()
	{
		return As<IClientModifyPlayerTargetT>();
	}

	public static TClientModifyTargetUnion FromIClientModifyPlayerTarget(IClientModifyPlayerTargetT _iclientmodifyplayertarget)
	{
		return new TClientModifyTargetUnion
		{
			Type = TClientModifyTarget.IClientModifyPlayerTarget,
			Value = _iclientmodifyplayertarget
		};
	}

	public IClientModifySelfTargetT AsIClientModifySelfTarget()
	{
		return As<IClientModifySelfTargetT>();
	}

	public static TClientModifyTargetUnion FromIClientModifySelfTarget(IClientModifySelfTargetT _iclientmodifyselftarget)
	{
		return new TClientModifyTargetUnion
		{
			Type = TClientModifyTarget.IClientModifySelfTarget,
			Value = _iclientmodifyselftarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientModifyTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientModifyTarget.IClientModifyPlayerTarget => IClientModifyPlayerTarget.Pack(builder, _o.AsIClientModifyPlayerTarget()).Value, 
			TClientModifyTarget.IClientModifySelfTarget => IClientModifySelfTarget.Pack(builder, _o.AsIClientModifySelfTarget()).Value, 
			_ => 0, 
		};
	}
}
