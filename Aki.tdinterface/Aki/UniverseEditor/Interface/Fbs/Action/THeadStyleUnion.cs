using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THeadStyleUnion
{
	public THeadStyle Type { get; set; }

	public object Value { get; set; }

	public THeadStyleUnion()
	{
		Type = THeadStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHeadStyleMonsterDisplayT AsIHeadStyleMonsterDisplay()
	{
		return As<IHeadStyleMonsterDisplayT>();
	}

	public static THeadStyleUnion FromIHeadStyleMonsterDisplay(IHeadStyleMonsterDisplayT _iheadstylemonsterdisplay)
	{
		return new THeadStyleUnion
		{
			Type = THeadStyle.IHeadStyleMonsterDisplay,
			Value = _iheadstylemonsterdisplay
		};
	}

	public IHeadStyleNormalT AsIHeadStyleNormal()
	{
		return As<IHeadStyleNormalT>();
	}

	public static THeadStyleUnion FromIHeadStyleNormal(IHeadStyleNormalT _iheadstylenormal)
	{
		return new THeadStyleUnion
		{
			Type = THeadStyle.IHeadStyleNormal,
			Value = _iheadstylenormal
		};
	}

	public IHeadStyleVoiceOnlyT AsIHeadStyleVoiceOnly()
	{
		return As<IHeadStyleVoiceOnlyT>();
	}

	public static THeadStyleUnion FromIHeadStyleVoiceOnly(IHeadStyleVoiceOnlyT _iheadstylevoiceonly)
	{
		return new THeadStyleUnion
		{
			Type = THeadStyle.IHeadStyleVoiceOnly,
			Value = _iheadstylevoiceonly
		};
	}

	public IHeadStyleWarningT AsIHeadStyleWarning()
	{
		return As<IHeadStyleWarningT>();
	}

	public static THeadStyleUnion FromIHeadStyleWarning(IHeadStyleWarningT _iheadstylewarning)
	{
		return new THeadStyleUnion
		{
			Type = THeadStyle.IHeadStyleWarning,
			Value = _iheadstylewarning
		};
	}

	public IHeadStyleWeakSignalT AsIHeadStyleWeakSignal()
	{
		return As<IHeadStyleWeakSignalT>();
	}

	public static THeadStyleUnion FromIHeadStyleWeakSignal(IHeadStyleWeakSignalT _iheadstyleweaksignal)
	{
		return new THeadStyleUnion
		{
			Type = THeadStyle.IHeadStyleWeakSignal,
			Value = _iheadstyleweaksignal
		};
	}

	public static int Pack(FlatBufferBuilder builder, THeadStyleUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THeadStyle.IHeadStyleMonsterDisplay => IHeadStyleMonsterDisplay.Pack(builder, _o.AsIHeadStyleMonsterDisplay()).Value, 
			THeadStyle.IHeadStyleNormal => IHeadStyleNormal.Pack(builder, _o.AsIHeadStyleNormal()).Value, 
			THeadStyle.IHeadStyleVoiceOnly => IHeadStyleVoiceOnly.Pack(builder, _o.AsIHeadStyleVoiceOnly()).Value, 
			THeadStyle.IHeadStyleWarning => IHeadStyleWarning.Pack(builder, _o.AsIHeadStyleWarning()).Value, 
			THeadStyle.IHeadStyleWeakSignal => IHeadStyleWeakSignal.Pack(builder, _o.AsIHeadStyleWeakSignal()).Value, 
			_ => 0, 
		};
	}
}
