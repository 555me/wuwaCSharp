using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IProgressBarLeftType_UnionUnion
{
	public IProgressBarLeftType_Union Type { get; set; }

	public object Value { get; set; }

	public IProgressBarLeftType_UnionUnion()
	{
		Type = IProgressBarLeftType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProgressBarLeftTypeT AsIProgressBarLeftType()
	{
		return As<IProgressBarLeftTypeT>();
	}

	public static IProgressBarLeftType_UnionUnion FromIProgressBarLeftType(IProgressBarLeftTypeT _iprogressbarlefttype)
	{
		return new IProgressBarLeftType_UnionUnion
		{
			Type = IProgressBarLeftType_Union.IProgressBarLeftType,
			Value = _iprogressbarlefttype
		};
	}

	public IUseCountT AsIUseCount()
	{
		return As<IUseCountT>();
	}

	public static IProgressBarLeftType_UnionUnion FromIUseCount(IUseCountT _iusecount)
	{
		return new IProgressBarLeftType_UnionUnion
		{
			Type = IProgressBarLeftType_Union.IUseCount,
			Value = _iusecount
		};
	}

	public IUseVarT AsIUseVar()
	{
		return As<IUseVarT>();
	}

	public static IProgressBarLeftType_UnionUnion FromIUseVar(IUseVarT _iusevar)
	{
		return new IProgressBarLeftType_UnionUnion
		{
			Type = IProgressBarLeftType_Union.IUseVar,
			Value = _iusevar
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProgressBarLeftType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProgressBarLeftType_Union.IProgressBarLeftType => IProgressBarLeftType.Pack(builder, _o.AsIProgressBarLeftType()).Value, 
			IProgressBarLeftType_Union.IUseCount => IUseCount.Pack(builder, _o.AsIUseCount()).Value, 
			IProgressBarLeftType_Union.IUseVar => IUseVar.Pack(builder, _o.AsIUseVar()).Value, 
			_ => 0, 
		};
	}
}
