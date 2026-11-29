using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextTypeBase_UnionUnion
{
	public ISceneTextTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneTextTypeBase_UnionUnion()
	{
		Type = ISceneTextTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneTextTypeBaseT AsISceneTextTypeBase()
	{
		return As<ISceneTextTypeBaseT>();
	}

	public static ISceneTextTypeBase_UnionUnion FromISceneTextTypeBase(ISceneTextTypeBaseT _iscenetexttypebase)
	{
		return new ISceneTextTypeBase_UnionUnion
		{
			Type = ISceneTextTypeBase_Union.ISceneTextTypeBase,
			Value = _iscenetexttypebase
		};
	}

	public ISceneTextSubtitleWithVoiceT AsISceneTextSubtitleWithVoice()
	{
		return As<ISceneTextSubtitleWithVoiceT>();
	}

	public static ISceneTextTypeBase_UnionUnion FromISceneTextSubtitleWithVoice(ISceneTextSubtitleWithVoiceT _iscenetextsubtitlewithvoice)
	{
		return new ISceneTextTypeBase_UnionUnion
		{
			Type = ISceneTextTypeBase_Union.ISceneTextSubtitleWithVoice,
			Value = _iscenetextsubtitlewithvoice
		};
	}

	public ISceneTextGuideUiT AsISceneTextGuideUi()
	{
		return As<ISceneTextGuideUiT>();
	}

	public static ISceneTextTypeBase_UnionUnion FromISceneTextGuideUi(ISceneTextGuideUiT _iscenetextguideui)
	{
		return new ISceneTextTypeBase_UnionUnion
		{
			Type = ISceneTextTypeBase_Union.ISceneTextGuideUi,
			Value = _iscenetextguideui
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneTextTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneTextTypeBase_Union.ISceneTextTypeBase => ISceneTextTypeBase.Pack(builder, _o.AsISceneTextTypeBase()).Value, 
			ISceneTextTypeBase_Union.ISceneTextSubtitleWithVoice => ISceneTextSubtitleWithVoice.Pack(builder, _o.AsISceneTextSubtitleWithVoice()).Value, 
			ISceneTextTypeBase_Union.ISceneTextGuideUi => ISceneTextGuideUi.Pack(builder, _o.AsISceneTextGuideUi()).Value, 
			_ => 0, 
		};
	}
}
