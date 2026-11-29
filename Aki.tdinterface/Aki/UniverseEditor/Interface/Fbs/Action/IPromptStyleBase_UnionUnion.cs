using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPromptStyleBase_UnionUnion
{
	public IPromptStyleBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPromptStyleBase_UnionUnion()
	{
		Type = IPromptStyleBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPromptStyleBaseT AsIPromptStyleBase()
	{
		return As<IPromptStyleBaseT>();
	}

	public static IPromptStyleBase_UnionUnion FromIPromptStyleBase(IPromptStyleBaseT _ipromptstylebase)
	{
		return new IPromptStyleBase_UnionUnion
		{
			Type = IPromptStyleBase_Union.IPromptStyleBase,
			Value = _ipromptstylebase
		};
	}

	public IPromptStyleDefaultT AsIPromptStyleDefault()
	{
		return As<IPromptStyleDefaultT>();
	}

	public static IPromptStyleBase_UnionUnion FromIPromptStyleDefault(IPromptStyleDefaultT _ipromptstyledefault)
	{
		return new IPromptStyleBase_UnionUnion
		{
			Type = IPromptStyleBase_Union.IPromptStyleDefault,
			Value = _ipromptstyledefault
		};
	}

	public IPromptStylePhotoT AsIPromptStylePhoto()
	{
		return As<IPromptStylePhotoT>();
	}

	public static IPromptStyleBase_UnionUnion FromIPromptStylePhoto(IPromptStylePhotoT _ipromptstylephoto)
	{
		return new IPromptStyleBase_UnionUnion
		{
			Type = IPromptStyleBase_Union.IPromptStylePhoto,
			Value = _ipromptstylephoto
		};
	}

	public IPromptStyleBattleT AsIPromptStyleBattle()
	{
		return As<IPromptStyleBattleT>();
	}

	public static IPromptStyleBase_UnionUnion FromIPromptStyleBattle(IPromptStyleBattleT _ipromptstylebattle)
	{
		return new IPromptStyleBase_UnionUnion
		{
			Type = IPromptStyleBase_Union.IPromptStyleBattle,
			Value = _ipromptstylebattle
		};
	}

	public IPromptStyleBattle2T AsIPromptStyleBattle2()
	{
		return As<IPromptStyleBattle2T>();
	}

	public static IPromptStyleBase_UnionUnion FromIPromptStyleBattle2(IPromptStyleBattle2T _ipromptstylebattle2)
	{
		return new IPromptStyleBase_UnionUnion
		{
			Type = IPromptStyleBase_Union.IPromptStyleBattle2,
			Value = _ipromptstylebattle2
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPromptStyleBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPromptStyleBase_Union.IPromptStyleBase => IPromptStyleBase.Pack(builder, _o.AsIPromptStyleBase()).Value, 
			IPromptStyleBase_Union.IPromptStyleDefault => IPromptStyleDefault.Pack(builder, _o.AsIPromptStyleDefault()).Value, 
			IPromptStyleBase_Union.IPromptStylePhoto => IPromptStylePhoto.Pack(builder, _o.AsIPromptStylePhoto()).Value, 
			IPromptStyleBase_Union.IPromptStyleBattle => IPromptStyleBattle.Pack(builder, _o.AsIPromptStyleBattle()).Value, 
			IPromptStyleBase_Union.IPromptStyleBattle2 => IPromptStyleBattle2.Pack(builder, _o.AsIPromptStyleBattle2()).Value, 
			_ => 0, 
		};
	}
}
