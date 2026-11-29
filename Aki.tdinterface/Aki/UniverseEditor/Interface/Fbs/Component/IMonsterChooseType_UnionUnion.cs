using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterChooseType_UnionUnion
{
	public IMonsterChooseType_Union Type { get; set; }

	public object Value { get; set; }

	public IMonsterChooseType_UnionUnion()
	{
		Type = IMonsterChooseType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterChooseTypeT AsIMonsterChooseType()
	{
		return As<IMonsterChooseTypeT>();
	}

	public static IMonsterChooseType_UnionUnion FromIMonsterChooseType(IMonsterChooseTypeT _imonsterchoosetype)
	{
		return new IMonsterChooseType_UnionUnion
		{
			Type = IMonsterChooseType_Union.IMonsterChooseType,
			Value = _imonsterchoosetype
		};
	}

	public IRandomPoolChooseT AsIRandomPoolChoose()
	{
		return As<IRandomPoolChooseT>();
	}

	public static IMonsterChooseType_UnionUnion FromIRandomPoolChoose(IRandomPoolChooseT _irandompoolchoose)
	{
		return new IMonsterChooseType_UnionUnion
		{
			Type = IMonsterChooseType_Union.IRandomPoolChoose,
			Value = _irandompoolchoose
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMonsterChooseType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMonsterChooseType_Union.IMonsterChooseType => IMonsterChooseType.Pack(builder, _o.AsIMonsterChooseType()).Value, 
			IMonsterChooseType_Union.IRandomPoolChoose => IRandomPoolChoose.Pack(builder, _o.AsIRandomPoolChoose()).Value, 
			_ => 0, 
		};
	}
}
