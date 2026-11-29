using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TProgressBarLeftTypeUnion
{
	public TProgressBarLeftType Type { get; set; }

	public object Value { get; set; }

	public TProgressBarLeftTypeUnion()
	{
		Type = TProgressBarLeftType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUseCountT AsIUseCount()
	{
		return As<IUseCountT>();
	}

	public static TProgressBarLeftTypeUnion FromIUseCount(IUseCountT _iusecount)
	{
		return new TProgressBarLeftTypeUnion
		{
			Type = TProgressBarLeftType.IUseCount,
			Value = _iusecount
		};
	}

	public IUseVarT AsIUseVar()
	{
		return As<IUseVarT>();
	}

	public static TProgressBarLeftTypeUnion FromIUseVar(IUseVarT _iusevar)
	{
		return new TProgressBarLeftTypeUnion
		{
			Type = TProgressBarLeftType.IUseVar,
			Value = _iusevar
		};
	}

	public static int Pack(FlatBufferBuilder builder, TProgressBarLeftTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TProgressBarLeftType.IUseCount => IUseCount.Pack(builder, _o.AsIUseCount()).Value, 
			TProgressBarLeftType.IUseVar => IUseVar.Pack(builder, _o.AsIUseVar()).Value, 
			_ => 0, 
		};
	}
}
