using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifyTarget_UnionUnion
{
	public IClientModifyTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IClientModifyTarget_UnionUnion()
	{
		Type = IClientModifyTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientModifyTargetT AsIClientModifyTarget()
	{
		return As<IClientModifyTargetT>();
	}

	public static IClientModifyTarget_UnionUnion FromIClientModifyTarget(IClientModifyTargetT _iclientmodifytarget)
	{
		return new IClientModifyTarget_UnionUnion
		{
			Type = IClientModifyTarget_Union.IClientModifyTarget,
			Value = _iclientmodifytarget
		};
	}

	public IClientModifySelfTargetT AsIClientModifySelfTarget()
	{
		return As<IClientModifySelfTargetT>();
	}

	public static IClientModifyTarget_UnionUnion FromIClientModifySelfTarget(IClientModifySelfTargetT _iclientmodifyselftarget)
	{
		return new IClientModifyTarget_UnionUnion
		{
			Type = IClientModifyTarget_Union.IClientModifySelfTarget,
			Value = _iclientmodifyselftarget
		};
	}

	public IClientModifyPlayerTargetT AsIClientModifyPlayerTarget()
	{
		return As<IClientModifyPlayerTargetT>();
	}

	public static IClientModifyTarget_UnionUnion FromIClientModifyPlayerTarget(IClientModifyPlayerTargetT _iclientmodifyplayertarget)
	{
		return new IClientModifyTarget_UnionUnion
		{
			Type = IClientModifyTarget_Union.IClientModifyPlayerTarget,
			Value = _iclientmodifyplayertarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientModifyTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientModifyTarget_Union.IClientModifyTarget => IClientModifyTarget.Pack(builder, _o.AsIClientModifyTarget()).Value, 
			IClientModifyTarget_Union.IClientModifySelfTarget => IClientModifySelfTarget.Pack(builder, _o.AsIClientModifySelfTarget()).Value, 
			IClientModifyTarget_Union.IClientModifyPlayerTarget => IClientModifyPlayerTarget.Pack(builder, _o.AsIClientModifyPlayerTarget()).Value, 
			_ => 0, 
		};
	}
}
