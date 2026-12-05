using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHeadStyle_UnionUnion
{
	public IHeadStyle_Union Type { get; set; }

	public object Value { get; set; }

	public IHeadStyle_UnionUnion()
	{
		Type = IHeadStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHeadStyleT AsIHeadStyle()
	{
		return As<IHeadStyleT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyle(IHeadStyleT _iheadstyle)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyle,
			Value = _iheadstyle
		};
	}

	public IHeadStyleNormalT AsIHeadStyleNormal()
	{
		return As<IHeadStyleNormalT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyleNormal(IHeadStyleNormalT _iheadstylenormal)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyleNormal,
			Value = _iheadstylenormal
		};
	}

	public IHeadStyleVoiceOnlyT AsIHeadStyleVoiceOnly()
	{
		return As<IHeadStyleVoiceOnlyT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyleVoiceOnly(IHeadStyleVoiceOnlyT _iheadstylevoiceonly)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyleVoiceOnly,
			Value = _iheadstylevoiceonly
		};
	}

	public IHeadStyleWeakSignalT AsIHeadStyleWeakSignal()
	{
		return As<IHeadStyleWeakSignalT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyleWeakSignal(IHeadStyleWeakSignalT _iheadstyleweaksignal)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyleWeakSignal,
			Value = _iheadstyleweaksignal
		};
	}

	public IHeadStyleWarningT AsIHeadStyleWarning()
	{
		return As<IHeadStyleWarningT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyleWarning(IHeadStyleWarningT _iheadstylewarning)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyleWarning,
			Value = _iheadstylewarning
		};
	}

	public IHeadStyleMonsterDisplayT AsIHeadStyleMonsterDisplay()
	{
		return As<IHeadStyleMonsterDisplayT>();
	}

	public static IHeadStyle_UnionUnion FromIHeadStyleMonsterDisplay(IHeadStyleMonsterDisplayT _iheadstylemonsterdisplay)
	{
		return new IHeadStyle_UnionUnion
		{
			Type = IHeadStyle_Union.IHeadStyleMonsterDisplay,
			Value = _iheadstylemonsterdisplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHeadStyle_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHeadStyle_Union.IHeadStyle => IHeadStyle.Pack(builder, _o.AsIHeadStyle()).Value, 
			IHeadStyle_Union.IHeadStyleNormal => IHeadStyleNormal.Pack(builder, _o.AsIHeadStyleNormal()).Value, 
			IHeadStyle_Union.IHeadStyleVoiceOnly => IHeadStyleVoiceOnly.Pack(builder, _o.AsIHeadStyleVoiceOnly()).Value, 
			IHeadStyle_Union.IHeadStyleWeakSignal => IHeadStyleWeakSignal.Pack(builder, _o.AsIHeadStyleWeakSignal()).Value, 
			IHeadStyle_Union.IHeadStyleWarning => IHeadStyleWarning.Pack(builder, _o.AsIHeadStyleWarning()).Value, 
			IHeadStyle_Union.IHeadStyleMonsterDisplay => IHeadStyleMonsterDisplay.Pack(builder, _o.AsIHeadStyleMonsterDisplay()).Value, 
			_ => 0, 
		};
	}
}
