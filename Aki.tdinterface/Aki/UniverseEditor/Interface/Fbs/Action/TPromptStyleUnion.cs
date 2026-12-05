using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPromptStyleUnion
{
	public TPromptStyle Type { get; set; }

	public object Value { get; set; }

	public TPromptStyleUnion()
	{
		Type = TPromptStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPromptStyleBattleT AsIPromptStyleBattle()
	{
		return As<IPromptStyleBattleT>();
	}

	public static TPromptStyleUnion FromIPromptStyleBattle(IPromptStyleBattleT _ipromptstylebattle)
	{
		return new TPromptStyleUnion
		{
			Type = TPromptStyle.IPromptStyleBattle,
			Value = _ipromptstylebattle
		};
	}

	public IPromptStyleBattle2T AsIPromptStyleBattle2()
	{
		return As<IPromptStyleBattle2T>();
	}

	public static TPromptStyleUnion FromIPromptStyleBattle2(IPromptStyleBattle2T _ipromptstylebattle2)
	{
		return new TPromptStyleUnion
		{
			Type = TPromptStyle.IPromptStyleBattle2,
			Value = _ipromptstylebattle2
		};
	}

	public IPromptStyleDefaultT AsIPromptStyleDefault()
	{
		return As<IPromptStyleDefaultT>();
	}

	public static TPromptStyleUnion FromIPromptStyleDefault(IPromptStyleDefaultT _ipromptstyledefault)
	{
		return new TPromptStyleUnion
		{
			Type = TPromptStyle.IPromptStyleDefault,
			Value = _ipromptstyledefault
		};
	}

	public IPromptStylePhotoT AsIPromptStylePhoto()
	{
		return As<IPromptStylePhotoT>();
	}

	public static TPromptStyleUnion FromIPromptStylePhoto(IPromptStylePhotoT _ipromptstylephoto)
	{
		return new TPromptStyleUnion
		{
			Type = TPromptStyle.IPromptStylePhoto,
			Value = _ipromptstylephoto
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPromptStyleUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPromptStyle.IPromptStyleBattle => IPromptStyleBattle.Pack(builder, _o.AsIPromptStyleBattle()).Value, 
			TPromptStyle.IPromptStyleBattle2 => IPromptStyleBattle2.Pack(builder, _o.AsIPromptStyleBattle2()).Value, 
			TPromptStyle.IPromptStyleDefault => IPromptStyleDefault.Pack(builder, _o.AsIPromptStyleDefault()).Value, 
			TPromptStyle.IPromptStylePhoto => IPromptStylePhoto.Pack(builder, _o.AsIPromptStylePhoto()).Value, 
			_ => 0, 
		};
	}
}
